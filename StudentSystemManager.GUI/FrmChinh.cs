using System.Globalization;
using StudentSystemManager.BUS.Services;
using StudentSystemManager.DAL;

namespace StudentSystemManager.GUI;

/// <summary>
/// Form chính: menu phía trên, danh sách chức năng bên trái, dòng thống kê
/// ngắn, vùng nội dung nhúng các form con và thanh trạng thái phía dưới.
/// </summary>
public class FrmChinh : Form
{
    private readonly Func<QuanLySinhVienDbContext> _taoContext;

    private readonly Panel _vungNoiDung = new() { Dock = DockStyle.Fill, BackColor = GiaoDien.Nen };
    private readonly Label _lblThongKe = new();
    private readonly Label _lblDongHo = new();
    private readonly ToolStripStatusLabel _lblTrangThai = new("Sẵn sàng");
    private readonly List<Button> _nutDieuHuong = new();
    private Form? _formConHienTai;
    private string _mucDangMo = string.Empty;

    public FrmChinh(Func<QuanLySinhVienDbContext> taoContext)
    {
        _taoContext = taoContext;

        Text = "Quản lý sinh viên";
        Font = GiaoDien.FontThuong;
        BackColor = GiaoDien.Nen;
        ClientSize = new Size(1280, 800);
        MinimumSize = new Size(980, 640);
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(TaoVungChinh());
        Controls.Add(TaoThanhBen());
        Controls.Add(TaoThanhTrangThai());
        Controls.Add(TaoMenu());

        var dongHo = new System.Windows.Forms.Timer { Interval = 1000 };
        dongHo.Tick += (_, _) => CapNhatDongHo();
        dongHo.Start();
        CapNhatDongHo();

        // Chế độ demo chụp/quay: thông báo hiện trên thanh trạng thái
        // thay vì hộp thoại, để video không bị chặn chờ bấm OK.
        GiaoDien.ThongBaoTrangThai += thongBao => _lblTrangThai.Text = thongBao;

        Load += (_, _) =>
        {
            CapNhatThongKe();
            HienThiTrangChu();
        };
    }

    // ------------------------------------------------------------- Menu

    private MenuStrip TaoMenu()
    {
        var menu = new MenuStrip
        {
            BackColor = GiaoDien.Nen,
            Font = GiaoDien.FontThuong,
            Padding = new Padding(6, 2, 0, 2),
        };

        var heThong = new ToolStripMenuItem("Hệ Thống");
        heThong.DropDownItems.Add(new ToolStripMenuItem("Làm mới dữ liệu", null,
            (_, _) => LamMoiDuLieu()) { ShortcutKeys = Keys.Control | Keys.R });
        heThong.DropDownItems.Add(new ToolStripMenuItem("Báo cáo", null,
            (_, _) => MoBaoCao()) { ShortcutKeys = Keys.Control | Keys.P });
        heThong.DropDownItems.Add(new ToolStripSeparator());
        heThong.DropDownItems.Add("Thoát", null, (_, _) => Close());

        var chucNang = new ToolStripMenuItem("Chức năng");
        chucNang.DropDownItems.Add(new ToolStripMenuItem("Sinh Viên", null,
            (_, _) => MoSinhVien()) { ShortcutKeys = Keys.F1 });
        chucNang.DropDownItems.Add(new ToolStripMenuItem("Giáo Viên", null,
            (_, _) => MoGiaoVien()) { ShortcutKeys = Keys.F2 });
        chucNang.DropDownItems.Add(new ToolStripMenuItem("Lớp", null,
            (_, _) => MoLop()) { ShortcutKeys = Keys.F3 });
        chucNang.DropDownItems.Add(new ToolStripMenuItem("Khoa", null,
            (_, _) => MoKhoa()) { ShortcutKeys = Keys.F4 });
        chucNang.DropDownItems.Add(new ToolStripMenuItem("Môn Học", null,
            (_, _) => MoMonHoc()) { ShortcutKeys = Keys.F5 });
        chucNang.DropDownItems.Add(new ToolStripMenuItem("Điểm", null,
            (_, _) => MoDiem()) { ShortcutKeys = Keys.F6 });
        chucNang.DropDownItems.Add(new ToolStripSeparator());
        chucNang.DropDownItems.Add("Báo Cáo", null, (_, _) => MoBaoCao());

        var timKiem = new ToolStripMenuItem("Tìm Kiếm");
        timKiem.DropDownItems.Add(new ToolStripMenuItem("Tìm nhanh...", null,
            (_, _) => MoTimKiemNhanh()) { ShortcutKeys = Keys.Control | Keys.F });
        timKiem.DropDownItems.Add(new ToolStripSeparator());
        timKiem.DropDownItems.Add("Tìm sinh viên", null, (_, _) => MoSinhVien());
        timKiem.DropDownItems.Add("Tìm giáo viên", null, (_, _) => MoGiaoVien());
        timKiem.DropDownItems.Add("Tìm lớp", null, (_, _) => MoLop());
        timKiem.DropDownItems.Add("Tìm môn học", null, (_, _) => MoMonHoc());
        timKiem.DropDownItems.Add("Tìm khoa", null, (_, _) => MoKhoa());
        timKiem.DropDownItems.Add("Tìm điểm", null, (_, _) => MoDiem());

        var thongTin = new ToolStripMenuItem("Thông tin phần mềm");
        thongTin.DropDownItems.Add("Giới thiệu", null, (_, _) => GiaoDien.BaoThongTin(
            "Phần mềm quản lý sinh viên\n\n" +
            "Quản lý sinh viên, giáo viên, lớp, khoa, môn học và điểm.\n" +
            "Chức năng: xem, thêm, sửa, xóa, tìm kiếm, lọc và xuất báo cáo PDF/Excel.\n" +
            "Cơ sở dữ liệu: SQL Server (QuanLySinhVien).\n" +
            $"Người dùng: {ThongTinNguoiDung.HoTen} ({ThongTinNguoiDung.Email}).",
            "Thông tin phần mềm"));
        thongTin.DropDownItems.Add("Hướng dẫn sử dụng", null, (_, _) => GiaoDien.BaoThongTin(
            "Sinh Viên (F1), Giáo Viên (F2), Lớp (F3), Khoa (F4), Môn Học (F5), Điểm (F6).\n" +
            "Báo Cáo: Ctrl+P. Tìm nhanh: Ctrl+F. Làm mới dữ liệu: Ctrl+R.\n" +
            "Bấm vào một dòng trên lưới để thông tin hiện lên ô nhập, sửa rồi bấm \"Sửa\".\n" +
            "Dữ liệu đang được dùng (lớp còn sinh viên, khoa còn lớp...) sẽ không xóa được.",
            "Hướng dẫn sử dụng"));

        menu.Items.AddRange(new ToolStripItem[] { heThong, chucNang, timKiem, thongTin });
        MainMenuStrip = menu;
        return menu;
    }

