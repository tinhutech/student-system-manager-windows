using Microsoft.EntityFrameworkCore;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.DAL;

/// <summary>
/// Tạo cơ sở dữ liệu (nếu chưa có) và nạp dữ liệu mẫu lần đầu:
/// 4 khoa, 7 lớp, 25 sinh viên, 10 giáo viên,
/// 10 môn học, 52 dòng điểm. Dữ liệu khớp với Database/QuanLySinhVien.sql.
/// Chỉ nạp khi cơ sở dữ liệu hoàn toàn trống (lần chạy đầu).
/// </summary>
public static class DbInitializer
{
    public static void Initialize(QuanLySinhVienDbContext context)
    {
        context.Database.EnsureCreated();

        // Chi nap du lieu mau khi CSDL hoan toan trong (lan chay dau).
        // Tranh nap lai du lieu mau sau khi nguoi dung da xoa, va tranh
        // seed tung bang rieng le gay loi khoa ngoai khi du lieu dang do.
        var coDuLieu = context.Khoa.Any() || context.Lop.Any() ||
            context.GiaoVien.Any() || context.MonHoc.Any() ||
            context.SinhVien.Any() || context.Diem.Any();
        if (coDuLieu)
            return;

        using var giaoDich = context.Database.IsRelational()
            ? context.Database.BeginTransaction() : null;
        context.Khoa.AddRange(TaoDanhSachKhoa());
        context.SaveChanges();
        context.Lop.AddRange(TaoDanhSachLop());
        context.SaveChanges();
        context.GiaoVien.AddRange(TaoDanhSachGiaoVien());
        context.SaveChanges();
        context.MonHoc.AddRange(TaoDanhSachMonHoc());
        context.SaveChanges();
        context.SinhVien.AddRange(TaoDanhSachSinhVien());
        context.SaveChanges();
        context.Diem.AddRange(TaoDanhSachDiem());
        context.SaveChanges();
        giaoDich?.Commit();
    }

    public static List<Khoa> TaoDanhSachKhoa() => new()
    {
        new Khoa { MaKhoa = "CNTT", TenKhoa = "Công nghệ thông tin", TruongKhoa = "Nguyễn Minh Tuấn", SoDienThoai = "0901000001", Email = "khoa.cntt@truong.edu.vn" },
        new Khoa { MaKhoa = "QTKD", TenKhoa = "Quản trị kinh doanh", TruongKhoa = "Trần Thu Hiền", SoDienThoai = "0901000002", Email = "khoa.qtkd@truong.edu.vn" },
        new Khoa { MaKhoa = "NNA", TenKhoa = "Ngôn ngữ Anh", TruongKhoa = "Lê Phương Anh", SoDienThoai = "0901000003", Email = "khoa.nna@truong.edu.vn" },
        new Khoa { MaKhoa = "KTXD", TenKhoa = "Kỹ thuật xây dựng", TruongKhoa = "Phạm Văn Hùng", SoDienThoai = "0901000004", Email = "khoa.ktxd@truong.edu.vn" },
    };

    public static List<Lop> TaoDanhSachLop() => new()
    {
        new Lop { MaLop = "24CNTT01", TenLop = "Công nghệ thông tin 1", MaKhoa = "CNTT", KhoaHoc = "2024-2028" },
        new Lop { MaLop = "24CNTT02", TenLop = "Công nghệ thông tin 2", MaKhoa = "CNTT", KhoaHoc = "2024-2028" },
        new Lop { MaLop = "23CNTT01", TenLop = "Công nghệ thông tin 1", MaKhoa = "CNTT", KhoaHoc = "2023-2027" },
        new Lop { MaLop = "24QTKD01", TenLop = "Quản trị kinh doanh 1", MaKhoa = "QTKD", KhoaHoc = "2024-2028" },
        new Lop { MaLop = "24NNA01", TenLop = "Ngôn ngữ Anh 1", MaKhoa = "NNA", KhoaHoc = "2024-2028" },
        new Lop { MaLop = "23KTXD01", TenLop = "Kỹ thuật xây dựng 1", MaKhoa = "KTXD", KhoaHoc = "2023-2027" },
        new Lop { MaLop = "24CNTT03", TenLop = "Công nghệ thông tin 3", MaKhoa = "CNTT", KhoaHoc = "2024-2028" },
    };

