using StudentSystemManager.BUS.Services;
using StudentSystemManager.DAL;

namespace StudentSystemManager.GUI;

/// <summary>Kết quả tìm nhanh toàn cục: loại đối tượng và mã để mở đúng tab.</summary>
public record KetQuaTimKiem(string Loai, string Ma, string Ten, string ThongTin);

/// <summary>
/// Hộp tìm nhanh toàn cục: tìm sinh viên, giáo viên, lớp, khoa, môn học, điểm theo mã/tên.
/// Chọn một kết quả (bấm đúp hoặc nút "Mở") để mở đúng tab quản lý.
/// </summary>
public class FrmTimKiemNhanh : Form
{
    private readonly Func<QuanLySinhVienDbContext> _taoContext;
    private readonly TextBox _txtTuKhoa = new();
    private readonly DataGridView _luoi = new();

    /// <summary>Kết quả người dùng đã chọn, null nếu đóng hộp thoại.</summary>
    public KetQuaTimKiem? KetQuaDaChon { get; private set; }

    public FrmTimKiemNhanh(Func<QuanLySinhVienDbContext> taoContext)
    {
        _taoContext = taoContext;

        Text = "Tìm kiếm nhanh";
        Font = GiaoDien.FontThuong;
        BackColor = GiaoDien.Nen;
        ClientSize = new Size(760, 520);
        MinimumSize = new Size(640, 420);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.Sizable;

        GiaoDien.DinhDangLuoi(_luoi);
        GiaoDien.ThemCot(_luoi, nameof(KetQuaTimKiem.Loai), "Loại", 120);
        GiaoDien.ThemCot(_luoi, nameof(KetQuaTimKiem.Ma), "Mã", 150);
        GiaoDien.ThemCot(_luoi, nameof(KetQuaTimKiem.Ten), "Tên", 260);
        GiaoDien.ThemCot(_luoi, nameof(KetQuaTimKiem.ThongTin), "Thông tin", 260);
        _luoi.CellDoubleClick += (_, _) => ChonKetQua();

        var thanhTimKiem = GiaoDien.TaoThanhTimKiem(_txtTuKhoa,
            "Nhập mã hoặc tên sinh viên, giáo viên, lớp, khoa, môn học...",
            (_, _) => TimKiem());
        thanhTimKiem.Dock = DockStyle.Top;
        thanhTimKiem.Height = 54;

        var hangNut = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 56,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(12, 8, 12, 8),
        };
        var btnDong = GiaoDien.TaoNutPhu("Đóng", 110);
        btnDong.Click += (_, _) => Close();
        var btnMo = GiaoDien.TaoNutChinh("Mở", 110);
        btnMo.Click += (_, _) => ChonKetQua();
        hangNut.Controls.Add(btnDong);
        hangNut.Controls.Add(btnMo);

        var theLuoi = GiaoDien.TaoThe(6);
        theLuoi.Dock = DockStyle.Fill;
        theLuoi.Margin = new Padding(12, 0, 12, 0);
        theLuoi.Controls.Add(_luoi);

        Controls.Add(theLuoi);
        Controls.Add(hangNut);
        Controls.Add(thanhTimKiem);

        Load += (_, _) => _txtTuKhoa.Focus();
    }

    private void TimKiem()
    {
        var tuKhoa = _txtTuKhoa.Text.Trim();
        if (string.IsNullOrWhiteSpace(tuKhoa))
        {
            GiaoDien.BaoLoi("Vui lòng nhập từ khóa tìm kiếm.");
            return;
        }

        try
        {
            using var context = _taoContext();
            var ketQua = new List<KetQuaTimKiem>();

            ketQua.AddRange(new SinhVienService(context).TimKiem(tuKhoa)
                .Select(s => new KetQuaTimKiem("Sinh Viên", s.MaSinhVien, s.HoTen,
                    $"Lớp {s.MaLop} - {s.HeDaoTao}")));
            ketQua.AddRange(new GiaoVienService(context).TimKiem(tuKhoa)
                .Select(g => new KetQuaTimKiem("Giáo Viên", g.MaGiaoVien, g.HoTen,
                    $"Khoa {g.TenKhoa} - {g.HocVi}")));
            ketQua.AddRange(new LopService(context).TimKiem(tuKhoa)
                .Select(l => new KetQuaTimKiem("Lớp", l.MaLop, l.TenLop,
                    $"Khoa {l.TenKhoa} - {l.SoSinhVien} sinh viên")));
            ketQua.AddRange(new KhoaService(context).TimKiem(tuKhoa)
                .Select(k => new KetQuaTimKiem("Khoa", k.MaKhoa, k.TenKhoa,
                    $"Trưởng khoa {k.TruongKhoa}")));
            ketQua.AddRange(new DiemService(context).TimKiem(tuKhoa)
                .Select(d => new KetQuaTimKiem("Điểm", d.MaSinhVien, d.HoTen,
                    $"{d.TenMonHoc} - học kỳ {d.HocKy} - tổng kết {d.DiemTongKet:0.0}")));
            ketQua.AddRange(new MonHocService(context).TimKiem(tuKhoa)
                .Select(m => new KetQuaTimKiem("Môn Học", m.MaMonHoc, m.TenMonHoc,
                    $"Khoa {m.TenKhoa} - {m.SoTinChi} tín chỉ")));

            _luoi.DataSource = ketQua;
            if (ketQua.Count == 0)
                GiaoDien.BaoLoi($"Không tìm thấy kết quả nào cho từ khóa \"{tuKhoa}\".");
        }
        catch (Exception ex)
        {
            GiaoDien.BaoLoi($"Không tìm kiếm được: {ex.Message}");
        }
    }

    private void ChonKetQua()
    {
        if (_luoi.CurrentRow?.DataBoundItem is not KetQuaTimKiem ketQua)
        {
            GiaoDien.BaoLoi("Vui lòng chọn một kết quả trên lưới.");
            return;
        }

        KetQuaDaChon = ketQua;
        DialogResult = DialogResult.OK;
        Close();
    }
}
