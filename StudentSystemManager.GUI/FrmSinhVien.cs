using StudentSystemManager.BUS;
using StudentSystemManager.BUS.Services;
using StudentSystemManager.DAL;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.GUI;

/// <summary>Quản lý sinh viên: xem, tìm kiếm, lọc theo lớp, thêm/sửa/xóa, làm mới.</summary>
public class FrmSinhVien : Form
{
    private readonly Func<QuanLySinhVienDbContext> _taoContext;
    private readonly Action _khiDuLieuThayDoi;

    private readonly TextBox _txtTimKiem = new();
    private readonly ComboBox _cboLocLop = GiaoDien.TaoHopChon();
    private readonly DataGridView _luoi = new();

    private readonly TextBox _txtMa = GiaoDien.TaoONhap();
    private readonly TextBox _txtHoTen = GiaoDien.TaoONhap();
    private readonly ComboBox _cboLop = GiaoDien.TaoHopChon();
    private readonly ComboBox _cboHeDaoTao = GiaoDien.TaoHopChon();
    private readonly DateTimePicker _dtpNgaySinh = new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd/MM/yyyy",
        Font = GiaoDien.FontThuong,
    };
    private readonly TextBox _txtDiaChi = GiaoDien.TaoONhap();
    private readonly RadioButton _rdoNam = new() { Text = "Nam", Checked = true, Font = GiaoDien.FontThuong, AutoSize = true };
    private readonly RadioButton _rdoNu = new() { Text = "Nữ", Font = GiaoDien.FontThuong, AutoSize = true };
    private readonly TextBox _txtSoDienThoai = GiaoDien.TaoONhap();
    private readonly Label _lblTong = new()
    {
        Font = GiaoDien.FontDam,
        ForeColor = GiaoDien.ChuChinh,
        Dock = DockStyle.Top,
        Height = 22,
    };

    private bool _dangTai;

    public FrmSinhVien(Func<QuanLySinhVienDbContext> taoContext, Action khiDuLieuThayDoi,
        string? tuKhoaBanDau = null)
    {
        _taoContext = taoContext;
        _khiDuLieuThayDoi = khiDuLieuThayDoi;

        Text = "Quản lý sinh viên";
        BackColor = GiaoDien.Nen;
        Font = GiaoDien.FontThuong;

        _cboHeDaoTao.Items.AddRange(KiemTraDuLieu.DanhSachHeDaoTao);
        _cboHeDaoTao.SelectedIndex = 0;
        _txtMa.MaxLength = 10;
        _txtSoDienThoai.MaxLength = 10;
        if (!string.IsNullOrWhiteSpace(tuKhoaBanDau))
            _txtTimKiem.Text = tuKhoaBanDau;

        GiaoDien.DinhDangLuoi(_luoi);
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.MaSinhVien), "Mã SV", 115);
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.HoTen), "Họ tên", 185);
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.MaLop), "Lớp", 105,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.HeDaoTao), "Hệ đào tạo", 125);
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.NgaySinh), "Ngày sinh", 105,
            DataGridViewContentAlignment.MiddleCenter, "dd/MM/yyyy");
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.DiaChi), "Địa chỉ", 180);
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.GioiTinh), "Giới tính", 85,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.SoDienThoai), "SĐT", 115,
            DataGridViewContentAlignment.MiddleCenter);
        _luoi.SelectionChanged += (_, _) => DoDuLieuLenForm();

        _cboLocLop.SelectedIndexChanged += (_, _) => { if (!_dangTai) TaiDanhSach(); };

        var thanhTimKiem = GiaoDien.TaoThanhTimKiem(_txtTimKiem,
            "Nhập mã hoặc họ tên sinh viên...", (_, _) => TaiDanhSach(), _cboLocLop);

        Controls.Add(GiaoDien.TaoBoCucForm(
            "Quản lý sinh viên", thanhTimKiem, _luoi, TaoFormNhap()));

        Load += (_, _) =>
        {
            NapDanhSachLop();
            TaiDanhSach();
        };
    }

    private Panel TaoFormNhap()
    {
        var panel = new Panel { Dock = DockStyle.Top, AutoSize = true };

        var luoiTruong = GiaoDien.TaoLuoiTruong(4);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Mã sinh viên (10 số)", _txtMa), 0, 0);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Họ tên", _txtHoTen), 1, 0);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Lớp", _cboLop), 0, 1);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Hệ đào tạo", _cboHeDaoTao), 1, 1);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Ngày sinh", _dtpNgaySinh), 0, 2);

        var panelGioiTinh = new FlowLayoutPanel { Dock = DockStyle.Fill };
        panelGioiTinh.Controls.AddRange(new Control[] { _rdoNam, _rdoNu });
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Giới tính", panelGioiTinh), 1, 2);

        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Địa chỉ", _txtDiaChi), 0, 3);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Số điện thoại", _txtSoDienThoai), 1, 3);

        var hangNut = GiaoDien.TaoHangNut(
            (_, _) => Them(), (_, _) => Sua(), (_, _) => Xoa(), (_, _) => LamMoi());

        panel.Controls.Add(_lblTong);
        panel.Controls.Add(hangNut);
        panel.Controls.Add(luoiTruong);
        return panel;
    }

    private void NapDanhSachLop()
    {
        try
        {
            using var context = _taoContext();
            var danhSachLop = new LopService(context).LayTatCa();

            _dangTai = true;
            GiaoDien.NapMucChon(_cboLocLop,
                new[] { new MucChon(string.Empty, "Tất cả lớp") }
                    .Concat(danhSachLop.Select(l => new MucChon(l.MaLop, l.HienThi))));
            GiaoDien.NapMucChon(_cboLop,
                danhSachLop.Select(l => new MucChon(l.MaLop, l.HienThi)));
            _dangTai = false;
        }
        catch (Exception ex)
        {
            _dangTai = false;
            GiaoDien.BaoLoi($"Không tải được danh sách lớp: {ex.Message}");
        }
    }

    private void TaiDanhSach()
    {
        try
        {
            using var context = _taoContext();
            var danhSach = new SinhVienService(context)
                .TimKiemVaLoc(_txtTimKiem.Text, GiaoDien.LayMaChon(_cboLocLop));
            _luoi.DataSource = danhSach;
            _lblTong.Text = $"Tổng số: {danhSach.Count} sinh viên";
        }
        catch (Exception ex)
        {
            GiaoDien.BaoLoi($"Không tải được danh sách sinh viên: {ex.Message}");
        }
    }

    private SinhVienDto? DongDangChon() =>
        _luoi.CurrentRow?.DataBoundItem as SinhVienDto;

    private void DoDuLieuLenForm()
    {
        if (_dangTai || DongDangChon() is not { } sv)
            return;

        _txtMa.Text = sv.MaSinhVien;
        _txtHoTen.Text = sv.HoTen;
        GiaoDien.ChonMuc(_cboLop, sv.MaLop);
        _cboHeDaoTao.SelectedItem = sv.HeDaoTao;
        _dtpNgaySinh.Value = sv.NgaySinh;
        _txtDiaChi.Text = sv.DiaChi;
        _rdoNam.Checked = sv.GioiTinh == "Nam";
        _rdoNu.Checked = sv.GioiTinh == "Nữ";
        _txtSoDienThoai.Text = sv.SoDienThoai;
    }

    private SinhVien DocTuForm() => new()
    {
        MaSinhVien = _txtMa.Text.Trim(),
        HoTen = _txtHoTen.Text.Trim(),
        MaLop = GiaoDien.LayMaChon(_cboLop),
        HeDaoTao = _cboHeDaoTao.SelectedItem?.ToString() ?? string.Empty,
        NgaySinh = _dtpNgaySinh.Value.Date,
        DiaChi = _txtDiaChi.Text.Trim(),
        GioiTinh = _rdoNu.Checked ? "Nữ" : "Nam",
        SoDienThoai = _txtSoDienThoai.Text.Trim(),
    };

    private void Them() => ThucHien(
        service => service.Them(DocTuForm()),
        "Đã thêm sinh viên thành công.");

    private void Sua() => ThucHien(
        service => service.Sua(DocTuForm()),
        "Đã cập nhật sinh viên thành công.");

    private void Xoa()
    {
        var ma = _txtMa.Text.Trim();
        if (string.IsNullOrWhiteSpace(ma))
        {
            GiaoDien.BaoLoi("Vui lòng chọn sinh viên cần xóa trên lưới.");
            return;
        }

        if (!GiaoDien.HoiXacNhan(
                $"Bạn có chắc chắn muốn xóa sinh viên \"{_txtHoTen.Text.Trim()}\" ({ma}) không?"))
            return;

        if (ThucHien(service => service.Xoa(ma), "Đã xóa sinh viên thành công."))
            LamMoi();
    }

    private bool ThucHien(Action<SinhVienService> thaoTac, string thongBaoThanhCong)
    {
        try
        {
            using var context = _taoContext();
            thaoTac(new SinhVienService(context));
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
        _cboHeDaoTao.SelectedIndex = 0;
        _dtpNgaySinh.Value = new DateTime(2006, 1, 1);
        _rdoNam.Checked = true;
        _txtTimKiem.Clear();
        if (_cboLocLop.Items.Count > 0)
            _cboLocLop.SelectedIndex = 0;
        _txtMa.Focus();
    }
}