    public static List<SinhVien> TaoDanhSachSinhVien() => new()
    {
        // Lớp 24CNTT01
        Sv("2410100001", "Nguyễn Văn An", "24CNTT01", "Chính quy", 2006, 3, 15, "Quận 1, TP.HCM", "Nam", "0901234501"),
        Sv("2410100002", "Trần Thị Bình", "24CNTT01", "Chính quy", 2006, 7, 22, "Quận 3, TP.HCM", "Nữ", "0901234502"),
        Sv("2410100003", "Lê Hoàng Cường", "24CNTT01", "Chính quy", 2005, 11, 5, "Bình Thạnh, TP.HCM", "Nam", "0901234503"),
        Sv("2410100004", "Phạm Thu Dung", "24CNTT01", "Chính quy", 2006, 1, 18, "Gò Vấp, TP.HCM", "Nữ", "0901234504"),
        Sv("2410100005", "Võ Minh Đức", "24CNTT01", "Chính quy", 2005, 9, 30, "Tân Bình, TP.HCM", "Nam", "0901234505"),
        Sv("2410100006", "Đặng Ngọc Hà", "24CNTT01", "Chính quy", 2006, 4, 12, "Phú Nhuận, TP.HCM", "Nữ", "0901234506"),
        Sv("2410100007", "Bùi Quốc Huy", "24CNTT01", "Chính quy", 2005, 12, 25, "Quận 7, TP.HCM", "Nam", "0901234507"),
        Sv("2410100008", "Hồ Thanh Lan", "24CNTT01", "Chính quy", 2006, 6, 8, "TP. Thủ Đức, TP.HCM", "Nữ", "0901234508"),
        // Lớp 24CNTT02
        Sv("2410100101", "Ngô Văn Khánh", "24CNTT02", "Chính quy", 2006, 2, 14, "Quận 10, TP.HCM", "Nam", "0912345601"),
        Sv("2410100102", "Dương Thị Mai", "24CNTT02", "Chính quy", 2006, 8, 27, "Quận 5, TP.HCM", "Nữ", "0912345602"),
        Sv("2410100103", "Lý Tuấn Nam", "24CNTT02", "Liên thông", 2005, 10, 3, "Bình Tân, TP.HCM", "Nam", "0912345603"),
        Sv("2410100104", "Trịnh Phương Linh", "24CNTT02", "Chính quy", 2006, 5, 19, "Tân Phú, TP.HCM", "Nữ", "0912345604"),
        // Lớp 23CNTT01
        Sv("2310100001", "Phan Văn Phúc", "23CNTT01", "Chính quy", 2005, 1, 11, "Quận 12, TP.HCM", "Nam", "0923456701"),
        Sv("2310100002", "Vũ Thị Quỳnh", "23CNTT01", "Chính quy", 2005, 3, 23, "Hóc Môn, TP.HCM", "Nữ", "0923456702"),
        Sv("2310100003", "Đỗ Minh Sơn", "23CNTT01", "Vừa học vừa làm", 2004, 7, 16, "Củ Chi, TP.HCM", "Nam", "0923456703"),
        Sv("2310100004", "Huỳnh Ngọc Trâm", "23CNTT01", "Chính quy", 2005, 9, 29, "Bình Chánh, TP.HCM", "Nữ", "0923456704"),
        // Lớp 24QTKD01
        Sv("2410200001", "Nguyễn Thị Uyên", "24QTKD01", "Chính quy", 2006, 4, 7, "Quận 4, TP.HCM", "Nữ", "0934567801"),
        Sv("2410200002", "Trần Quốc Việt", "24QTKD01", "Liên thông", 2005, 11, 20, "Quận 8, TP.HCM", "Nam", "0934567802"),
        Sv("2410200003", "Lê Thị Xuân", "24QTKD01", "Chính quy", 2006, 6, 13, "Nhà Bè, TP.HCM", "Nữ", "0934567803"),
        // Lớp 24NNA01
        Sv("2410300001", "Phạm Ngọc Yến", "24NNA01", "Chính quy", 2006, 2, 26, "TP. Thủ Đức, TP.HCM", "Nữ", "0945678901"),
        Sv("2410300002", "Võ Hoàng Anh", "24NNA01", "Chính quy", 2005, 8, 9, "Biên Hòa, Đồng Nai", "Nam", "0945678902"),
        Sv("2410300003", "Đặng Thu Hằng", "24NNA01", "Vừa học vừa làm", 2006, 10, 31, "Thủ Dầu Một, Bình Dương", "Nữ", "0945678903"),
        // Lớp 23KTXD01
        Sv("2310400001", "Bùi Văn Khoa", "23KTXD01", "Chính quy", 2004, 5, 17, "Tân An, Long An", "Nam", "0956789001"),
        Sv("2310400002", "Hồ Thị Lam", "23KTXD01", "Liên thông", 2005, 12, 4, "Mỹ Tho, Tiền Giang", "Nữ", "0956789002"),
        // Lớp 24CNTT03
        Sv("2410100025", "Nguyễn Văn Mẫu", "24CNTT03", "Chính quy", 2006, 6, 15, "TP. Hồ Chí Minh", "Nam", "0900000000"),
    };

