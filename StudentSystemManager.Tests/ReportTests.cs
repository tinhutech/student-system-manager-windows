using ClosedXML.Excel;
using StudentSystemManager.BUS.Services;
using Xunit;

namespace StudentSystemManager.Tests;

/// <summary>Kiểm tra xuất báo cáo PDF/Excel thật ra thư mục tạm.</summary>
public class ReportTests : IDisposable
{
    private readonly string _thuMucTam =
        Path.Combine(Path.GetTempPath(), "StudentSystemManagerTests", Guid.NewGuid().ToString());

    public ReportTests() => Directory.CreateDirectory(_thuMucTam);

    public void Dispose()
    {
        if (Directory.Exists(_thuMucTam))
            Directory.Delete(_thuMucTam, recursive: true);
    }

    private string DuongDan(string tenFile) => Path.Combine(_thuMucTam, tenFile);

    private static void KiemTraPdf(string duongDan)
    {
        Assert.True(File.Exists(duongDan), $"Không tìm thấy file {duongDan}");
        var thongTin = new FileInfo(duongDan);
        Assert.True(thongTin.Length > 1024,
            $"File PDF quá nhỏ: {thongTin.Length} byte");

        using var luong = File.OpenRead(duongDan);
        var dauFile = new byte[4];
        Assert.Equal(4, luong.Read(dauFile, 0, 4));
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(dauFile));
    }

    [Fact]
    public void XuatPdf_DanhSachSinhVien()
    {
        using var context = TestDb.TaoContext();
        var danhSach = new SinhVienService(context).LayTatCa();
        var duongDan = DuongDan("DanhSachSinhVien.pdf");

        var ketQua = new ReportService().XuatDanhSachSinhVienPdf(
            duongDan, danhSach, "DANH SÁCH SINH VIÊN");

        KiemTraPdf(duongDan);
        Assert.Equal(25, ketQua.SoDong);
        Assert.Equal(duongDan, ketQua.DuongDan);
    }

    [Fact]
    public void XuatExcel_DanhSachSinhVien_DocLaiDuoc()
    {
        using var context = TestDb.TaoContext();
        var danhSach = new SinhVienService(context).LocTheoLop("24CNTT01");
        var duongDan = DuongDan("DanhSachSinhVien.xlsx");

        var ketQua = new ReportService().XuatDanhSachSinhVienExcel(
            duongDan, danhSach, "DANH SÁCH SINH VIÊN LỚP 24CNTT01");

        Assert.True(File.Exists(duongDan));
        Assert.Equal(8, ketQua.SoDong);

        using var workbook = new XLWorkbook(duongDan);
        var sheet = workbook.Worksheet(1);
        Assert.Equal("DANH SÁCH SINH VIÊN LỚP 24CNTT01", sheet.Cell(1, 1).GetString());
        Assert.Equal("Mã SV", sheet.Cell(3, 2).GetString());
        Assert.Equal("2410100001", sheet.Cell(4, 2).GetString());
        // 8 dòng dữ liệu: dòng 4 đến dòng 11.
        Assert.Equal("2410100008", sheet.Cell(11, 2).GetString());
        Assert.Equal("dd/MM/yyyy", sheet.Cell(4, 7).Style.NumberFormat.Format);
    }

    [Fact]
    public void XuatPdfVaExcel_DanhSachLop()
    {
        using var context = TestDb.TaoContext();
        var danhSach = new LopService(context).LayTatCa();
        var report = new ReportService();

        var duongDanPdf = DuongDan("DanhSachLop.pdf");
        var ketQuaPdf = report.XuatDanhSachLopPdf(duongDanPdf, danhSach);
        KiemTraPdf(duongDanPdf);
        Assert.Equal(7, ketQuaPdf.SoDong);

        var duongDanExcel = DuongDan("DanhSachLop.xlsx");
        var ketQuaExcel = report.XuatDanhSachLopExcel(duongDanExcel, danhSach);
        Assert.Equal(7, ketQuaExcel.SoDong);

        using var workbook = new XLWorkbook(duongDanExcel);
        var sheet = workbook.Worksheet(1);
        Assert.Equal("DANH SÁCH LỚP", sheet.Cell(1, 1).GetString());
        // Danh sách lớp sắp xếp theo mã lớp nên lớp khóa 2023 đứng đầu.
        Assert.Equal("23CNTT01", sheet.Cell(4, 2).GetString());
    }

    [Fact]
    public void XuatPdfVaExcel_DanhSachGiaoVienTheoKhoa()
    {
        using var context = TestDb.TaoContext();
        var danhSach = new GiaoVienService(context).LocTheoKhoa("CNTT");
        var report = new ReportService();
        const string tieuDe = "DANH SÁCH GIÁO VIÊN KHOA CÔNG NGHỆ THÔNG TIN";

        var duongDanPdf = DuongDan("DanhSachGiaoVien.pdf");
        var ketQuaPdf = report.XuatDanhSachGiaoVienPdf(duongDanPdf, danhSach, tieuDe);
        KiemTraPdf(duongDanPdf);
        Assert.Equal(4, ketQuaPdf.SoDong);

        var duongDanExcel = DuongDan("DanhSachGiaoVien.xlsx");
        report.XuatDanhSachGiaoVienExcel(duongDanExcel, danhSach, tieuDe);

        using var workbook = new XLWorkbook(duongDanExcel);
        var sheet = workbook.Worksheet(1);
        Assert.Equal(tieuDe, sheet.Cell(1, 1).GetString());
        Assert.Equal("GV001", sheet.Cell(4, 2).GetString());
    }

    [Fact]
    public void XuatPdfVaExcel_BangDiemTheoLop()
    {
        using var context = TestDb.TaoContext();
        var danhSach = new DiemService(context).Loc(maLop: "24CNTT01");
        var report = new ReportService();
        const string tieuDe = "BẢNG ĐIỂM LỚP 24CNTT01";

        var duongDanPdf = DuongDan("BangDiem.pdf");
        var ketQuaPdf = report.XuatBangDiemPdf(duongDanPdf, danhSach, tieuDe);
        KiemTraPdf(duongDanPdf);
        Assert.Equal(24, ketQuaPdf.SoDong);

        var duongDanExcel = DuongDan("BangDiem.xlsx");
        report.XuatBangDiemExcel(duongDanExcel, danhSach, tieuDe);

        using var workbook = new XLWorkbook(duongDanExcel);
        var sheet = workbook.Worksheet(1);
        Assert.Equal(tieuDe, sheet.Cell(1, 1).GetString());
        Assert.Equal("2410100001", sheet.Cell(4, 2).GetString());
        // Cột 10 là điểm tổng kết, phải là số.
        Assert.True(sheet.Cell(4, 10).GetDouble() > 0);
    }

    [Fact]
    public void XuatPdfVaExcel_ThongKeXepLoai()
    {
        using var context = TestDb.TaoContext();
        var danhSach = new DiemService(context).ThongKeXepLoai();
        var report = new ReportService();

        var duongDanPdf = DuongDan("ThongKeXepLoai.pdf");
        var ketQuaPdf = report.XuatThongKeXepLoaiPdf(duongDanPdf, danhSach);
        KiemTraPdf(duongDanPdf);
        Assert.Equal(5, // 5 dong xep loai
             ketQuaPdf.SoDong);

        var duongDanExcel = DuongDan("ThongKeXepLoai.xlsx");
        report.XuatThongKeXepLoaiExcel(duongDanExcel, danhSach);

        using var workbook = new XLWorkbook(duongDanExcel);
        var sheet = workbook.Worksheet(1);
        Assert.Equal("THỐNG KÊ XẾP LOẠI", sheet.Cell(1, 1).GetString());
        Assert.Equal("Xuất sắc", sheet.Cell(4, 2).GetString());
    }
}
