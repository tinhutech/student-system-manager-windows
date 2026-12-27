using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace StudentSystemManager.BUS.Services;

/// <summary>
/// Xuất báo cáo PDF (QuestPDF) và Excel (ClosedXML):
/// danh sách sinh viên (toàn bộ hoặc theo một lớp) và danh sách lớp.
/// </summary>
public class ReportService
{
    private const string MauNavy = "#0A2969";
    private const string MauXenKe = "#EEF2F8";

    static ReportService()
    {
        // Giấy phép Community của QuestPDF cho đồ án học tập.
        QuestPDF.Settings.License = LicenseType.Community;
    }

    // ------------------------------------------------------------------ PDF

    public KetQuaBaoCao XuatDanhSachSinhVienPdf(
        string duongDan, IReadOnlyList<SinhVienDto> danhSach, string tieuDe)
    {
        var cot = new[] { "STT", "Mã SV", "Họ tên", "Lớp", "Hệ đào tạo", "Ngày sinh", "Địa chỉ", "Giới tính", "SĐT" };
        var doRong = new[] { 0.6f, 1.5f, 2.4f, 1.1f, 1.4f, 1.2f, 2.2f, 0.9f, 1.3f };

        var hang = danhSach.Select((s, i) => new[]
        {
            (i + 1).ToString(),
            s.MaSinhVien,
            s.HoTen,
            s.MaLop,
            s.HeDaoTao,
            s.NgaySinh.ToString("dd/MM/yyyy"),
            s.DiaChi,
            s.GioiTinh,
            s.SoDienThoai,
        }).ToList();

        TaoPdf(duongDan, tieuDe, cot, doRong, hang, ngang: true);
        return new KetQuaBaoCao(duongDan, danhSach.Count);
    }

    public KetQuaBaoCao XuatDanhSachLopPdf(
        string duongDan, IReadOnlyList<LopDto> danhSach, string tieuDe = "DANH SÁCH LỚP")
    {
        var cot = new[] { "STT", "Mã lớp", "Tên lớp", "Khoa", "Khóa học", "Số sinh viên" };
        var doRong = new[] { 0.6f, 1.4f, 3.0f, 2.6f, 1.4f, 1.4f };

        var hang = danhSach.Select((l, i) => new[]
        {
            (i + 1).ToString(),
            l.MaLop,
            l.TenLop,
            l.TenKhoa,
            l.KhoaHoc,
            l.SoSinhVien.ToString(),
        }).ToList();

        TaoPdf(duongDan, tieuDe, cot, doRong, hang, ngang: false);
        return new KetQuaBaoCao(duongDan, danhSach.Count);
    }

    public KetQuaBaoCao XuatDanhSachGiaoVienPdf(
        string duongDan, IReadOnlyList<GiaoVienDto> danhSach, string tieuDe)
    {
        var cot = new[] { "STT", "Mã GV", "Họ tên", "Khoa", "Ngày sinh", "Giới tính", "SĐT", "Email", "Học vị" };
        var doRong = new[] { 0.6f, 1.1f, 2.3f, 2.2f, 1.2f, 0.9f, 1.3f, 2.4f, 1.2f };

        var hang = danhSach.Select((g, i) => new[]
        {
            (i + 1).ToString(),
            g.MaGiaoVien,
            g.HoTen,
            g.TenKhoa,
            g.NgaySinh.ToString("dd/MM/yyyy"),
            g.GioiTinh,
            g.SoDienThoai,
            g.Email,
            g.HocVi,
        }).ToList();

        TaoPdf(duongDan, tieuDe, cot, doRong, hang, ngang: true);
        return new KetQuaBaoCao(duongDan, danhSach.Count);
    }

    public KetQuaBaoCao XuatBangDiemPdf(
        string duongDan, IReadOnlyList<DiemDto> danhSach, string tieuDe)
    {
        var cot = new[] { "STT", "Mã SV", "Họ tên", "Lớp", "Môn học", "Học kỳ", "Quá trình", "Cuối kỳ", "Tổng kết", "Xếp loại" };
        var doRong = new[] { 0.6f, 1.4f, 2.3f, 1.1f, 2.2f, 0.8f, 1.0f, 1.0f, 1.0f, 1.2f };

        var hang = danhSach.Select((d, i) => new[]
        {
            (i + 1).ToString(),
            d.MaSinhVien,
            d.HoTen,
            d.MaLop,
            d.TenMonHoc,
            d.HocKy.ToString(),
            d.DiemQuaTrinh.ToString("0.00"),
            d.DiemCuoiKy.ToString("0.00"),
            d.DiemTongKet.ToString("0.00"),
            d.XepLoai,
        }).ToList();

        TaoPdf(duongDan, tieuDe, cot, doRong, hang, ngang: true);
        return new KetQuaBaoCao(duongDan, danhSach.Count);
    }