    public static List<GiaoVien> TaoDanhSachGiaoVien() => new()
    {
        Gv("GV001", "Nguyễn Minh Tuấn", "CNTT", 1980, 5, 12, "Nam", "Quận 1, TP.HCM", "0902111001", "gv001@truong.edu.vn", "Tiến sĩ"),
        Gv("GV002", "Trần Khánh Linh", "CNTT", 1988, 9, 3, "Nữ", "Quận 3, TP.HCM", "0902111002", "gv002@truong.edu.vn", "Thạc sĩ"),
        Gv("GV003", "Lê Văn Đức", "CNTT", 1985, 2, 20, "Nam", "Bình Thạnh, TP.HCM", "0902111003", "gv003@truong.edu.vn", "Thạc sĩ"),
        Gv("GV004", "Phạm Thu Trang", "CNTT", 1990, 11, 15, "Nữ", "Gò Vấp, TP.HCM", "0902111004", "gv004@truong.edu.vn", "Thạc sĩ"),
        Gv("GV005", "Trần Thu Hiền", "QTKD", 1982, 7, 8, "Nữ", "Quận 5, TP.HCM", "0902111005", "gv005@truong.edu.vn", "Tiến sĩ"),
        Gv("GV006", "Ngô Quốc Bảo", "QTKD", 1987, 4, 25, "Nam", "Quận 10, TP.HCM", "0902111006", "gv006@truong.edu.vn", "Thạc sĩ"),
        Gv("GV007", "Lê Phương Anh", "NNA", 1984, 12, 1, "Nữ", "Phú Nhuận, TP.HCM", "0902111007", "gv007@truong.edu.vn", "Tiến sĩ"),
        Gv("GV008", "Đỗ Thanh Tùng", "NNA", 1991, 6, 18, "Nam", "Tân Bình, TP.HCM", "0902111008", "gv008@truong.edu.vn", "Thạc sĩ"),
        Gv("GV009", "Phạm Văn Hùng", "KTXD", 1978, 3, 30, "Nam", "Quận 7, TP.HCM", "0902111009", "gv009@truong.edu.vn", "Tiến sĩ"),
        Gv("GV010", "Vũ Ngọc Mai", "KTXD", 1989, 10, 9, "Nữ", "TP. Thủ Đức, TP.HCM", "0902111010", "gv010@truong.edu.vn", "Thạc sĩ"),
    };

