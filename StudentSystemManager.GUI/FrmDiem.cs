using StudentSystemManager.BUS;
using StudentSystemManager.BUS.Services;
using StudentSystemManager.DAL;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.GUI;

/// <summary>
/// Quản lý điểm: xem, tìm theo mã/tên sinh viên, lọc theo lớp/môn/học kỳ,
/// thêm/sửa/xóa, làm mới. Điểm tổng kết và xếp loại tự tính.
/// </summary>
public class FrmDiem : Form
{
    private readonly Func<QuanLySinhVienDbContext> _taoContext;
    private readonly Action _khiDuLieuThayDoi;

    private readonly TextBox _txtTimKiem = new();
    private readonly ComboBox _cboLocLop = GiaoDien.TaoHopChon();
    private readonly ComboBox _cboLocMon = GiaoDien.TaoHopChon();
    private readonly ComboBox _cboLocHocKy = GiaoDien.TaoHopChon();
    private readonly DataGridView _luoi = new();

    private readonly ComboBox _cboSinhVien = GiaoDien.TaoHopChon();
    private readonly ComboBox _cboMonHoc = GiaoDien.TaoHopChon();
    private readonly NumericUpDown _numHocKy = TaoONhapSo(1, 12, 1, 0);
    private readonly NumericUpDown _numQuaTrinh = TaoONhapSo(0, 10, 0, 2);
    private readonly NumericUpDown _numCuoiKy = TaoONhapSo(0, 10, 0, 2);
    private readonly TextBox _txtGhiChu = GiaoDien.TaoONhap();
    private readonly Label _lblKetQua = new()
    {
        Font = new Font("Segoe UI", 11F, FontStyle.Bold),
        ForeColor = GiaoDien.ChuChinh,
        Dock = DockStyle.Top,
        Height = 24,
    };
    private readonly Label _lblTong = new()
    {
        Font = GiaoDien.FontDam,
        ForeColor = GiaoDien.ChuChinh,
        Dock = DockStyle.Top,
        Height = 22,
    };

    private int? _idDangChon;
    private bool _dangTai;

