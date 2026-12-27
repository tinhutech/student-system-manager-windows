using System.Globalization;
using StudentSystemManager.BUS.Services;
using StudentSystemManager.DAL;

namespace StudentSystemManager.GUI;

/// <summary>
/// Form chính: menu, thanh điều hướng bên trái (6 chức năng + Báo Cáo),
/// banner, thẻ thống kê, vùng nội dung nhúng các form con và thanh trạng thái.
/// </summary>
public class FrmChinh : Form
{
    private readonly Func<QuanLySinhVienDbContext> _taoContext;

    private readonly Panel _vungNoiDung = new() { Dock = DockStyle.Fill, BackColor = GiaoDien.Nen };
    private readonly Label _lblTongSinhVien = TaoSoLieu();
    private readonly Label _lblTongLop = TaoSoLieu();
    private readonly Label _lblTongKhoa = TaoSoLieu();
    private readonly Label _lblTongGiaoVien = TaoSoLieu();
    private readonly Label _lblTongMonHoc = TaoSoLieu();
    private readonly Label _lblDongHo = new();
    private readonly ToolStripStatusLabel _lblTrangThai = new("Sẵn sàng");
    private readonly List<Button> _nutDieuHuong = new();
    private Form? _formConHienTai;
    private string _mucDangMo = string.Empty;

    public FrmChinh(Func<QuanLySinhVienDbContext> taoContext)
    {
        _taoContext = taoContext;

        Text = "Student System Manager - Quản lý sinh viên";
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
            BackColor = Color.White,
            Font = GiaoDien.FontThuong,
            Padding = new Padding(8, 2, 0, 2),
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
        timKiem.DropDownItems.Add(new ToolStripMenuItem("Tìm nhanh toàn cục...", null,
            (_, _) => MoTimKiemNhanh()) { ShortcutKeys = Keys.Control | Keys.F });
        timKiem.DropDownItems.Add(new ToolStripSeparator());
        timKiem.DropDownItems.Add("Tìm sinh viên", null, (_, _) => MoSinhVien());
        timKiem.DropDownItems.Add("Tìm giáo viên", null, (_, _) => MoGiaoVien());
        timKiem.DropDownItems.Add("Tìm lớp", null, (_, _) => MoLop());
        timKiem.DropDownItems.Add("Tìm môn học", null, (_, _) => MoMonHoc());
        timKiem.DropDownItems.Add("Tìm khoa", null, (_, _) => MoKhoa());
        timKiem.DropDownItems.Add("Tìm điểm", null, (_, _) => MoDiem());

        var thongTin = new ToolStripMenuItem("Thông tin phần mềm");
        thongTin.DropDownItems.Add("Giới thiệu", null, (_, _) => MessageBox.Show(
            "STUDENT SYSTEM MANAGER\n\n" +
            "Phần mềm quản lý sinh viên, giáo viên, lớp, khoa, môn học và điểm.\n" +
            "Chức năng: xem, thêm, sửa, xóa, tìm kiếm, lọc, thống kê " +
            "và xuất báo cáo PDF/Excel.\n" +
            "Cơ sở dữ liệu: SQL Server (QuanLySinhVien).\n" +
            "Người dùng: Quản trị viên.",
            "Thông tin phần mềm", MessageBoxButtons.OK, MessageBoxIcon.Information));
        thongTin.DropDownItems.Add("Hướng dẫn sử dụng", null, (_, _) => MessageBox.Show(
            "• Sinh Viên (F1), Giáo Viên (F2), Lớp (F3), Khoa (F4), Môn Học (F5), Điểm (F6).\n" +
            "• Báo Cáo: Ctrl+P. Tìm nhanh toàn cục: Ctrl+F. Làm mới dữ liệu: Ctrl+R.\n" +
            "• Bấm vào một dòng trên lưới để thông tin hiện lên ô nhập, sửa rồi bấm \"Sửa\".\n" +
            "• Dữ liệu đang được dùng (lớp còn sinh viên, khoa còn lớp...) sẽ không xóa được.",
            "Hướng dẫn sử dụng", MessageBoxButtons.OK, MessageBoxIcon.Information));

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
            Width = 196,
            BackColor = GiaoDien.Navy,
            Padding = new Padding(12, 14, 12, 12),
        };

        var lblTen = new Label
        {
            Text = "CHỨC NĂNG CHÍNH",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Top,
            Height = 30,
        };

