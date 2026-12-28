using StudentSystemManager.BUS;
using StudentSystemManager.BUS.Services;
using StudentSystemManager.DAL;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.GUI;

/// <summary>Quản lý môn học: xem, tìm kiếm, lọc theo khoa, thêm/sửa/xóa, làm mới.</summary>
public class FrmMonHoc : Form
{
    private readonly Func<QuanLySinhVienDbContext> _taoContext;
    private readonly Action _khiDuLieuThayDoi;

    private readonly TextBox _txtTimKiem = new();
    private readonly ComboBox _cboLocKhoa = GiaoDien.TaoHopChon();
    private readonly DataGridView _luoi = new();

    private readonly TextBox _txtMa = GiaoDien.TaoONhap();
    private readonly TextBox _txtTenMon = GiaoDien.TaoONhap();
    private readonly NumericUpDown _numTinChi = TaoONhapSo(1, 10, 3);
    private readonly NumericUpDown _numSoTiet = TaoONhapSo(1, 300, 45);
    private readonly NumericUpDown _numHocKy = TaoONhapSo(1, 12, 1);
    private readonly ComboBox _cboKhoa = GiaoDien.TaoHopChon();
    private readonly Label _lblTong = new()
    {
        Font = GiaoDien.FontDam,
        ForeColor = GiaoDien.ChuChinh,
        Dock = DockStyle.Top,
        Height = 22,
    };

    private bool _dangTai;

    public FrmMonHoc(Func<QuanLySinhVienDbContext> taoContext, Action khiDuLieuThayDoi,
        string? tuKhoaBanDau = null)
    {
        _taoContext = taoContext;
        _khiDuLieuThayDoi = khiDuLieuThayDoi;

        Text = "Quản lý môn học";
        BackColor = GiaoDien.Nen;
        Font = GiaoDien.FontThuong;
        if (!string.IsNullOrWhiteSpace(tuKhoaBanDau))
            _txtTimKiem.Text = tuKhoaBanDau;

        GiaoDien.DinhDangLuoi(_luoi);
        GiaoDien.ThemCot(_luoi, nameof(MonHocDto.MaMonHoc), "Mã môn", 100);
        GiaoDien.ThemCot(_luoi, nameof(MonHocDto.TenMonHoc), "Tên môn học", 260);
        GiaoDien.ThemCot(_luoi, nameof(MonHocDto.SoTinChi), "Tín chỉ", 90,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(MonHocDto.SoTiet), "Số tiết", 90,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(MonHocDto.HocKy), "Học kỳ", 90,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(MonHocDto.TenKhoa), "Khoa phụ trách", 240);
        _luoi.SelectionChanged += (_, _) => DoDuLieuLenForm();

        _cboLocKhoa.SelectedIndexChanged += (_, _) => { if (!_dangTai) TaiDanhSach(); };

        var thanhTimKiem = GiaoDien.TaoThanhTimKiem(_txtTimKiem,
            "Nhập mã hoặc tên môn học...", (_, _) => TaiDanhSach(), _cboLocKhoa);

        Controls.Add(GiaoDien.TaoBoCucForm(
            "Quản lý môn học", thanhTimKiem, _luoi, TaoFormNhap()));

        Load += (_, _) =>
        {
            NapDanhSachKhoa();
            TaiDanhSach();
        };
    }

    private static NumericUpDown TaoONhapSo(int nhoNhat, int lonNhat, int macDinh) => new()
    {
        Minimum = nhoNhat,
        Maximum = lonNhat,
        Value = macDinh,
        Font = GiaoDien.FontThuong,
        Dock = DockStyle.Fill,
    };

    private Panel TaoFormNhap()
    {
        var panel = new Panel { Dock = DockStyle.Top, AutoSize = true };

        var luoiTruong = GiaoDien.TaoLuoiTruong(3);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Mã môn học", _txtMa), 0, 0);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Tên môn học", _txtTenMon), 1, 0);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Số tín chỉ", _numTinChi), 0, 1);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Số tiết", _numSoTiet), 1, 1);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Học kỳ", _numHocKy), 0, 2);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Khoa phụ trách", _cboKhoa), 1, 2);

        var hangNut = GiaoDien.TaoHangNut(
            (_, _) => Them(), (_, _) => Sua(), (_, _) => Xoa(), (_, _) => LamMoi());

        var lblGhiChu = new Label
        {
            Text = "Lưu ý: môn học vẫn còn dòng điểm sẽ không xóa được.",
            Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
            ForeColor = GiaoDien.XamChu,
            Dock = DockStyle.Top,
            Height = 30,
            Padding = new Padding(0, 12, 0, 0),
        };

        panel.Controls.Add(lblGhiChu);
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
            var danhSach = new MonHocService(context)
                .TimKiemVaLoc(_txtTimKiem.Text, GiaoDien.LayMaChon(_cboLocKhoa));
            _luoi.DataSource = danhSach;
            _lblTong.Text = $"Tổng số: {danhSach.Count} môn học";
        }
        catch (Exception ex)
        {
            GiaoDien.BaoLoi($"Không tải được danh sách môn học: {ex.Message}");
        }
    }

    private void DoDuLieuLenForm()
    {
        if (_dangTai || _luoi.CurrentRow?.DataBoundItem is not MonHocDto mon)
            return;

        _txtMa.Text = mon.MaMonHoc;
        _txtTenMon.Text = mon.TenMonHoc;
        _numTinChi.Value = Math.Clamp(mon.SoTinChi, 1, 10);
        _numSoTiet.Value = Math.Clamp(mon.SoTiet, 1, 300);
        _numHocKy.Value = Math.Clamp(mon.HocKy, 1, 12);
        GiaoDien.ChonMuc(_cboKhoa, mon.MaKhoa);
    }

    private MonHoc DocTuForm() => new()
    {
        MaMonHoc = _txtMa.Text.Trim(),
        TenMonHoc = _txtTenMon.Text.Trim(),
        SoTinChi = (int)_numTinChi.Value,
        SoTiet = (int)_numSoTiet.Value,
        HocKy = (int)_numHocKy.Value,
        MaKhoa = GiaoDien.LayMaChon(_cboKhoa),
    };

    private void Them() => ThucHien(
        service => service.Them(DocTuForm()), "Đã thêm môn học thành công.");

    private void Sua() => ThucHien(
        service => service.Sua(DocTuForm()), "Đã cập nhật môn học thành công.");

    private void Xoa()
    {
        var ma = _txtMa.Text.Trim();
        if (string.IsNullOrWhiteSpace(ma))
        {
            GiaoDien.BaoLoi("Vui lòng chọn môn học cần xóa trên lưới.");
            return;
        }

        if (!GiaoDien.HoiXacNhan(
                $"Bạn có chắc chắn muốn xóa môn học \"{_txtTenMon.Text.Trim()}\" ({ma}) không?"))
            return;

        if (ThucHien(service => service.Xoa(ma), "Đã xóa môn học thành công."))
            LamMoi();
    }

    private bool ThucHien(Action<MonHocService> thaoTac, string thongBaoThanhCong)
    {
        try
        {
            using var context = _taoContext();
            thaoTac(new MonHocService(context));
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
        _txtTenMon.Clear();
        _numTinChi.Value = 3;
        _numSoTiet.Value = 45;
        _numHocKy.Value = 1;
        _txtTimKiem.Clear();
        if (_cboLocKhoa.Items.Count > 0)
            _cboLocKhoa.SelectedIndex = 0;
        _txtMa.Focus();
    }
}