    public FrmDiem(Func<QuanLySinhVienDbContext> taoContext, Action khiDuLieuThayDoi,
        string? tuKhoaBanDau = null)
    {
        _taoContext = taoContext;
        _khiDuLieuThayDoi = khiDuLieuThayDoi;

        Text = "Quản lý điểm";
        BackColor = GiaoDien.Nen;
        Font = GiaoDien.FontThuong;
        if (!string.IsNullOrWhiteSpace(tuKhoaBanDau))
            _txtTimKiem.Text = tuKhoaBanDau;

        GiaoDien.DinhDangLuoi(_luoi);
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.MaSinhVien), "Mã SV", 115);
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.HoTen), "Họ tên", 180);
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.MaLop), "Lớp", 105,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.TenMonHoc), "Môn học", 190);
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.HocKy), "Học kỳ", 80,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.DiemQuaTrinh), "Quá trình", 95,
            DataGridViewContentAlignment.MiddleCenter, "0.00");
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.DiemCuoiKy), "Cuối kỳ", 90,
            DataGridViewContentAlignment.MiddleCenter, "0.00");
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.DiemTongKet), "Tổng kết", 95,
            DataGridViewContentAlignment.MiddleCenter, "0.00");
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.XepLoai), "Xếp loại", 110,
            DataGridViewContentAlignment.MiddleCenter);
        _luoi.SelectionChanged += (_, _) => DoDuLieuLenForm();

        _cboLocHocKy.Items.Add(new MucChon(string.Empty, "Tất cả học kỳ"));
        for (var hk = 1; hk <= 12; hk++)
            _cboLocHocKy.Items.Add(new MucChon(hk.ToString(), $"Học kỳ {hk}"));
        _cboLocHocKy.SelectedIndex = 0;

        _cboLocLop.SelectedIndexChanged += (_, _) => { if (!_dangTai) TaiDanhSach(); };
        _cboLocMon.SelectedIndexChanged += (_, _) => { if (!_dangTai) TaiDanhSach(); };
        _cboLocHocKy.SelectedIndexChanged += (_, _) => { if (!_dangTai) TaiDanhSach(); };
        _numQuaTrinh.ValueChanged += (_, _) => CapNhatKetQua();
        _numCuoiKy.ValueChanged += (_, _) => CapNhatKetQua();

        var thanhTimKiem = GiaoDien.TaoThanhTimKiem(_txtTimKiem,
            "Nhập mã hoặc họ tên sinh viên...", (_, _) => TaiDanhSach(),
            _cboLocLop, _cboLocMon, _cboLocHocKy);

        Controls.Add(GiaoDien.TaoBoCucForm(
            "Quản lý điểm", thanhTimKiem, _luoi, TaoFormNhap()));

        Load += (_, _) =>
        {
            NapDuLieuChon();
            TaiDanhSach();
            CapNhatKetQua();
        };
    }

    private static NumericUpDown TaoONhapSo(int nhoNhat, int lonNhat, int macDinh, int soThapPhan) => new()
    {
        Minimum = nhoNhat,
        Maximum = lonNhat,
        Value = macDinh,
        DecimalPlaces = soThapPhan,
        Increment = soThapPhan > 0 ? 0.25M : 1M,
        Font = GiaoDien.FontThuong,
        Dock = DockStyle.Fill,
    };

    private Panel TaoFormNhap()
    {
        var panel = new Panel { Dock = DockStyle.Top, AutoSize = true };

        var luoiTruong = GiaoDien.TaoLuoiTruong(3);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Sinh viên", _cboSinhVien), 0, 0);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Môn học", _cboMonHoc), 1, 0);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Học kỳ", _numHocKy), 0, 1);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Ghi chú", _txtGhiChu), 1, 1);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Điểm quá trình (0-10)", _numQuaTrinh), 0, 2);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Điểm cuối kỳ (0-10)", _numCuoiKy), 1, 2);

        var hangNut = GiaoDien.TaoHangNut(
            (_, _) => Them(), (_, _) => Sua(), (_, _) => Xoa(), (_, _) => LamMoi());

        var lblCongThuc = new Label
        {
            Text = "Điểm tổng kết = 0,4 × quá trình + 0,6 × cuối kỳ.",
            Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
            ForeColor = GiaoDien.XamChu,
            Dock = DockStyle.Top,
            Height = 22,
            Padding = new Padding(0, 8, 0, 0),
        };

        panel.Controls.Add(lblCongThuc);
        panel.Controls.Add(_lblKetQua);
        panel.Controls.Add(_lblTong);
        panel.Controls.Add(hangNut);
        panel.Controls.Add(luoiTruong);
        return panel;
    }

    private void NapDuLieuChon()
    {
        try
        {
            using var context = _taoContext();
            var danhSachLop = new LopService(context).LayTatCa();
            var danhSachMon = new MonHocService(context).LayTatCa();
            var danhSachSinhVien = new SinhVienService(context).LayTatCa();

            _dangTai = true;
            GiaoDien.NapMucChon(_cboLocLop,
                new[] { new MucChon(string.Empty, "Tất cả lớp") }
                    .Concat(danhSachLop.Select(l => new MucChon(l.MaLop, l.HienThi))));
            GiaoDien.NapMucChon(_cboLocMon,
                new[] { new MucChon(string.Empty, "Tất cả môn học") }
                    .Concat(danhSachMon.Select(m => new MucChon(m.MaMonHoc, m.HienThi))));
            GiaoDien.NapMucChon(_cboSinhVien,
                danhSachSinhVien.Select(s => new MucChon(
                    s.MaSinhVien, $"{s.MaSinhVien} - {s.HoTen}")));
            GiaoDien.NapMucChon(_cboMonHoc,
                danhSachMon.Select(m => new MucChon(m.MaMonHoc, m.HienThi)));
            _dangTai = false;
        }
        catch (Exception ex)
        {
            _dangTai = false;
            GiaoDien.BaoLoi($"Không tải được dữ liệu chọn: {ex.Message}");
        }
    }

    private void TaiDanhSach()
    {
        try
        {
            var maHocKy = GiaoDien.LayMaChon(_cboLocHocKy);
            int? hocKy = string.IsNullOrEmpty(maHocKy) ? null : int.Parse(maHocKy);

            using var context = _taoContext();
            var danhSach = new DiemService(context).Loc(
                GiaoDien.LayMaChon(_cboLocLop),
                GiaoDien.LayMaChon(_cboLocMon),
                hocKy,
                _txtTimKiem.Text);
            _luoi.DataSource = danhSach;
            _lblTong.Text = $"Tổng số: {danhSach.Count} dòng điểm";
        }
        catch (Exception ex)
        {
            GiaoDien.BaoLoi($"Không tải được bảng điểm: {ex.Message}");
        }
    }

    private void DoDuLieuLenForm()
    {
        if (_dangTai || _luoi.CurrentRow?.DataBoundItem is not DiemDto diem)
            return;

        _idDangChon = diem.Id;
        GiaoDien.ChonMuc(_cboSinhVien, diem.MaSinhVien);
        GiaoDien.ChonMuc(_cboMonHoc, diem.MaMonHoc);
        _numHocKy.Value = Math.Clamp(diem.HocKy, 1, 12);
        _numQuaTrinh.Value = diem.DiemQuaTrinh;
        _numCuoiKy.Value = diem.DiemCuoiKy;
        _txtGhiChu.Text = diem.GhiChu ?? string.Empty;
        CapNhatKetQua();
    }

    private void CapNhatKetQua()
    {
        var tongKet = Diem.TinhDiemTongKet(_numQuaTrinh.Value, _numCuoiKy.Value);
        _lblKetQua.Text = $"Tổng kết: {tongKet:0.00}  -  Xếp loại: {Diem.TinhXepLoai(tongKet)}";
    }

    private Diem DocTuForm() => new()
    {
        Id = _idDangChon ?? 0,
        MaSinhVien = GiaoDien.LayMaChon(_cboSinhVien),
        MaMonHoc = GiaoDien.LayMaChon(_cboMonHoc),
        HocKy = (int)_numHocKy.Value,
        DiemQuaTrinh = _numQuaTrinh.Value,
        DiemCuoiKy = _numCuoiKy.Value,
        GhiChu = _txtGhiChu.Text.Trim(),
    };

    private void Them() => ThucHien(
        service => service.Them(DocTuForm()), "Đã thêm điểm thành công.");

    private void Sua()
    {
        if (_idDangChon == null)
        {
            GiaoDien.BaoLoi("Vui lòng chọn dòng điểm cần sửa trên lưới.");
            return;
        }
        ThucHien(service => service.Sua(DocTuForm()), "Đã cập nhật điểm thành công.");
    }

    private void Xoa()
    {
        if (_idDangChon == null ||
            _luoi.CurrentRow?.DataBoundItem is not DiemDto diem)
        {
            GiaoDien.BaoLoi("Vui lòng chọn dòng điểm cần xóa trên lưới.");
            return;
        }

        if (!GiaoDien.HoiXacNhan(
                $"Bạn có chắc chắn muốn xóa điểm môn \"{diem.TenMonHoc}\" " +
                $"của sinh viên \"{diem.HoTen}\" ở học kỳ {diem.HocKy} không?"))
            return;

        var id = _idDangChon.Value;
        if (ThucHien(service => service.Xoa(id), "Đã xóa điểm thành công."))
            LamMoi();
    }

    private bool ThucHien(Action<DiemService> thaoTac, string thongBaoThanhCong)
    {
        try
        {
            using var context = _taoContext();
            thaoTac(new DiemService(context));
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
        _idDangChon = null;
        _numHocKy.Value = 1;
        _numQuaTrinh.Value = 0;
        _numCuoiKy.Value = 0;
        _txtGhiChu.Clear();
        _txtTimKiem.Clear();
        if (_cboLocLop.Items.Count > 0) _cboLocLop.SelectedIndex = 0;
        if (_cboLocMon.Items.Count > 0) _cboLocMon.SelectedIndex = 0;
        _cboLocHocKy.SelectedIndex = 0;
        CapNhatKetQua();
    }
}