        var gachDo = new Panel
        {
            Dock = DockStyle.Top,
            Height = 4,
            BackColor = GiaoDien.Do,
        };

        var lblNguoiDung = new Label
        {
            Text = "Người dùng: Quản trị viên",
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = ColorTranslator.FromHtml("#C9D6EE"),
            Dock = DockStyle.Bottom,
            Height = 24,
        };

        // Thêm theo thứ tự ngược vì Dock Top xếp chồng từ trên xuống.
        thanhBen.Controls.Add(TaoNutDieuHuong("Báo Cáo", () => MoBaoCao()));
        thanhBen.Controls.Add(TaoNutDieuHuong("Điểm", () => MoDiem()));
        thanhBen.Controls.Add(TaoNutDieuHuong("Môn Học", () => MoMonHoc()));
        thanhBen.Controls.Add(TaoNutDieuHuong("Khoa", () => MoKhoa()));
        thanhBen.Controls.Add(TaoNutDieuHuong("Lớp", () => MoLop()));
        thanhBen.Controls.Add(TaoNutDieuHuong("Giáo Viên", () => MoGiaoVien()));
        thanhBen.Controls.Add(TaoNutDieuHuong("Sinh Viên", () => MoSinhVien()));
        thanhBen.Controls.Add(gachDo);
        thanhBen.Controls.Add(lblTen);
        thanhBen.Controls.Add(lblNguoiDung);
        return thanhBen;
    }

    private Button TaoNutDieuHuong(string text, Action khiBam)
    {
        var nut = new Button
        {
            Text = "   " + text,
            Dock = DockStyle.Top,
            Height = 42,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor = Cursors.Hand,
            BackColor = GiaoDien.Navy,
            ForeColor = Color.White,
        };
        nut.FlatAppearance.BorderSize = 0;
        nut.FlatAppearance.MouseOverBackColor = GiaoDien.NavyNhat;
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
            nut.BackColor = dangMo ? Color.White : GiaoDien.Navy;
            nut.ForeColor = dangMo ? GiaoDien.Navy : Color.White;
        }
    }

    // ---------------------------------------------------- Vùng chính

    private Panel TaoVungChinh()
    {
        var vung = new Panel { Dock = DockStyle.Fill, BackColor = GiaoDien.Nen };
        vung.Controls.Add(_vungNoiDung);
        vung.Controls.Add(TaoHangThongKe());
        vung.Controls.Add(TaoBanner());
        return vung;
    }

    private Panel TaoBanner()
    {
        var banner = new Panel
        {
            Dock = DockStyle.Top,
            Height = 64,
            BackColor = GiaoDien.Navy,
            Padding = new Padding(18, 8, 18, 6),
        };

        var lblTieuDe = new Label
        {
            Text = "STUDENT SYSTEM MANAGER",
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Top,
            Height = 30,
        };

        var lblPhu = new Label
        {
            Text = "Phần mềm quản lý sinh viên — Windows Forms · SQL Server LocalDB",
            Font = new Font("Segoe UI", 10.5F),
            ForeColor = ColorTranslator.FromHtml("#C9D6EE"),
            Dock = DockStyle.Top,
            Height = 20,
        };

        _lblDongHo.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        _lblDongHo.ForeColor = Color.White;
        _lblDongHo.Dock = DockStyle.Right;
        _lblDongHo.Width = 300;
        _lblDongHo.TextAlign = ContentAlignment.MiddleRight;

        var gachDo = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 3,
            BackColor = GiaoDien.Do,
        };

        banner.Controls.Add(_lblDongHo);
        banner.Controls.Add(lblPhu);
        banner.Controls.Add(lblTieuDe);
        banner.Controls.Add(gachDo);
        return banner;
    }

    private Panel TaoHangThongKe()
    {
        var hang = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 84,
            ColumnCount = 5,
            RowCount = 1,
            Padding = new Padding(18, 10, 6, 2),
            BackColor = GiaoDien.Nen,
        };
        for (var i = 0; i < 5; i++)
            hang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));

        hang.Controls.Add(TaoTheThongKe("Sinh viên", _lblTongSinhVien), 0, 0);
        hang.Controls.Add(TaoTheThongKe("Lớp", _lblTongLop), 1, 0);
        hang.Controls.Add(TaoTheThongKe("Khoa", _lblTongKhoa), 2, 0);
        hang.Controls.Add(TaoTheThongKe("Giáo viên", _lblTongGiaoVien), 3, 0);
        hang.Controls.Add(TaoTheThongKe("Môn học", _lblTongMonHoc), 4, 0);
        return hang;
    }

    private static Panel TaoTheThongKe(string nhan, Label lblSoLieu)
    {
        var the = GiaoDien.TaoThe(10);
        the.Dock = DockStyle.Fill;

        var lblNhan = new Label
        {
            Text = nhan.ToUpperInvariant(),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = GiaoDien.XamChu,
            Dock = DockStyle.Top,
            Height = 20,
        };

        lblSoLieu.Dock = DockStyle.Fill;
        lblSoLieu.TextAlign = ContentAlignment.MiddleLeft;

        var gach = new Panel
        {
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = GiaoDien.Do,
        };

        the.Controls.Add(lblSoLieu);
        the.Controls.Add(lblNhan);
        the.Controls.Add(gach);
        return the;
    }

    private static Label TaoSoLieu() => new()
    {
        Text = "0",
        Font = new Font("Segoe UI", 22F, FontStyle.Bold),
        ForeColor = GiaoDien.Navy,
    };

    private StatusStrip TaoThanhTrangThai()
    {
        var thanh = new StatusStrip
        {
            BackColor = Color.White,
            Font = GiaoDien.FontThuong,
        };
        _lblTrangThai.Spring = true;
        _lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
        thanh.Items.Add(_lblTrangThai);
        thanh.Items.Add(new ToolStripStatusLabel("Cơ sở dữ liệu: QuanLySinhVien"));
        thanh.Items.Add(new ToolStripStatusLabel("Người dùng: Quản trị viên"));
        return thanh;
    }

    // ------------------------------------------------------- Điều hướng

    private void HienThiTrangChu()
    {
        DanhDauMucDangMo(string.Empty);
        DongFormCon();

        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 8, 24, 24) };
        var the = GiaoDien.TaoThe(28);
        the.Dock = DockStyle.Fill;

        var lblChao = new Label
        {
            Text = "Xin chào, Quản trị viên",
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            ForeColor = GiaoDien.Navy,
            Dock = DockStyle.Top,
            Height = 40,
        };
        var lblMoTa = new Label
        {
            Text =
                "Chọn một chức năng ở thanh bên trái hoặc trên menu để bắt đầu:\n\n" +
                "•  Sinh Viên (F1): xem, thêm, sửa, xóa, tìm kiếm và lọc sinh viên theo lớp.\n" +
                "•  Giáo Viên (F2): quản lý giáo viên theo khoa, học vị.\n" +
                "•  Lớp (F3) và Khoa (F4): quản lý lớp học, khoa đào tạo.\n" +
                "•  Môn Học (F5): quản lý môn học, tín chỉ, số tiết, học kỳ.\n" +
                "•  Điểm (F6): nhập điểm quá trình, cuối kỳ; tổng kết và xếp loại tự tính.\n" +
                "•  Báo Cáo (Ctrl+P): xem trước và xuất danh sách, bảng điểm ra PDF, Excel.\n" +
                "•  Tìm nhanh toàn cục (Ctrl+F): tìm sinh viên, giáo viên, lớp, môn học.\n\n" +
                "Số liệu thống kê ở trên được cập nhật ngay sau mỗi thao tác.",
            Font = new Font("Segoe UI", 11.5F),
            ForeColor = ColorTranslator.FromHtml("#33455F"),
            Dock = DockStyle.Fill,
        };

        the.Controls.Add(lblMoTa);
        the.Controls.Add(lblChao);
        panel.Controls.Add(the);

        _vungNoiDung.Controls.Clear();
        _vungNoiDung.Controls.Add(panel);
        Text = "Student System Manager - Trang chủ";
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
        Text = $"Student System Manager - {tenMuc}";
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
            _lblTongSinhVien.Text = thongKe.TongSinhVien.ToString();
            _lblTongLop.Text = thongKe.TongLop.ToString();
            _lblTongKhoa.Text = thongKe.TongKhoa.ToString();
            _lblTongGiaoVien.Text = thongKe.TongGiaoVien.ToString();
            _lblTongMonHoc.Text = thongKe.TongMonHoc.ToString();
        }
        catch (Exception ex)
        {
            _lblTrangThai.Text = $"Không đọc được thống kê: {ex.Message}";
        }
    }

    private void CapNhatDongHo()
    {
        var vanHoa = CultureInfo.GetCultureInfo("vi-VN");
        _lblDongHo.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy\nHH:mm:ss", vanHoa);
    }
}