    public KetQuaBaoCao XuatThongKeXepLoaiPdf(
        string duongDan, IReadOnlyList<ThongKeXepLoaiDto> danhSach,
        string tieuDe = "THỐNG KÊ XẾP LOẠI")
    {
        var cot = new[] { "STT", "Xếp loại", "Số lượng", "Tỉ lệ (%)" };
        var doRong = new[] { 0.7f, 2.5f, 1.8f, 1.8f };

        var hang = danhSach.Select((t, i) => new[]
        {
            (i + 1).ToString(),
            t.XepLoai,
            t.SoLuong.ToString(),
            t.TiLe.ToString("0.0"),
        }).ToList();

        TaoPdf(duongDan, tieuDe, cot, doRong, hang, ngang: false);
        return new KetQuaBaoCao(duongDan, danhSach.Sum(t => t.SoLuong));
    }

    private static void TaoPdf(string duongDan, string tieuDe, string[] cot,
        float[] doRong, List<string[]> hang, bool ngang)
    {
        TaoThuMucCha(duongDan);
        var ngayXuat = DateTime.Now;

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(ngang ? PageSizes.A4.Landscape() : PageSizes.A4);
                page.Margin(32);
                // Font mặc định của QuestPDF (Lato) hiển thị tốt tiếng Việt.
                page.DefaultTextStyle(x => x.FontSize(10).FontColor(Colors.Grey.Darken4));

                page.Header().Column(column =>
                {
                    column.Item().AlignCenter().Text(tieuDe)
                        .FontSize(17).Bold().FontColor(MauNavy);
                    column.Item().AlignCenter().PaddingTop(4)
                        .Text($"Ngày xuất báo cáo: {ngayXuat:dd/MM/yyyy HH:mm}")
                        .FontSize(10).Italic().FontColor(Colors.Grey.Darken1);
                    column.Item().PaddingTop(8).LineHorizontal(1.2f).LineColor(MauNavy);
                });

                page.Content().PaddingVertical(12).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        foreach (var rong in doRong)
                            columns.RelativeColumn(rong);
                    });

                    table.Header(header =>
                    {
                        foreach (var tenCot in cot)
                        {
                            header.Cell().Background(MauNavy).Padding(5)
                                .AlignCenter().Text(tenCot)
                                .FontColor(Colors.White).Bold().FontSize(10);
                        }
                    });

                    for (var i = 0; i < hang.Count; i++)
                    {
                        string nen = i % 2 == 0 ? "#FFFFFF" : MauXenKe;
                        foreach (var o in hang[i])
                        {
                            table.Cell().Background(nen)
                                .BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2)
                                .Padding(4).Text(o);
                        }
                    }
                });

                page.Footer().Row(row =>
                {
                    row.RelativeItem().Text($"Tổng số dòng: {hang.Count}")
                        .Bold().FontColor(MauNavy);
                    row.RelativeItem().AlignRight().Text(text =>
                    {
                        text.Span("Trang ");
                        text.CurrentPageNumber();
                        text.Span(" / ");
                        text.TotalPages();
                    });
                });
            });
        }).GeneratePdf(duongDan);
    }

    // ---------------------------------------------------------------- Excel

    public KetQuaBaoCao XuatDanhSachSinhVienExcel(
        string duongDan, IReadOnlyList<SinhVienDto> danhSach, string tieuDe)
    {
        var cot = new[] { "STT", "Mã SV", "Họ tên", "Mã lớp", "Tên lớp", "Hệ đào tạo", "Ngày sinh", "Địa chỉ", "Giới tính", "SĐT" };
        var doRong = new[] { 7d, 15d, 26d, 13d, 28d, 16d, 13d, 26d, 11d, 15d };

        TaoExcel(duongDan, "Danh sách sinh viên", tieuDe, cot, doRong, sheet =>
        {
            for (var i = 0; i < danhSach.Count; i++)
            {
                var s = danhSach[i];
                var dong = i + 4; // dòng 1 tiêu đề, 2 ngày xuất, 3 tiêu đề cột
                sheet.Cell(dong, 1).Value = i + 1;
                sheet.Cell(dong, 2).Value = s.MaSinhVien;
                sheet.Cell(dong, 3).Value = s.HoTen;
                sheet.Cell(dong, 4).Value = s.MaLop;
                sheet.Cell(dong, 5).Value = s.TenLop;
                sheet.Cell(dong, 6).Value = s.HeDaoTao;
                var oNgaySinh = sheet.Cell(dong, 7);
                oNgaySinh.Value = s.NgaySinh;
                oNgaySinh.Style.NumberFormat.Format = "dd/MM/yyyy";
                sheet.Cell(dong, 8).Value = s.DiaChi;
                sheet.Cell(dong, 9).Value = s.GioiTinh;
                sheet.Cell(dong, 10).Value = s.SoDienThoai;
            }
        }, danhSach.Count);

        return new KetQuaBaoCao(duongDan, danhSach.Count);
    }

    public KetQuaBaoCao XuatDanhSachLopExcel(
        string duongDan, IReadOnlyList<LopDto> danhSach, string tieuDe = "DANH SÁCH LỚP")
    {
        var cot = new[] { "STT", "Mã lớp", "Tên lớp", "Mã khoa", "Tên khoa", "Khóa học", "Số sinh viên" };
        var doRong = new[] { 7d, 15d, 32d, 13d, 30d, 14d, 15d };

        TaoExcel(duongDan, "Danh sách lớp", tieuDe, cot, doRong, sheet =>
        {
            for (var i = 0; i < danhSach.Count; i++)
            {
                var l = danhSach[i];
                var dong = i + 4;
                sheet.Cell(dong, 1).Value = i + 1;
                sheet.Cell(dong, 2).Value = l.MaLop;
                sheet.Cell(dong, 3).Value = l.TenLop;
                sheet.Cell(dong, 4).Value = l.MaKhoa;
                sheet.Cell(dong, 5).Value = l.TenKhoa;
                sheet.Cell(dong, 6).Value = l.KhoaHoc;
                sheet.Cell(dong, 7).Value = l.SoSinhVien;
            }
        }, danhSach.Count);

        return new KetQuaBaoCao(duongDan, danhSach.Count);
    }

    public KetQuaBaoCao XuatDanhSachGiaoVienExcel(
        string duongDan, IReadOnlyList<GiaoVienDto> danhSach, string tieuDe)
    {
        var cot = new[] { "STT", "Mã GV", "Họ tên", "Mã khoa", "Tên khoa", "Ngày sinh", "Giới tính", "Địa chỉ", "SĐT", "Email", "Học vị" };
        var doRong = new[] { 7d, 12d, 26d, 11d, 28d, 13d, 11d, 26d, 15d, 28d, 14d };

        TaoExcel(duongDan, "Danh sách giáo viên", tieuDe, cot, doRong, sheet =>
        {
            for (var i = 0; i < danhSach.Count; i++)
            {
                var g = danhSach[i];
                var dong = i + 4;
                sheet.Cell(dong, 1).Value = i + 1;
                sheet.Cell(dong, 2).Value = g.MaGiaoVien;
                sheet.Cell(dong, 3).Value = g.HoTen;
                sheet.Cell(dong, 4).Value = g.MaKhoa;
                sheet.Cell(dong, 5).Value = g.TenKhoa;
                var oNgaySinh = sheet.Cell(dong, 6);
                oNgaySinh.Value = g.NgaySinh;
                oNgaySinh.Style.NumberFormat.Format = "dd/MM/yyyy";
                sheet.Cell(dong, 7).Value = g.GioiTinh;
                sheet.Cell(dong, 8).Value = g.DiaChi;
                sheet.Cell(dong, 9).Value = g.SoDienThoai;
                sheet.Cell(dong, 10).Value = g.Email;
                sheet.Cell(dong, 11).Value = g.HocVi;
            }
        }, danhSach.Count);

        return new KetQuaBaoCao(duongDan, danhSach.Count);
    }

    public KetQuaBaoCao XuatBangDiemExcel(
        string duongDan, IReadOnlyList<DiemDto> danhSach, string tieuDe)
    {
        var cot = new[] { "STT", "Mã SV", "Họ tên", "Lớp", "Mã môn", "Môn học", "Học kỳ", "Quá trình", "Cuối kỳ", "Tổng kết", "Xếp loại", "Ghi chú" };
        var doRong = new[] { 7d, 15d, 26d, 13d, 11d, 26d, 10d, 12d, 12d, 12d, 14d, 22d };

        TaoExcel(duongDan, "Bảng điểm", tieuDe, cot, doRong, sheet =>
        {
            for (var i = 0; i < danhSach.Count; i++)
            {
                var d = danhSach[i];
                var dong = i + 4;
                sheet.Cell(dong, 1).Value = i + 1;
                sheet.Cell(dong, 2).Value = d.MaSinhVien;
                sheet.Cell(dong, 3).Value = d.HoTen;
                sheet.Cell(dong, 4).Value = d.MaLop;
                sheet.Cell(dong, 5).Value = d.MaMonHoc;
                sheet.Cell(dong, 6).Value = d.TenMonHoc;
                sheet.Cell(dong, 7).Value = d.HocKy;
                sheet.Cell(dong, 8).Value = d.DiemQuaTrinh;
                sheet.Cell(dong, 9).Value = d.DiemCuoiKy;
                sheet.Cell(dong, 10).Value = d.DiemTongKet;
                sheet.Cell(dong, 11).Value = d.XepLoai;
                sheet.Cell(dong, 12).Value = d.GhiChu ?? string.Empty;
                for (var c = 8; c <= 10; c++)
                    sheet.Cell(dong, c).Style.NumberFormat.Format = "0.00";
            }
        }, danhSach.Count);

        return new KetQuaBaoCao(duongDan, danhSach.Count);
    }

    public KetQuaBaoCao XuatThongKeXepLoaiExcel(
        string duongDan, IReadOnlyList<ThongKeXepLoaiDto> danhSach,
        string tieuDe = "THỐNG KÊ XẾP LOẠI")
    {
        var cot = new[] { "STT", "Xếp loại", "Số lượng", "Tỉ lệ (%)" };
        var doRong = new[] { 7d, 22d, 16d, 16d };

        TaoExcel(duongDan, "Thống kê xếp loại", tieuDe, cot, doRong, sheet =>
        {
            for (var i = 0; i < danhSach.Count; i++)
            {
                var dong = i + 4;
                sheet.Cell(dong, 1).Value = i + 1;
                sheet.Cell(dong, 2).Value = danhSach[i].XepLoai;
                sheet.Cell(dong, 3).Value = danhSach[i].SoLuong;
                sheet.Cell(dong, 4).Value = danhSach[i].TiLe;
            }
        }, danhSach.Count);

        return new KetQuaBaoCao(duongDan, danhSach.Sum(t => t.SoLuong));
    }

    private static void TaoExcel(string duongDan, string tenSheet, string tieuDe,
        string[] cot, double[] doRong, Action<IXLWorksheet> ghiDuLieu, int soDong)
    {
        TaoThuMucCha(duongDan);

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add(tenSheet);
        var soCot = cot.Length;

        // Dòng 1: tiêu đề gộp ô; dòng 2: ngày xuất.
        sheet.Range(1, 1, 1, soCot).Merge();
        var oTieuDe = sheet.Cell(1, 1);
        oTieuDe.Value = tieuDe;
        oTieuDe.Style.Font.Bold = true;
        oTieuDe.Style.Font.FontSize = 16;
        oTieuDe.Style.Font.FontColor = XLColor.FromHtml(MauNavy);
        oTieuDe.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        sheet.Row(1).Height = 26;

        sheet.Range(2, 1, 2, soCot).Merge();
        var oNgay = sheet.Cell(2, 1);
        oNgay.Value = $"Ngày xuất báo cáo: {DateTime.Now:dd/MM/yyyy HH:mm}   |   Tổng số dòng: {soDong}";
        oNgay.Style.Font.Italic = true;
        oNgay.Style.Font.FontSize = 10;
        oNgay.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Dòng 3: tiêu đề cột nền navy, chữ trắng, in đậm.
        for (var c = 0; c < soCot; c++)
        {
            var o = sheet.Cell(3, c + 1);
            o.Value = cot[c];
            o.Style.Font.Bold = true;
            o.Style.Font.FontColor = XLColor.White;
            o.Style.Fill.BackgroundColor = XLColor.FromHtml(MauNavy);
            o.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            o.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            sheet.Column(c + 1).Width = doRong[c];
        }
        sheet.Row(3).Height = 22;

        ghiDuLieu(sheet);

        // Viền, màu xen kẽ cho vùng dữ liệu.
        if (soDong > 0)
        {
            var vung = sheet.Range(3, 1, 3 + soDong, soCot);
            vung.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            vung.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            vung.Style.Border.OutsideBorderColor = XLColor.FromHtml("#B9C4D6");
            vung.Style.Border.InsideBorderColor = XLColor.FromHtml("#B9C4D6");

            for (var i = 0; i < soDong; i++)
            {
                if (i % 2 == 1)
                    sheet.Range(4 + i, 1, 4 + i, soCot).Style.Fill.BackgroundColor =
                        XLColor.FromHtml(MauXenKe);
            }

            sheet.Range(3, 1, 3 + soDong, soCot).SetAutoFilter();
        }

        sheet.SheetView.FreezeRows(3);
        sheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
        sheet.PageSetup.PaperSize = XLPaperSize.A4Paper;
        sheet.PageSetup.FitToPages(1, 0);
        sheet.PageSetup.CenterHorizontally = true;

        workbook.SaveAs(duongDan);
    }

    private static void TaoThuMucCha(string duongDan)
    {
        var thuMuc = Path.GetDirectoryName(Path.GetFullPath(duongDan));
        if (!string.IsNullOrEmpty(thuMuc))
            Directory.CreateDirectory(thuMuc);
    }
}
