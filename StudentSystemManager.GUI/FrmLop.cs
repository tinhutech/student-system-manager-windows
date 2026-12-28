using StudentSystemManager.BUS;
using StudentSystemManager.BUS.Services;
using StudentSystemManager.DAL;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.GUI;

/// <summary>Quản lý lớp học: xem kèm sĩ số, tìm kiếm, thêm/sửa/xóa, làm mới.</summary>
public class FrmLop : Form
{
    private readonly Func<QuanLySinhVienDbContext> _taoContext;
    private readonly Action _khiDuLieuThayDoi;

    private readonly TextBox _txtTimKiem = new();
    private readonly DataGridView _luoi = new();

    private readonly TextBox _txtMa = GiaoDien.TaoONhap();
    private readonly TextBox _txtTenLop = GiaoDien.TaoONhap();
    private readonly ComboBox _cboKhoa = GiaoDien.TaoHopChon();
    private readonly TextBox _txtKhoaHoc = GiaoDien.TaoONhap();
    private readonly Label _lblTong = new()
    {
        Font = GiaoDien.FontDam,
        ForeColor = GiaoDien.ChuChinh,
        Dock = DockStyle.Top,
        Height = 22,
    };

    private bool _dangTai;

    public FrmLop(Func<QuanLySinhVienDbContext> taoContext, Action khiDuLieuThayDoi,
        string? tuKhoaBanDau = null)
    {
        _taoContext = taoContext;
        _khiDuLieuThayDoi = khiDuLieuThayDoi;

        Text = "Quản lý lớp";
        BackColor = GiaoDien.Nen;
        Font = GiaoDien.FontThuong;
        _txtKhoaHoc.PlaceholderText = "Ví dụ: 2024-2028";
        if (!string.IsNullOrWhiteSpace(tuKhoaBanDau))
            _txtTimKiem.Text = tuKhoaBanDau;

        GiaoDien.DinhDangLuoi(_luoi);
        GiaoDien.ThemCot(_luoi, nameof(LopDto.MaLop), "Mã lớp", 120);
        GiaoDien.ThemCot(_luoi, nameof(LopDto.TenLop), "Tên lớp", 260);
        GiaoDien.ThemCot(_luoi, nameof(LopDto.TenKhoa), "Khoa", 240);
        GiaoDien.ThemCot(_luoi, nameof(LopDto.KhoaHoc), "Khóa học", 120,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(LopDto.SoSinhVien), "Số SV", 90,
            DataGridViewContentAlignment.MiddleCenter);
        _luoi.SelectionChanged += (_, _) => DoDuLieuLenForm();

        var thanhTimKiem = GiaoDien.TaoThanhTimKiem(_txtTimKiem,
            "Nhập mã lớp, tên lớp hoặc tên khoa...", (_, _) => TaiDanhSach());

        Controls.Add(GiaoDien.TaoBoCucForm(
            "Quản lý lớp", thanhTimKiem, _luoi, TaoFormNhap()));

        Load += (_, _) =>
        {
            NapDanhSachKhoa();
            TaiDanhSach();
        };
    }

    private Panel TaoFormNhap()
    {
        var panel = new Panel { Dock = DockStyle.Top, AutoSize = true };

        var luoiTruong = GiaoDien.TaoLuoiTruong(2);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Mã lớp", _txtMa), 0, 0);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Tên lớp", _txtTenLop), 1, 0);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Khoa", _cboKhoa), 0, 1);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Khóa học", _txtKhoaHoc), 1, 1);

        var hangNut = GiaoDien.TaoHangNut(
            (_, _) => Them(), (_, _) => Sua(), (_, _) => Xoa(), (_, _) => LamMoi());

        var lblGhiChu = new Label
        {
            Text = "Lưu ý: lớp vẫn còn sinh viên sẽ không xóa được.",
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
            var danhSach = new LopService(context).TimKiem(_txtTimKiem.Text);
            _luoi.DataSource = danhSach;
            _lblTong.Text = $"Tổng số: {danhSach.Count} lớp";
        }
        catch (Exception ex)
        {
            GiaoDien.BaoLoi($"Không tải được danh sách lớp: {ex.Message}");
        }
    }

    private void DoDuLieuLenForm()
    {
        if (_dangTai || _luoi.CurrentRow?.DataBoundItem is not LopDto lop)
            return;

        _txtMa.Text = lop.MaLop;
        _txtTenLop.Text = lop.TenLop;
        GiaoDien.ChonMuc(_cboKhoa, lop.MaKhoa);
        _txtKhoaHoc.Text = lop.KhoaHoc;
    }

    private Lop DocTuForm() => new()
    {
        MaLop = _txtMa.Text.Trim(),
        TenLop = _txtTenLop.Text.Trim(),
        MaKhoa = GiaoDien.LayMaChon(_cboKhoa),
        KhoaHoc = _txtKhoaHoc.Text.Trim(),
    };

    private void Them() => ThucHien(
        service => service.Them(DocTuForm()), "Đã thêm lớp thành công.");

    private void Sua() => ThucHien(
        service => service.Sua(DocTuForm()), "Đã cập nhật lớp thành công.");

    private void Xoa()
    {
        var ma = _txtMa.Text.Trim();
        if (string.IsNullOrWhiteSpace(ma))
        {
            GiaoDien.BaoLoi("Vui lòng chọn lớp cần xóa trên lưới.");
            return;
        }

        if (!GiaoDien.HoiXacNhan(
                $"Bạn có chắc chắn muốn xóa lớp \"{_txtTenLop.Text.Trim()}\" ({ma}) không?"))
            return;

        if (ThucHien(service => service.Xoa(ma), "Đã xóa lớp thành công."))
            LamMoi();
    }

    private bool ThucHien(Action<LopService> thaoTac, string thongBaoThanhCong)
    {
        try
        {
            using var context = _taoContext();
            thaoTac(new LopService(context));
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
        _txtTenLop.Clear();
        _txtKhoaHoc.Clear();
        _txtTimKiem.Clear();
        _txtMa.Focus();
    }
}