    public static List<MonHoc> TaoDanhSachMonHoc() => new()
    {
        new MonHoc { MaMonHoc = "MH001", TenMonHoc = "Lập trình C#", SoTinChi = 3, SoTiet = 45, HocKy = 1, MaKhoa = "CNTT" },
        new MonHoc { MaMonHoc = "MH002", TenMonHoc = "Cơ sở dữ liệu", SoTinChi = 3, SoTiet = 45, HocKy = 2, MaKhoa = "CNTT" },
        new MonHoc { MaMonHoc = "MH003", TenMonHoc = "Lập trình Web", SoTinChi = 3, SoTiet = 45, HocKy = 3, MaKhoa = "CNTT" },
        new MonHoc { MaMonHoc = "MH004", TenMonHoc = "Mạng máy tính", SoTinChi = 2, SoTiet = 30, HocKy = 4, MaKhoa = "CNTT" },
        new MonHoc { MaMonHoc = "MH005", TenMonHoc = "Quản trị học", SoTinChi = 3, SoTiet = 45, HocKy = 1, MaKhoa = "QTKD" },
        new MonHoc { MaMonHoc = "MH006", TenMonHoc = "Marketing căn bản", SoTinChi = 2, SoTiet = 30, HocKy = 2, MaKhoa = "QTKD" },
        new MonHoc { MaMonHoc = "MH007", TenMonHoc = "Tiếng Anh 1", SoTinChi = 3, SoTiet = 45, HocKy = 1, MaKhoa = "NNA" },
        new MonHoc { MaMonHoc = "MH008", TenMonHoc = "Kỹ năng nghe nói", SoTinChi = 2, SoTiet = 30, HocKy = 2, MaKhoa = "NNA" },
        new MonHoc { MaMonHoc = "MH009", TenMonHoc = "Cơ học kết cấu", SoTinChi = 3, SoTiet = 45, HocKy = 1, MaKhoa = "KTXD" },
        new MonHoc { MaMonHoc = "MH010", TenMonHoc = "Vật liệu xây dựng", SoTinChi = 2, SoTiet = 30, HocKy = 2, MaKhoa = "KTXD" },
    };

