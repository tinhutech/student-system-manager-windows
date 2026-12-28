using Microsoft.EntityFrameworkCore;
using StudentSystemManager.DAL;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.Tests;

/// <summary>Tạo DbContext InMemory riêng cho từng test, đã nạp dữ liệu mẫu.</summary>
public static class TestDb
{
    public static QuanLySinhVienDbContext TaoContext()
    {
        var options = new DbContextOptionsBuilder<QuanLySinhVienDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new QuanLySinhVienDbContext(options);
        DbInitializer.Initialize(context);
        return context;
    }

    /// <summary>Sinh viên hợp lệ dùng cho các test thêm/sửa.</summary>
    public static SinhVien SinhVienMau(string ma = "2410999999") => new()
    {
        MaSinhVien = ma,
        HoTen = "Sinh Viên Kiểm Thử",
        MaLop = "24CNTT01",
        HeDaoTao = "Chính quy",
        NgaySinh = new DateTime(2006, 5, 20),
        DiaChi = "Quận 1, TP.HCM",
        GioiTinh = "Nam",
        SoDienThoai = "0909999999",
    };

    /// <summary>Giáo viên hợp lệ dùng cho các test thêm/sửa.</summary>
    public static GiaoVien GiaoVienMau(string ma = "GV999") => new()
    {
        MaGiaoVien = ma,
        HoTen = "Giáo Viên Kiểm Thử",
        MaKhoa = "CNTT",
        NgaySinh = new DateTime(1990, 3, 15),
        GioiTinh = "Nữ",
        DiaChi = "Quận 3, TP.HCM",
        SoDienThoai = "0908888888",
        Email = "gv999@hutech.edu.vn",
        HocVi = "Thạc sĩ",
    };

    /// <summary>Khoa hợp lệ dùng cho các test thêm/sửa/xóa.</summary>
    public static Khoa KhoaMau(string ma = "TEST") => new()
    {
        MaKhoa = ma,
        TenKhoa = "Khoa kiểm thử",
        TruongKhoa = "Trưởng Khoa Mẫu",
        SoDienThoai = "0907777777",
        Email = "khoa.test@hutech.edu.vn",
    };

    /// <summary>Môn học hợp lệ dùng cho các test thêm/sửa/xóa.</summary>
    public static MonHoc MonHocMau(string ma = "MH999") => new()
    {
        MaMonHoc = ma,
        TenMonHoc = "Môn kiểm thử",
        SoTinChi = 3,
        SoTiet = 45,
        HocKy = 1,
        MaKhoa = "CNTT",
    };
}
