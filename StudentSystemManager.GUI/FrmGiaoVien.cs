using StudentSystemManager.BUS;
using StudentSystemManager.BUS.Services;
using StudentSystemManager.DAL;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.GUI;

/// <summary>Quản lý giáo viên: xem, tìm kiếm, lọc theo khoa, thêm/sửa/xóa, làm mới.</summary>
public class FrmGiaoVien : Form
{
    private readonly Func<QuanLySinhVienDbContext> _taoContext;
    private readonly Action _khiDuLieuThayDoi;

    private readonly TextBox _txtTimKiem = new();
    private readonly ComboBox _cboLocKhoa = GiaoDien.TaoHopChon();
    private readonly DataGridView _luoi = new();

    private readonly TextBox _txtMa = GiaoDien.TaoONhap();
    private readonly TextBox _txtHoTen = GiaoDien.TaoONhap();
    private readonly ComboBox _cboKhoa = GiaoDien.TaoHopChon();
    private readonly DateTimePicker _dtpNgaySinh = new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd/MM/yyyy",
        Font = GiaoDien.FontThuong,
    };
    private readonly RadioButton _rdoNam = new() { Text = "Nam", Checked = true, Font = GiaoDien.FontThuong, AutoSize = true };
    private readonly RadioButton _rdoNu = new() { Text = "Nữ", Font = GiaoDien.FontThuong, AutoSize = true };
    private readonly TextBox _txtDiaChi = GiaoDien.TaoONhap();
    private readonly TextBox _txtSoDienThoai = GiaoDien.TaoONhap();
    private readonly TextBox _txtEmail = GiaoDien.TaoONhap();
    private readonly ComboBox _cboHocVi = GiaoDien.TaoHopChon();
    private readonly Label _lblTong = new()
    {
        Font = GiaoDien.FontDam,
        ForeColor = GiaoDien.ChuChinh,
        Dock = DockStyle.Top,
        Height = 22,
    };

    private bool _dangTai;

    public FrmGiaoVien(Func<QuanLySinhVienDbContext> taoContext, Action khiDuLieuThayDoi,
        string? tuKhoaBanDau = null)
    {
        _taoContext = taoContext;
        _khiDuLieuThayDoi = khiDuLieuThayDoi;

        Text = "Quản lý giáo viên";
        BackColor = GiaoDien.Nen;
        Font = GiaoDien.FontThuong;

        _cboHocVi.Items.AddRange(KiemTraDuLieu.DanhSachHocVi);
        _cboHocVi.SelectedIndex = 2; // Thạc sĩ
        _txtSoDienThoai.MaxLength = 10;
        if (!string.IsNullOrWhiteSpace(tuKhoaBanDau))
            _txtTimKiem.Text = tuKhoaBanDau;

        GiaoDien.DinhDangLuoi(_luoi);
        GiaoDien.ThemCot(_luoi, nameof(GiaoVienDto.MaGiaoVien), "Mã GV", 90);
        GiaoDien.ThemCot(_luoi, nameof(GiaoVienDto.HoTen), "Họ tên", 175);
        GiaoDien.ThemCot(_luoi, nameof(GiaoVienDto.TenKhoa), "Khoa", 180);
        GiaoDien.ThemCot(_luoi, nameof(GiaoVienDto.NgaySinh), "Ngày sinh", 105,
            DataGridViewContentAlignment.MiddleCenter, "dd/MM/yyyy");
        GiaoDien.ThemCot(_luoi, nameof(GiaoVienDto.GioiTinh), "Giới tính", 85,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(GiaoVienDto.SoDienThoai), "SĐT", 115,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(GiaoVienDto.Email), "Email", 200);
        GiaoDien.ThemCot(_luoi, nameof(GiaoVienDto.HocVi), "Học vị", 100);
        _luoi.SelectionChanged += (_, _) => DoDuLieuLenForm();

        _cboLocKhoa.SelectedIndexChanged += (_, _) => { if (!_dangTai) TaiDanhSach(); };

        var thanhTimKiem = GiaoDien.TaoThanhTimKiem(_txtTimKiem,
            "Nhập mã hoặc họ tên giáo viên...", (_, _) => TaiDanhSach(), _cboLocKhoa);

        Controls.Add(GiaoDien.TaoBoCucForm(
            "Quản lý giáo viên", thanhTimKiem, _luoi, TaoFormNhap()));

        Load += (_, _) =>
        {
            NapDanhSachKhoa();
            TaiDanhSach();
        };
    }

    private Panel TaoFormNhap()
    {
        var panel = new Panel { Dock = DockStyle.Top, AutoSize = true };

        var luoiTruong = GiaoDien.TaoLuoiTruong(5);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Mã giáo viên", _txtMa), 0, 0);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Họ tên", _txtHoTen), 1, 0);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Khoa", _cboKhoa), 0, 1);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Học vị", _cboHocVi), 1, 1);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Ngày sinh", _dtpNgaySinh), 0, 2);

        var panelGioiTinh = new FlowLayoutPanel { Dock = DockStyle.Fill };
        panelGioiTinh.Controls.AddRange(new Control[] { _rdoNam, _rdoNu });
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Giới tính", panelGioiTinh), 1, 2);

        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Địa chỉ", _txtDiaChi), 0, 3);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Số điện thoại", _txtSoDienThoai), 1, 3);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Email", _txtEmail), 0, 4);

        var hangNut = GiaoDien.TaoHangNut(
            (_, _) => Them(), (_, _) => Sua(), (_, _) => Xoa(), (_, _) => LamMoi());

        panel.Controls.Add(_lblTong);
        panel.Controls.Add(hangNut);
        panel.Controls.Add(luoiTruong);
        return panel;
    }

    private void NapDanhSachKhoa()
    {
        try
        {
            using var context = _taoContext();
            var danhSachKhoa = new KhoaService(context).LayTatCa();

            _dangTai = true;
            GiaoDien.NapMucChon(_cboLocKhoa,
                new[] { new MucChon(string.Empty, "Tất cả khoa") }
                    .Concat(danhSachKhoa.Select(k => new MucChon(k.MaKhoa, k.HienThi))));
            GiaoDien.NapMucChon(_cboKhoa,
                danhSachKhoa.Select(k => new MucChon(k.MaKhoa, k.HienThi)));
            _dangTai = false;
        }
        catch (Exception ex)
        {
            _dangTai = false;
            GiaoDien.BaoLoi($"Không tải được danh sách khoa: {ex.Message}");
        }
    }

    private void TaiDanhSach()
    {
        try
        {
            using var context = _taoContext();
            var danhSach = new GiaoVienService(context)
                .TimKiemVaLoc(_txtTimKiem.Text, GiaoDien.LayMaChon(_cboLocKhoa));
            _luoi.DataSource = danhSach;
            _lblTong.Text = $"Tổng số: {danhSach.Count} giáo viên";
        }
        catch (Exception ex)
        {
            GiaoDien.BaoLoi($"Không tải được danh sách giáo viên: {ex.Message}");
        }
    }

    private void DoDuLieuLenForm()
    {
        if (_dangTai || _luoi.CurrentRow?.DataBoundItem is not GiaoVienDto gv)
            return;

        _txtMa.Text = gv.MaGiaoVien;
        _txtHoTen.Text = gv.HoTen;
        GiaoDien.ChonMuc(_cboKhoa, gv.MaKhoa);
        _dtpNgaySinh.Value = gv.NgaySinh;
        _rdoNam.Checked = gv.GioiTinh == "Nam";
        _rdoNu.Checked = gv.GioiTinh == "Nữ";
        _txtDiaChi.Text = gv.DiaChi;
        _txtSoDienThoai.Text = gv.SoDienThoai;
        _txtEmail.Text = gv.Email;
        _cboHocVi.SelectedItem = gv.HocVi;
    }

    private GiaoVien DocTuForm() => new()
    {
        MaGiaoVien = _txtMa.Text.Trim(),
        HoTen = _txtHoTen.Text.Trim(),
        MaKhoa = GiaoDien.LayMaChon(_cboKhoa),
        NgaySinh = _dtpNgaySinh.Value.Date,
        GioiTinh = _rdoNu.Checked ? "Nữ" : "Nam",
        DiaChi = _txtDiaChi.Text.Trim(),
        SoDienThoai = _txtSoDienThoai.Text.Trim(),
        Email = _txtEmail.Text.Trim(),
        HocVi = _cboHocVi.SelectedItem?.ToString() ?? string.Empty,
    };

    private void Them() => ThucHien(
        service => service.Them(DocTuForm()), "Đã thêm giáo viên thành công.");

    private void Sua() => ThucHien(
        service => service.Sua(DocTuForm()), "Đã cập nhật giáo viên thành công.");

    private void Xoa()
    {
        var ma = _txtMa.Text.Trim();
        if (string.IsNullOrWhiteSpace(ma))
        {
            GiaoDien.BaoLoi("Vui lòng chọn giáo viên cần xóa trên lưới.");
            return;
        }

        if (!GiaoDien.HoiXacNhan(
                $"Bạn có chắc chắn muốn xóa giáo viên \"{_txtHoTen.Text.Trim()}\" ({ma}) không?"))
            return;

        if (ThucHien(service => service.Xoa(ma), "Đã xóa giáo viên thành công."))
            LamMoi();
    }

    private bool ThucHien(Action<GiaoVienService> thaoTac, string thongBaoThanhCong)
    {
        try
        {
            using var context = _taoContext();
            thaoTac(new GiaoVienService(context));
            TaiDanhSach();
            _khiDuLieuThayDoi();
            GiaoDien.BaoThanhCong(thongBaoThanhCong);
            return true;
        }
        catch (ValidationException ex)
        {
            GiaoDien.BaoLoi(ex.Message);
        }
        catch (Exception ex)
        {
            GiaoDien.BaoLoi($"Có lỗi xảy ra: {ex.Message}");
        }
        return false;
    }

    private void LamMoi()
    {
        TaiDanhSach();
        _luoi.ClearSelection();
        _luoi.CurrentCell = null;
        _txtMa.Clear();
        _txtHoTen.Clear();
        _txtDiaChi.Clear();
        _txtSoDienThoai.Clear();
        _txtEmail.Clear();
        _cboHocVi.SelectedIndex = 2;
        _dtpNgaySinh.Value = new DateTime(1990, 1, 1);
        _rdoNam.Checked = true;
        _txtTimKiem.Clear();
        if (_cboLocKhoa.Items.Count > 0)
            _cboLocKhoa.SelectedIndex = 0;
        _txtMa.Focus();
    }
}