    // ------------------------------------------------- Thanh bên trái

    private Panel TaoThanhBen()
    {
        var thanhBen = new Panel
        {
            Dock = DockStyle.Left,
            Width = 190,
            BackColor = GiaoDien.NenThanhBen,
            Padding = new Padding(10, 12, 10, 10),
        };

        var lblTen = new Label
        {
            Text = "Chức năng",
            Font = GiaoDien.FontDam,
            ForeColor = GiaoDien.ChuChinh,
            Dock = DockStyle.Top,
            Height = 28,
        };

        var lblNguoiDung = new Label
        {
            Text = $"{ThongTinNguoiDung.HoTen}\n{ThongTinNguoiDung.Email}",
            Font = new Font("Segoe UI", 9F),
            ForeColor = GiaoDien.XamChu,
            Dock = DockStyle.Bottom,
            Height = 40,
        };

        // Thêm theo thứ tự ngược vì Dock Top xếp chồng từ trên xuống.
        thanhBen.Controls.Add(TaoNutDieuHuong("Báo Cáo", () => MoBaoCao()));
        thanhBen.Controls.Add(TaoNutDieuHuong("Điểm", () => MoDiem()));
        thanhBen.Controls.Add(TaoNutDieuHuong("Môn Học", () => MoMonHoc()));
        thanhBen.Controls.Add(TaoNutDieuHuong("Khoa", () => MoKhoa()));
        thanhBen.Controls.Add(TaoNutDieuHuong("Lớp", () => MoLop()));
        thanhBen.Controls.Add(TaoNutDieuHuong("Giáo Viên", () => MoGiaoVien()));
        thanhBen.Controls.Add(TaoNutDieuHuong("Sinh Viên", () => MoSinhVien()));
        thanhBen.Controls.Add(lblTen);
        thanhBen.Controls.Add(lblNguoiDung);
        return thanhBen;
    }