    public static List<Diem> TaoDanhSachDiem() => new()
    {
        Dm("2410100001", "MH001", 1, 8.5m, 8.0m),
        Dm("2410100001", "MH002", 2, 7.0m, 7.5m),
        Dm("2410100001", "MH003", 3, 9.0m, 8.5m),
        Dm("2410100002", "MH001", 1, 6.5m, 7.0m),
        Dm("2410100002", "MH002", 2, 5.5m, 6.0m),
        Dm("2410100002", "MH003", 3, 8.0m, 9.0m),
        Dm("2410100003", "MH001", 1, 4.5m, 5.0m),
        Dm("2410100003", "MH002", 2, 7.5m, 8.0m),
        Dm("2410100003", "MH003", 3, 9.5m, 9.0m),
        Dm("2410100004", "MH001", 1, 6.0m, 5.5m),
        Dm("2410100004", "MH002", 2, 8.5m, 8.0m),
        Dm("2410100004", "MH003", 3, 7.0m, 7.5m),
        Dm("2410100005", "MH001", 1, 9.0m, 8.5m),
        Dm("2410100005", "MH002", 2, 6.5m, 7.0m),
        Dm("2410100005", "MH003", 3, 5.5m, 6.0m),
        Dm("2410100006", "MH001", 1, 8.0m, 9.0m),
        Dm("2410100006", "MH002", 2, 4.5m, 5.0m),
        Dm("2410100006", "MH003", 3, 7.5m, 8.0m),
        Dm("2410100007", "MH001", 1, 9.5m, 9.0m),
        Dm("2410100007", "MH002", 2, 6.0m, 5.5m),
        Dm("2410100007", "MH003", 3, 8.5m, 8.0m),
        Dm("2410100008", "MH001", 1, 7.0m, 7.5m),
        Dm("2410100008", "MH002", 2, 9.0m, 8.5m),
        Dm("2410100008", "MH003", 3, 6.5m, 7.0m),
        Dm("2410100101", "MH001", 1, 5.5m, 6.0m),
        Dm("2410100101", "MH002", 2, 8.0m, 9.0m),
        Dm("2410100102", "MH001", 1, 4.5m, 5.0m),
        Dm("2410100102", "MH002", 2, 7.5m, 8.0m),
        Dm("2410100103", "MH001", 1, 9.5m, 9.0m),
        Dm("2410100103", "MH002", 2, 6.0m, 5.5m),
        Dm("2410100104", "MH001", 1, 8.5m, 8.0m),
        Dm("2410100104", "MH002", 2, 7.0m, 7.5m),
        Dm("2410200001", "MH005", 1, 9.0m, 8.5m),
        Dm("2410200001", "MH006", 2, 6.5m, 7.0m),
        Dm("2410200002", "MH005", 1, 5.5m, 6.0m),
        Dm("2410200002", "MH006", 2, 8.0m, 9.0m),
        Dm("2410200003", "MH005", 1, 4.5m, 5.0m),
        Dm("2410200003", "MH006", 2, 7.5m, 8.0m),
        Dm("2410300001", "MH007", 1, 9.5m, 9.0m),
        Dm("2410300001", "MH008", 2, 6.0m, 5.5m),
        Dm("2410300002", "MH007", 1, 8.5m, 8.0m),
        Dm("2410300002", "MH008", 2, 7.0m, 7.5m),
        Dm("2410300003", "MH007", 1, 9.0m, 8.5m),
        Dm("2410300003", "MH008", 2, 6.5m, 7.0m),
        Dm("2310400001", "MH009", 1, 5.5m, 6.0m),
        Dm("2310400001", "MH010", 2, 8.0m, 9.0m),
        Dm("2310400002", "MH009", 1, 4.5m, 5.0m),
        Dm("2310400002", "MH010", 2, 7.5m, 8.0m),
        Dm("2410100025", "MH001", 1, 9.0m, 8.5m),
        Dm("2410100025", "MH002", 2, 8.5m, 9.0m),
        Dm("2410100025", "MH003", 3, 9.5m, 9.0m),
        Dm("2410100025", "MH004", 4, 8.0m, 8.5m),
    };

    private static SinhVien Sv(string ma, string hoTen, string maLop, string heDaoTao,
        int nam, int thang, int ngay, string diaChi, string gioiTinh, string soDienThoai) => new()
    {
        MaSinhVien = ma,
        HoTen = hoTen,
        MaLop = maLop,
        HeDaoTao = heDaoTao,
        NgaySinh = new DateTime(nam, thang, ngay),
        DiaChi = diaChi,
        GioiTinh = gioiTinh,
        SoDienThoai = soDienThoai,
    };

    private static GiaoVien Gv(string ma, string hoTen, string maKhoa,
        int nam, int thang, int ngay, string gioiTinh, string diaChi,
        string soDienThoai, string email, string hocVi) => new()
    {
        MaGiaoVien = ma,
        HoTen = hoTen,
        MaKhoa = maKhoa,
        NgaySinh = new DateTime(nam, thang, ngay),
        GioiTinh = gioiTinh,
        DiaChi = diaChi,
        SoDienThoai = soDienThoai,
        Email = email,
        HocVi = hocVi,
    };

    private static Diem Dm(string maSinhVien, string maMonHoc, int hocKy,
        decimal diemQuaTrinh, decimal diemCuoiKy)
    {
        var diem = new Diem
        {
            MaSinhVien = maSinhVien,
            MaMonHoc = maMonHoc,
            HocKy = hocKy,
            DiemQuaTrinh = diemQuaTrinh,
            DiemCuoiKy = diemCuoiKy,
        };
        diem.TinhLai();
        return diem;
    }
}
