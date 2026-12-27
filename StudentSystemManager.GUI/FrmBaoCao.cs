using StudentSystemManager.BUS;
using StudentSystemManager.BUS.Services;
using StudentSystemManager.DAL;

namespace StudentSystemManager.GUI;

/// <summary>
/// Báo cáo: xem trước trên lưới và xuất PDF/Excel thật cho danh sách sinh viên,
/// lớp, giáo viên, bảng điểm và thống kê xếp loại.
/// </summary>
public class FrmBaoCao : Form
{
    private readonly Func<QuanLySinhVienDbContext> _taoContext;

    private readonly ComboBox _cboLoaiBaoCao = GiaoDien.TaoHopChon();
    private readonly ComboBox _cboLop = GiaoDien.TaoHopChon();
    private readonly ComboBox _cboKhoa = GiaoDien.TaoHopChon();
    private readonly ComboBox _cboMonHoc = GiaoDien.TaoHopChon();
    private readonly ComboBox _cboHocKy = GiaoDien.TaoHopChon();
    private readonly DataGridView _luoi = new();
    private readonly Label _lblTong = new()
    {
        Font = GiaoDien.FontDam,
        ForeColor = GiaoDien.Navy,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
    };

    // Dữ liệu xem trước hiện tại, dùng khi xuất file.
    private List<SinhVienDto> _duLieuSinhVien = new();
    private List<LopDto> _duLieuLop = new();
    private List<GiaoVienDto> _duLieuGiaoVien = new();
    private List<DiemDto> _duLieuDiem = new();
    private List<ThongKeXepLoaiDto> _duLieuXepLoai = new();
    private string _tieuDeHienTai = string.Empty;
    private bool _daXemTruoc;

    private static readonly string[] LoaiBaoCao =
    {
        "Danh sách sinh viên (toàn bộ)",
        "Danh sách sinh viên theo lớp",
        "Danh sách lớp",
        "Danh sách giáo viên (toàn bộ)",
        "Danh sách giáo viên theo khoa",
        "Bảng điểm theo lớp",
        "Bảng điểm theo môn học",
        "Bảng điểm theo học kỳ",
        "Thống kê xếp loại",
    };

    public FrmBaoCao(Func<QuanLySinhVienDbContext> taoContext)
    {
        _taoContext = taoContext;

        Text = "Báo cáo";
        BackColor = GiaoDien.Nen;
        Font = GiaoDien.FontThuong;

        _cboLoaiBaoCao.Items.AddRange(LoaiBaoCao);
        _cboLoaiBaoCao.SelectedIndex = 0;
        _cboLoaiBaoCao.SelectedIndexChanged += (_, _) => CapNhatBoLoc();
        foreach (var hopLoc in new[] { _cboLop, _cboKhoa, _cboMonHoc, _cboHocKy })
            hopLoc.SelectedIndexChanged += (_, _) => _daXemTruoc = false;

        for (var hk = 1; hk <= 12; hk++)
            _cboHocKy.Items.Add(new MucChon(hk.ToString(), $"Học kỳ {hk}"));
        _cboHocKy.SelectedIndex = 0;

        GiaoDien.DinhDangLuoi(_luoi);

        Controls.Add(TaoBoCuc());

        Load += (_, _) =>
        {
            NapDuLieuChon();
            CapNhatBoLoc();
            XemTruoc();
        };
    }