    private Button TaoNutDieuHuong(string text, Action khiBam)
    {
        var nut = new Button
        {
            Text = text,
            Dock = DockStyle.Top,
            Height = 36,
            Font = GiaoDien.FontThuong,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 0, 0),
            BackColor = GiaoDien.NenThanhBen,
            ForeColor = GiaoDien.ChuChinh,
            Margin = new Padding(0, 0, 0, 2),
        };
        nut.FlatAppearance.BorderSize = 0;
        nut.FlatAppearance.MouseOverBackColor = GiaoDien.NenDiChuot;
        nut.Click += (_, _) => khiBam();
        _nutDieuHuong.Add(nut);
        return nut;
    }

    private void DanhDauMucDangMo(string text)
    {
        _mucDangMo = text;
        foreach (var nut in _nutDieuHuong)
        {
            var dangMo = nut.Text.Trim() == text;
            nut.BackColor = dangMo ? GiaoDien.NenDangChon : GiaoDien.NenThanhBen;
            nut.Font = dangMo ? GiaoDien.FontDam : GiaoDien.FontThuong;
        }
    }

    // ---------------------------------------------------- Vùng chính

    private Panel TaoVungChinh()
    {
        var vung = new Panel { Dock = DockStyle.Fill, BackColor = GiaoDien.Nen };
        vung.Controls.Add(_vungNoiDung);
        vung.Controls.Add(TaoDongThongKe());
        return vung;
    }

    /// <summary>Dòng thống kê ngắn phía trên vùng nội dung, kèm đồng hồ.</summary>
    private Panel TaoDongThongKe()
    {
        var dong = new Panel
        {
            Dock = DockStyle.Top,
            Height = 32,
            BackColor = Color.White,
            Padding = new Padding(14, 0, 14, 0),
        };

        _lblThongKe.Font = GiaoDien.FontThuong;
        _lblThongKe.ForeColor = GiaoDien.ChuChinh;
        _lblThongKe.Dock = DockStyle.Fill;
        _lblThongKe.TextAlign = ContentAlignment.MiddleLeft;

        _lblDongHo.Font = GiaoDien.FontThuong;
        _lblDongHo.ForeColor = GiaoDien.XamChu;
        _lblDongHo.Dock = DockStyle.Right;
        _lblDongHo.Width = 260;
        _lblDongHo.TextAlign = ContentAlignment.MiddleRight;

        var duongKe = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 1,
            BackColor = GiaoDien.Vien,
        };

        dong.Controls.Add(_lblThongKe);
        dong.Controls.Add(_lblDongHo);
        dong.Controls.Add(duongKe);
        return dong;
    }

    private StatusStrip TaoThanhTrangThai()
    {
        var thanh = new StatusStrip
        {
            BackColor = GiaoDien.Nen,
            Font = GiaoDien.FontThuong,
        };
        _lblTrangThai.Spring = true;
        _lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
        thanh.Items.Add(_lblTrangThai);
        thanh.Items.Add(new ToolStripStatusLabel("Cơ sở dữ liệu: QuanLySinhVien"));
        thanh.Items.Add(new ToolStripStatusLabel(
            $"{ThongTinNguoiDung.HoTen} - {ThongTinNguoiDung.Email}"));
        return thanh;
    }

    // ------------------------------------------------------- Điều hướng

    private void HienThiTrangChu()
    {
        DanhDauMucDangMo(string.Empty);
        DongFormCon();

        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 12, 14, 14) };
        var the = GiaoDien.TaoThe(20);
        the.Dock = DockStyle.Fill;

        var lblTieuDe = new Label
        {
            Text = "Trang chủ",
            Font = GiaoDien.FontTieuDe,
            ForeColor = GiaoDien.ChuChinh,
            Dock = DockStyle.Top,
            Height = 34,
        };
        var lblMoTa = new Label
        {
            Text =
                $"Xin chào {ThongTinNguoiDung.HoTen}.\n\n" +
                "Chọn một chức năng ở danh sách bên trái hoặc trên menu:\n\n" +
                "Sinh Viên (F1): xem, thêm, sửa, xóa, tìm kiếm và lọc sinh viên theo lớp.\n" +
                "Giáo Viên (F2): quản lý giáo viên theo khoa, học vị.\n" +
                "Lớp (F3) và Khoa (F4): quản lý lớp học, khoa đào tạo.\n" +
                "Môn Học (F5): quản lý môn học, tín chỉ, số tiết, học kỳ.\n" +
                "Điểm (F6): nhập điểm quá trình, cuối kỳ; tổng kết và xếp loại tự tính.\n" +
                "Báo Cáo (Ctrl+P): xem trước và xuất danh sách, bảng điểm ra PDF, Excel.\n" +
                "Tìm nhanh (Ctrl+F): tìm sinh viên, giáo viên, lớp, khoa, môn học, điểm.",
            Font = new Font("Segoe UI", 10.5F),
            ForeColor = GiaoDien.ChuChinh,
            Dock = DockStyle.Fill,
        };

        the.Controls.Add(lblMoTa);
        the.Controls.Add(lblTieuDe);
        panel.Controls.Add(the);

        _vungNoiDung.Controls.Clear();
        _vungNoiDung.Controls.Add(panel);
        Text = "Quản lý sinh viên - Trang chủ";
        _lblTrangThai.Text = "Trang chủ";
    }

    private void MoSinhVien(string? tuKhoa = null) =>
        MoFormCon(new FrmSinhVien(_taoContext, CapNhatThongKe, tuKhoa), "Sinh Viên");

    private void MoGiaoVien(string? tuKhoa = null) =>
        MoFormCon(new FrmGiaoVien(_taoContext, CapNhatThongKe, tuKhoa), "Giáo Viên");

    private void MoLop(string? tuKhoa = null) =>
        MoFormCon(new FrmLop(_taoContext, CapNhatThongKe, tuKhoa), "Lớp");

    private void MoKhoa(string? tuKhoa = null) =>
        MoFormCon(new FrmKhoa(_taoContext, CapNhatThongKe, tuKhoa), "Khoa");

    private void MoMonHoc(string? tuKhoa = null) =>
        MoFormCon(new FrmMonHoc(_taoContext, CapNhatThongKe, tuKhoa), "Môn Học");

    private void MoDiem(string? tuKhoa = null) =>
        MoFormCon(new FrmDiem(_taoContext, CapNhatThongKe, tuKhoa), "Điểm");

    private void MoBaoCao() =>
        MoFormCon(new FrmBaoCao(_taoContext), "Báo Cáo");

    private void MoFormCon(Form formCon, string tenMuc)
    {
        DanhDauMucDangMo(tenMuc);
        DongFormCon();

        _formConHienTai = formCon;
        formCon.TopLevel = false;
        formCon.FormBorderStyle = FormBorderStyle.None;
        formCon.Dock = DockStyle.Fill;

        _vungNoiDung.Controls.Clear();
        _vungNoiDung.Controls.Add(formCon);
        formCon.Show();
        Text = $"Quản lý sinh viên - {tenMuc}";
        _lblTrangThai.Text = $"Đang mở: {tenMuc}";
    }

    private void DongFormCon()
    {
        if (_formConHienTai == null)
            return;
        _vungNoiDung.Controls.Remove(_formConHienTai);
        _formConHienTai.Dispose();
        _formConHienTai = null;
    }

    /// <summary>Làm mới thống kê và tải lại tab đang mở.</summary>
    private void LamMoiDuLieu()
    {
        CapNhatThongKe();
        switch (_mucDangMo)
        {
            case "Sinh Viên": MoSinhVien(); break;
            case "Giáo Viên": MoGiaoVien(); break;
            case "Lớp": MoLop(); break;
            case "Khoa": MoKhoa(); break;
            case "Môn Học": MoMonHoc(); break;
            case "Điểm": MoDiem(); break;
            case "Báo Cáo": MoBaoCao(); break;
            default: HienThiTrangChu(); break;
        }
        _lblTrangThai.Text = "Đã làm mới dữ liệu";
    }

    /// <summary>Mở hộp tìm nhanh; chọn kết quả sẽ mở đúng tab với mã đã điền sẵn.</summary>
    private void MoTimKiemNhanh()
    {
        using var hopThoai = new FrmTimKiemNhanh(_taoContext);
        if (hopThoai.ShowDialog(this) != DialogResult.OK ||
            hopThoai.KetQuaDaChon is not { } ketQua)
            return;

        switch (ketQua.Loai)
        {
            case "Sinh Viên": MoSinhVien(ketQua.Ma); break;
            case "Giáo Viên": MoGiaoVien(ketQua.Ma); break;
            case "Lớp": MoLop(ketQua.Ma); break;
            case "Môn Học": MoMonHoc(ketQua.Ma); break;
            case "Khoa": MoKhoa(ketQua.Ma); break;
            case "Điểm": MoDiem(ketQua.Ma); break;
        }
    }

    // --------------------------------------------------------- Cập nhật

    private void CapNhatThongKe()
    {
        try
        {
            using var context = _taoContext();
            var thongKe = new SinhVienService(context).LayThongKe();
            _lblThongKe.Text =
                $"Sinh viên: {thongKe.TongSinhVien}    Lớp: {thongKe.TongLop}    " +
                $"Khoa: {thongKe.TongKhoa}    Giáo viên: {thongKe.TongGiaoVien}    " +
                $"Môn học: {thongKe.TongMonHoc}";
        }
        catch (Exception ex)
        {
            _lblTrangThai.Text = $"Không đọc được thống kê: {ex.Message}";
        }
    }

    private void CapNhatDongHo()
    {
        var vanHoa = CultureInfo.GetCultureInfo("vi-VN");
        _lblDongHo.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy HH:mm:ss", vanHoa);
    }
}
