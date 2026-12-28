using StudentSystemManager.BUS;
using StudentSystemManager.BUS.Services;
using StudentSystemManager.DAL;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.GUI;

/// <summary>Quản lý khoa: xem kèm số lớp/giáo viên/môn, tìm kiếm, thêm/sửa/xóa, làm mới.</summary>
public class FrmKhoa : Form
{
    private readonly Func<QuanLySinhVienDbContext> _taoContext;
    private readonly Action _khiDuLieuThayDoi;

    private readonly TextBox _txtTimKiem = new();
    private readonly DataGridView _luoi = new();

    private readonly TextBox _txtMa = GiaoDien.TaoONhap();
    private readonly TextBox _txtTenKhoa = GiaoDien.TaoONhap();
    private readonly TextBox _txtTruongKhoa = GiaoDien.TaoONhap();
    private readonly TextBox _txtSoDienThoai = GiaoDien.TaoONhap();
    private readonly TextBox _txtEmail = GiaoDien.TaoONhap();
    private readonly Label _lblTong = new()
    {
        Font = GiaoDien.FontDam,
        ForeColor = GiaoDien.ChuChinh,
        Dock = DockStyle.Top,
        Height = 22,
    };

    public FrmKhoa(Func<QuanLySinhVienDbContext> taoContext, Action khiDuLieuThayDoi,
        string? tuKhoaBanDau = null)
    {
        _taoContext = taoContext;
        _khiDuLieuThayDoi = khiDuLieuThayDoi;

        Text = "Quản lý khoa";
        BackColor = GiaoDien.Nen;
        Font = GiaoDien.FontThuong;
        _txtSoDienThoai.MaxLength = 10;
        if (!string.IsNullOrWhiteSpace(tuKhoaBanDau))
            _txtTimKiem.Text = tuKhoaBanDau;

        GiaoDien.DinhDangLuoi(_luoi);
        GiaoDien.ThemCot(_luoi, nameof(KhoaDto.MaKhoa), "Mã khoa", 100);
        GiaoDien.ThemCot(_luoi, nameof(KhoaDto.TenKhoa), "Tên khoa", 230);
        GiaoDien.ThemCot(_luoi, nameof(KhoaDto.TruongKhoa), "Trưởng khoa", 180);
        GiaoDien.ThemCot(_luoi, nameof(KhoaDto.SoDienThoai), "SĐT", 115,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(KhoaDto.Email), "Email", 220);
        GiaoDien.ThemCot(_luoi, nameof(KhoaDto.SoLop), "Số lớp", 80,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(KhoaDto.SoGiaoVien), "Giáo viên", 95,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(KhoaDto.SoMonHoc), "Môn học", 85,
            DataGridViewContentAlignment.MiddleCenter);
        _luoi.SelectionChanged += (_, _) => DoDuLieuLenForm();

        var thanhTimKiem = GiaoDien.TaoThanhTimKiem(_txtTimKiem,
            "Nhập mã khoa, tên khoa hoặc trưởng khoa...", (_, _) => TaiDanhSach());

        Controls.Add(GiaoDien.TaoBoCucForm(
            "Quản lý khoa", thanhTimKiem, _luoi, TaoFormNhap()));

        Load += (_, _) => TaiDanhSach();
    }

    private Panel TaoFormNhap()
    {
        var panel = new Panel { Dock = DockStyle.Top, AutoSize = true };

        var luoiTruong = GiaoDien.TaoLuoiTruong(3);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Mã khoa", _txtMa), 0, 0);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Tên khoa", _txtTenKhoa), 1, 0);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Trưởng khoa", _txtTruongKhoa), 0, 1);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Số điện thoại", _txtSoDienThoai), 1, 1);
        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Email", _txtEmail), 0, 2);

        var hangNut = GiaoDien.TaoHangNut(
            (_, _) => Them(), (_, _) => Sua(), (_, _) => Xoa(), (_, _) => LamMoi());

        var lblGhiChu = new Label
        {
            Text = "Lưu ý: khoa vẫn còn lớp, giáo viên hoặc môn học sẽ không xóa được.",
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

    private void TaiDanhSach()
    {
        try
        {
            using var context = _taoContext();
            var danhSach = new KhoaService(context).TimKiem(_txtTimKiem.Text);
            _luoi.DataSource = danhSach;
            _lblTong.Text = $"Tổng số: {danhSach.Count} khoa";
        }
        catch (Exception ex)
        {
            GiaoDien.BaoLoi($"Không tải được danh sách khoa: {ex.Message}");
        }
    }

    private void DoDuLieuLenForm()
    {
        if (_luoi.CurrentRow?.DataBoundItem is not KhoaDto khoa)
            return;

        _txtMa.Text = khoa.MaKhoa;
        _txtTenKhoa.Text = khoa.TenKhoa;
        _txtTruongKhoa.Text = khoa.TruongKhoa;
        _txtSoDienThoai.Text = khoa.SoDienThoai;
        _txtEmail.Text = khoa.Email;
    }

    private Khoa DocTuForm() => new()
    {
        MaKhoa = _txtMa.Text.Trim(),
        TenKhoa = _txtTenKhoa.Text.Trim(),
        TruongKhoa = _txtTruongKhoa.Text.Trim(),
        SoDienThoai = _txtSoDienThoai.Text.Trim(),
        Email = _txtEmail.Text.Trim(),
    };

    private void Them() => ThucHien(
        service => service.Them(DocTuForm()), "Đã thêm khoa thành công.");

    private void Sua() => ThucHien(
        service => service.Sua(DocTuForm()), "Đã cập nhật khoa thành công.");

    private void Xoa()
    {
        var ma = _txtMa.Text.Trim();
        if (string.IsNullOrWhiteSpace(ma))
        {
            GiaoDien.BaoLoi("Vui lòng chọn khoa cần xóa trên lưới.");
            return;
        }

        if (!GiaoDien.HoiXacNhan(
                $"Bạn có chắc chắn muốn xóa khoa \"{_txtTenKhoa.Text.Trim()}\" ({ma}) không?"))
            return;

        if (ThucHien(service => service.Xoa(ma), "Đã xóa khoa thành công."))
            LamMoi();
    }

    private bool ThucHien(Action<KhoaService> thaoTac, string thongBaoThanhCong)
    {
        try
        {
            using var context = _taoContext();
            thaoTac(new KhoaService(context));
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
        _txtTenKhoa.Clear();
        _txtTruongKhoa.Clear();
        _txtSoDienThoai.Clear();
        _txtEmail.Clear();
        _txtTimKiem.Clear();
        _txtMa.Focus();
    }
}