    private TableLayoutPanel TaoBoCuc()
    {
        var boCuc = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24, 4, 24, 20),
            ColumnCount = 1,
            RowCount = 4,
            BackColor = GiaoDien.Nen,
        };
        boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));
        boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

        boCuc.Controls.Add(GiaoDien.TaoTieuDeForm("Báo cáo"), 0, 0);
        boCuc.Controls.Add(TaoVungChon(), 0, 1);

        var theLuoi = GiaoDien.TaoThe(6);
        theLuoi.Dock = DockStyle.Fill;
        theLuoi.Controls.Add(_luoi);
        boCuc.Controls.Add(theLuoi, 0, 2);

        var hangDuoi = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
        };
        hangDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        hangDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var hangNut = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 6, 0, 0),
        };
        var btnExcel = GiaoDien.TaoNutChinh("Xuất Excel", 130);
        var btnPdf = GiaoDien.TaoNutChinh("Xuất PDF", 130);
        btnPdf.Click += (_, _) => XuatFile(pdf: true);
        btnExcel.Click += (_, _) => XuatFile(pdf: false);
        hangNut.Controls.Add(btnExcel);
        hangNut.Controls.Add(btnPdf);

        hangDuoi.Controls.Add(_lblTong, 0, 0);
        hangDuoi.Controls.Add(hangNut, 1, 0);
        boCuc.Controls.Add(hangDuoi, 0, 3);

        return boCuc;
    }

    private Panel TaoVungChon()
    {
        var the = GiaoDien.TaoThe(14);
        the.Dock = DockStyle.Fill;
        the.Margin = new Padding(0, 0, 0, 12);

        var luoiTruong = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
        };
        for (var i = 0; i < 4; i++)
            luoiTruong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

        var btnXemTruoc = GiaoDien.TaoNutPhu("Xem trước", 130);
        btnXemTruoc.Dock = DockStyle.Bottom;
        btnXemTruoc.Click += (_, _) => XemTruoc();

        luoiTruong.Controls.Add(GiaoDien.TaoTruong("Loại báo cáo", _cboLoaiBaoCao), 0, 0);
        // Cột thứ hai chứa bộ lọc thay đổi theo loại báo cáo (xếp chồng 4 hộp chọn).
        var panelLoc = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 6) };
        foreach (var hop in new[] { _cboLop, _cboKhoa, _cboMonHoc, _cboHocKy })
        {
            hop.Dock = DockStyle.Fill;
            panelLoc.Controls.Add(hop);
        }
        var lblLoc = GiaoDien.TaoNhan("Điều kiện lọc");
        lblLoc.Dock = DockStyle.Top;
        lblLoc.Height = 24;
        lblLoc.Margin = new Padding(0);
        var panelLocCoNhan = new Panel { Dock = DockStyle.Fill };
        panelLocCoNhan.Controls.Add(panelLoc);
        panelLocCoNhan.Controls.Add(lblLoc);
        luoiTruong.Controls.Add(panelLocCoNhan, 1, 0);
        luoiTruong.Controls.Add(btnXemTruoc, 2, 0);

        the.Controls.Add(luoiTruong);
        return the;
    }

    private void NapDuLieuChon()
    {
        try
        {
            using var context = _taoContext();
            GiaoDien.NapMucChon(_cboLop,
                new LopService(context).LayTatCa()
                    .Select(l => new MucChon(l.MaLop, l.HienThi)));
            GiaoDien.NapMucChon(_cboKhoa,
                new KhoaService(context).LayTatCa()
                    .Select(k => new MucChon(k.MaKhoa, k.HienThi)));
            GiaoDien.NapMucChon(_cboMonHoc,
                new MonHocService(context).LayTatCa()
                    .Select(m => new MucChon(m.MaMonHoc, m.HienThi)));
        }
        catch (Exception ex)
        {
            GiaoDien.BaoLoi($"Không tải được dữ liệu chọn: {ex.Message}");
        }
    }

    /// <summary>Chỉ hiện hộp lọc phù hợp với loại báo cáo đang chọn.</summary>
    private void CapNhatBoLoc()
    {
        var loai = _cboLoaiBaoCao.SelectedIndex;
        _cboLop.Visible = loai is 1 or 5;
        _cboKhoa.Visible = loai == 4;
        _cboMonHoc.Visible = loai == 6;
        _cboHocKy.Visible = loai == 7;
        _daXemTruoc = false;
    }

    private bool XemTruoc()
    {
        try
        {
            var loai = _cboLoaiBaoCao.SelectedIndex;
            var thieuDieuKien =
                (loai is 1 or 5 && string.IsNullOrEmpty(GiaoDien.LayMaChon(_cboLop))) ||
                (loai == 4 && string.IsNullOrEmpty(GiaoDien.LayMaChon(_cboKhoa))) ||
                (loai == 6 && string.IsNullOrEmpty(GiaoDien.LayMaChon(_cboMonHoc)));
            if (thieuDieuKien)
            {
                GiaoDien.BaoLoi("Chưa có dữ liệu để chọn điều kiện lọc cho báo cáo này.");
                return false;
            }
            using var context = _taoContext();
            _luoi.Columns.Clear();
            _luoi.DataSource = null;

            switch (loai)
            {
                case 0:
                    _tieuDeHienTai = "DANH SÁCH SINH VIÊN";
                    _duLieuSinhVien = new SinhVienService(context).LayTatCa();
                    HienThiSinhVien();
                    break;
                case 1:
                {
                    var maLop = GiaoDien.LayMaChon(_cboLop);
                    _tieuDeHienTai = $"DANH SÁCH SINH VIÊN LỚP {maLop}";
                    _duLieuSinhVien = new SinhVienService(context).LocTheoLop(maLop);
                    HienThiSinhVien();
                    break;
                }
                case 2:
                    _tieuDeHienTai = "DANH SÁCH LỚP";
                    _duLieuLop = new LopService(context).LayTatCa();
                    GiaoDien.ThemCot(_luoi, nameof(LopDto.MaLop), "Mã lớp", 120);
                    GiaoDien.ThemCot(_luoi, nameof(LopDto.TenLop), "Tên lớp", 280);
                    GiaoDien.ThemCot(_luoi, nameof(LopDto.TenKhoa), "Khoa", 260);
                    GiaoDien.ThemCot(_luoi, nameof(LopDto.KhoaHoc), "Khóa học", 120,
                        DataGridViewContentAlignment.MiddleCenter);
                    GiaoDien.ThemCot(_luoi, nameof(LopDto.SoSinhVien), "Số SV", 90,
                        DataGridViewContentAlignment.MiddleCenter);
                    _luoi.DataSource = _duLieuLop;
                    _lblTong.Text = $"Tổng số: {_duLieuLop.Count} lớp";
                    break;
                case 3:
                    _tieuDeHienTai = "DANH SÁCH GIÁO VIÊN";
                    _duLieuGiaoVien = new GiaoVienService(context).LayTatCa();
                    HienThiGiaoVien();
                    break;
                case 4:
                {
                    var maKhoa = GiaoDien.LayMaChon(_cboKhoa);
                    var tenKhoa = new KhoaService(context).LayTheoMa(maKhoa)?.TenKhoa ?? maKhoa;
                    _tieuDeHienTai = $"DANH SÁCH GIÁO VIÊN KHOA {tenKhoa.ToUpperInvariant()}";
                    _duLieuGiaoVien = new GiaoVienService(context).LocTheoKhoa(maKhoa);
                    HienThiGiaoVien();
                    break;
                }
                case 5:
                {
                    var maLop = GiaoDien.LayMaChon(_cboLop);
                    _tieuDeHienTai = $"BẢNG ĐIỂM LỚP {maLop}";
                    _duLieuDiem = new DiemService(context).Loc(maLop: maLop);
                    HienThiDiem();
                    break;
                }
                case 6:
                {
                    var maMon = GiaoDien.LayMaChon(_cboMonHoc);
                    var tenMon = new MonHocService(context).LayTheoMa(maMon)?.TenMonHoc ?? maMon;
                    _tieuDeHienTai = $"BẢNG ĐIỂM MÔN {tenMon.ToUpperInvariant()}";
                    _duLieuDiem = new DiemService(context).Loc(maMonHoc: maMon);
                    HienThiDiem();
                    break;
                }
                case 7:
                {
                    var hocKy = int.Parse(GiaoDien.LayMaChon(_cboHocKy));
                    _tieuDeHienTai = $"BẢNG ĐIỂM HỌC KỲ {hocKy}";
                    _duLieuDiem = new DiemService(context).Loc(hocKy: hocKy);
                    HienThiDiem();
                    break;
                }
                default:
                    _tieuDeHienTai = "THỐNG KÊ XẾP LOẠI";
                    _duLieuXepLoai = new DiemService(context).ThongKeXepLoai();
                    GiaoDien.ThemCot(_luoi, nameof(ThongKeXepLoaiDto.XepLoai), "Xếp loại", 200);
                    GiaoDien.ThemCot(_luoi, nameof(ThongKeXepLoaiDto.SoLuong), "Số lượng", 140,
                        DataGridViewContentAlignment.MiddleCenter);
                    GiaoDien.ThemCot(_luoi, nameof(ThongKeXepLoaiDto.TiLe), "Tỉ lệ (%)", 140,
                        DataGridViewContentAlignment.MiddleCenter, "0.0");
                    _luoi.DataSource = _duLieuXepLoai;
                    _lblTong.Text =
                        $"Tổng số dòng điểm: {_duLieuXepLoai.Sum(t => t.SoLuong)}";
                    break;
            }

            _daXemTruoc = true;
            return true;
        }
        catch (Exception ex)
        {
            _daXemTruoc = false;
            GiaoDien.BaoLoi($"Không xem trước được báo cáo: {ex.Message}");
            return false;
        }
    }

    private void HienThiSinhVien()
    {
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.MaSinhVien), "Mã SV", 115);
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.HoTen), "Họ tên", 200);
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.MaLop), "Lớp", 110,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.HeDaoTao), "Hệ đào tạo", 140);
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.NgaySinh), "Ngày sinh", 110,
            DataGridViewContentAlignment.MiddleCenter, "dd/MM/yyyy");
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.DiaChi), "Địa chỉ", 200);
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.GioiTinh), "Giới tính", 90,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(SinhVienDto.SoDienThoai), "SĐT", 120,
            DataGridViewContentAlignment.MiddleCenter);
        _luoi.DataSource = _duLieuSinhVien;
        _lblTong.Text = $"Tổng số: {_duLieuSinhVien.Count} sinh viên";
    }

    private void HienThiGiaoVien()
    {
        GiaoDien.ThemCot(_luoi, nameof(GiaoVienDto.MaGiaoVien), "Mã GV", 90);
        GiaoDien.ThemCot(_luoi, nameof(GiaoVienDto.HoTen), "Họ tên", 190);
        GiaoDien.ThemCot(_luoi, nameof(GiaoVienDto.TenKhoa), "Khoa", 210);
        GiaoDien.ThemCot(_luoi, nameof(GiaoVienDto.NgaySinh), "Ngày sinh", 110,
            DataGridViewContentAlignment.MiddleCenter, "dd/MM/yyyy");
        GiaoDien.ThemCot(_luoi, nameof(GiaoVienDto.SoDienThoai), "SĐT", 120,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(GiaoVienDto.Email), "Email", 220);
        GiaoDien.ThemCot(_luoi, nameof(GiaoVienDto.HocVi), "Học vị", 110);
        _luoi.DataSource = _duLieuGiaoVien;
        _lblTong.Text = $"Tổng số: {_duLieuGiaoVien.Count} giáo viên";
    }

    private void HienThiDiem()
    {
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.MaSinhVien), "Mã SV", 115);
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.HoTen), "Họ tên", 200);
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.MaLop), "Lớp", 110,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.TenMonHoc), "Môn học", 200);
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.HocKy), "Học kỳ", 85,
            DataGridViewContentAlignment.MiddleCenter);
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.DiemQuaTrinh), "Quá trình", 100,
            DataGridViewContentAlignment.MiddleCenter, "0.00");
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.DiemCuoiKy), "Cuối kỳ", 95,
            DataGridViewContentAlignment.MiddleCenter, "0.00");
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.DiemTongKet), "Tổng kết", 100,
            DataGridViewContentAlignment.MiddleCenter, "0.00");
        GiaoDien.ThemCot(_luoi, nameof(DiemDto.XepLoai), "Xếp loại", 115,
            DataGridViewContentAlignment.MiddleCenter);
        _luoi.DataSource = _duLieuDiem;
        _lblTong.Text = $"Tổng số: {_duLieuDiem.Count} dòng điểm";
    }

    private void XuatFile(bool pdf)
    {
        if (!_daXemTruoc && !XemTruoc())
            return;

        var duoiFile = pdf ? "pdf" : "xlsx";
        var tenGoiY = _cboLoaiBaoCao.SelectedIndex switch
        {
            0 => "DanhSachSinhVien",
            1 => $"DanhSachSinhVien_{GiaoDien.LayMaChon(_cboLop)}",
            2 => "DanhSachLop",
            3 => "DanhSachGiaoVien",
            4 => $"DanhSachGiaoVien_{GiaoDien.LayMaChon(_cboKhoa)}",
            5 => $"BangDiem_{GiaoDien.LayMaChon(_cboLop)}",
            6 => $"BangDiem_{GiaoDien.LayMaChon(_cboMonHoc)}",
            7 => $"BangDiem_HocKy{GiaoDien.LayMaChon(_cboHocKy)}",
            _ => "ThongKeXepLoai",
        };

        using var hopThoai = new SaveFileDialog
        {
            Title = pdf ? "Xuất báo cáo PDF" : "Xuất báo cáo Excel",
            Filter = pdf ? "File PDF (*.pdf)|*.pdf" : "File Excel (*.xlsx)|*.xlsx",
            FileName = $"{tenGoiY}_{DateTime.Now:yyyyMMdd_HHmm}.{duoiFile}",
        };
        if (hopThoai.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var report = new ReportService();
            var loai = _cboLoaiBaoCao.SelectedIndex;
            var ketQua = (loai, pdf) switch
            {
                (0 or 1, true) => report.XuatDanhSachSinhVienPdf(
                    hopThoai.FileName, _duLieuSinhVien, _tieuDeHienTai),
                (0 or 1, false) => report.XuatDanhSachSinhVienExcel(
                    hopThoai.FileName, _duLieuSinhVien, _tieuDeHienTai),
                (2, true) => report.XuatDanhSachLopPdf(
                    hopThoai.FileName, _duLieuLop, _tieuDeHienTai),
                (2, false) => report.XuatDanhSachLopExcel(
                    hopThoai.FileName, _duLieuLop, _tieuDeHienTai),
                (3 or 4, true) => report.XuatDanhSachGiaoVienPdf(
                    hopThoai.FileName, _duLieuGiaoVien, _tieuDeHienTai),
                (3 or 4, false) => report.XuatDanhSachGiaoVienExcel(
                    hopThoai.FileName, _duLieuGiaoVien, _tieuDeHienTai),
                (5 or 6 or 7, true) => report.XuatBangDiemPdf(
                    hopThoai.FileName, _duLieuDiem, _tieuDeHienTai),
                (5 or 6 or 7, false) => report.XuatBangDiemExcel(
                    hopThoai.FileName, _duLieuDiem, _tieuDeHienTai),
                (_, true) => report.XuatThongKeXepLoaiPdf(
                    hopThoai.FileName, _duLieuXepLoai, _tieuDeHienTai),
                _ => report.XuatThongKeXepLoaiExcel(
                    hopThoai.FileName, _duLieuXepLoai, _tieuDeHienTai),
            };

            GiaoDien.BaoThanhCong(
                $"Đã xuất báo cáo ({ketQua.SoDong} dòng) tại:\n{ketQua.DuongDan}");
        }
        catch (Exception ex)
        {
            GiaoDien.BaoLoi($"Không xuất được báo cáo: {ex.Message}");
        }
    }
}
