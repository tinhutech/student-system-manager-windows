using System.Text.RegularExpressions;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.BUS;

/// <summary>
/// Kiểm tra tính hợp lệ của dữ liệu trước khi lưu xuống cơ sở dữ liệu.
/// Mọi lỗi đều ném <see cref="ValidationException"/> với thông báo tiếng Việt rõ ràng.
/// </summary>
public static class KiemTraDuLieu
{
    public static readonly string[] DanhSachHeDaoTao =
        { "Chính quy", "Liên thông", "Vừa học vừa làm" };

    public static readonly string[] DanhSachGioiTinh = { "Nam", "Nữ" };

    public static readonly string[] DanhSachHocVi =
        { "Cử nhân", "Kỹ sư", "Thạc sĩ", "Tiến sĩ", "Phó giáo sư", "Giáo sư" };

    // ---------------------------------------------------------- Sinh viên

    public static void KiemTraSinhVien(SinhVien sv)
    {
        if (string.IsNullOrWhiteSpace(sv.MaSinhVien))
            throw new ValidationException("Vui lòng nhập mã sinh viên.");
        if (sv.MaSinhVien.Trim().Length != 10 || !sv.MaSinhVien.Trim().All(char.IsDigit))
            throw new ValidationException("Mã sinh viên phải gồm đúng 10 ký tự số.");

        KiemTraHoTen(sv.HoTen, "sinh viên");

        if (string.IsNullOrWhiteSpace(sv.MaLop))
            throw new ValidationException("Vui lòng chọn lớp cho sinh viên.");

        if (!DanhSachHeDaoTao.Contains(sv.HeDaoTao))
            throw new ValidationException(
                $"Hệ đào tạo phải là một trong các giá trị: {string.Join(", ", DanhSachHeDaoTao)}.");

        KiemTraNgaySinh(sv.NgaySinh, tuoiToiThieu: 15, tuoiToiDa: 60, doiTuong: "sinh viên");
        KiemTraDiaChi(sv.DiaChi);
        KiemTraGioiTinh(sv.GioiTinh);
        KiemTraSoDienThoai(sv.SoDienThoai);
    }

    // ---------------------------------------------------------- Giáo viên

    public static void KiemTraGiaoVien(GiaoVien gv)
    {
        KiemTraMa(gv.MaGiaoVien, "mã giáo viên");
        KiemTraHoTen(gv.HoTen, "giáo viên");

        if (string.IsNullOrWhiteSpace(gv.MaKhoa))
            throw new ValidationException("Vui lòng chọn khoa cho giáo viên.");

        KiemTraNgaySinh(gv.NgaySinh, tuoiToiThieu: 20, tuoiToiDa: 70, doiTuong: "giáo viên");
        KiemTraGioiTinh(gv.GioiTinh);
        KiemTraDiaChi(gv.DiaChi);
        KiemTraSoDienThoai(gv.SoDienThoai);
        KiemTraEmail(gv.Email);

        if (!DanhSachHocVi.Contains(gv.HocVi))
            throw new ValidationException(
                $"Học vị phải là một trong các giá trị: {string.Join(", ", DanhSachHocVi)}.");
    }

    // --------------------------------------------------------------- Lớp

    public static void KiemTraLop(Lop lop)
    {
        KiemTraMa(lop.MaLop, "mã lớp");

        if (string.IsNullOrWhiteSpace(lop.TenLop))
            throw new ValidationException("Vui lòng nhập tên lớp.");
        if (lop.TenLop.Trim().Length > 100)
            throw new ValidationException("Tên lớp tối đa 100 ký tự.");

        if (string.IsNullOrWhiteSpace(lop.MaKhoa))
            throw new ValidationException("Vui lòng chọn khoa cho lớp.");

        KiemTraKhoaHoc(lop.KhoaHoc);
    }

    // -------------------------------------------------------------- Khoa

    public static void KiemTraKhoa(Khoa khoa)
    {
        KiemTraMa(khoa.MaKhoa, "mã khoa");

        if (string.IsNullOrWhiteSpace(khoa.TenKhoa))
            throw new ValidationException("Vui lòng nhập tên khoa.");
        if (khoa.TenKhoa.Trim().Length > 100)
            throw new ValidationException("Tên khoa tối đa 100 ký tự.");

        if (string.IsNullOrWhiteSpace(khoa.TruongKhoa))
            throw new ValidationException("Vui lòng nhập họ tên trưởng khoa.");
        if (khoa.TruongKhoa.Trim().Length > 100)
            throw new ValidationException("Họ tên trưởng khoa tối đa 100 ký tự.");

        KiemTraSoDienThoai(khoa.SoDienThoai);
        KiemTraEmail(khoa.Email);
    }

    // ----------------------------------------------------------- Môn học

    public static void KiemTraMonHoc(MonHoc mon)
    {
        KiemTraMa(mon.MaMonHoc, "mã môn học");

        if (string.IsNullOrWhiteSpace(mon.TenMonHoc))
            throw new ValidationException("Vui lòng nhập tên môn học.");
        if (mon.TenMonHoc.Trim().Length > 100)
            throw new ValidationException("Tên môn học tối đa 100 ký tự.");

        if (mon.SoTinChi <= 0)
            throw new ValidationException("Số tín chỉ phải lớn hơn 0.");
        if (mon.SoTinChi > 10)
            throw new ValidationException("Số tín chỉ tối đa là 10.");

        if (mon.SoTiet <= 0)
            throw new ValidationException("Số tiết phải lớn hơn 0.");
        if (mon.SoTiet > 300)
            throw new ValidationException("Số tiết tối đa là 300.");

        KiemTraHocKy(mon.HocKy);

        if (string.IsNullOrWhiteSpace(mon.MaKhoa))
            throw new ValidationException("Vui lòng chọn khoa phụ trách môn học.");
    }

    // --------------------------------------------------------------- Điểm

    public static void KiemTraDiem(Diem diem)
    {
        if (string.IsNullOrWhiteSpace(diem.MaSinhVien))
            throw new ValidationException("Vui lòng chọn sinh viên.");
        if (string.IsNullOrWhiteSpace(diem.MaMonHoc))
            throw new ValidationException("Vui lòng chọn môn học.");

        KiemTraHocKy(diem.HocKy);
        KiemTraDiemSo(diem.DiemQuaTrinh, "Điểm quá trình");
        KiemTraDiemSo(diem.DiemCuoiKy, "Điểm cuối kỳ");

        if (diem.GhiChu != null && diem.GhiChu.Trim().Length > 200)
            throw new ValidationException("Ghi chú tối đa 200 ký tự.");
    }

    public static void KiemTraDiemSo(decimal diem, string tenTruong)
    {
        if (diem < 0 || diem > 10)
            throw new ValidationException($"{tenTruong} phải nằm trong khoảng từ 0 đến 10.");
    }

    public static void KiemTraHocKy(int hocKy)
    {
        if (hocKy < 1 || hocKy > 12)
            throw new ValidationException("Học kỳ phải là số nguyên từ 1 đến 12.");
    }

    // ----------------------------------------------------- Kiểm tra chung

    /// <summary>Mã (lớp/khoa/giáo viên/môn): không trống, tối đa 20 ký tự, không khoảng trắng.</summary>
    public static void KiemTraMa(string? ma, string tenTruong)
    {
        if (string.IsNullOrWhiteSpace(ma))
            throw new ValidationException($"Vui lòng nhập {tenTruong}.");
        if (ma.Trim().Length > 20)
            throw new ValidationException($"{VietHoaChuDau(tenTruong)} tối đa 20 ký tự.");
        if (ma.Any(char.IsWhiteSpace))
            throw new ValidationException($"{VietHoaChuDau(tenTruong)} không được chứa khoảng trắng.");
    }

    public static void KiemTraHoTen(string? hoTen, string doiTuong)
    {
        if (string.IsNullOrWhiteSpace(hoTen))
            throw new ValidationException($"Vui lòng nhập họ tên {doiTuong}.");
        if (hoTen.Trim().Length > 100)
            throw new ValidationException($"Họ tên {doiTuong} tối đa 100 ký tự.");
    }

    public static void KiemTraNgaySinh(DateTime ngaySinh, int tuoiToiThieu, int tuoiToiDa, string doiTuong)
    {
        var homNay = DateTime.Today;
        if (ngaySinh.Date >= homNay)
            throw new ValidationException("Ngày sinh phải là ngày trong quá khứ.");

        var tuoi = homNay.Year - ngaySinh.Year;
        if (ngaySinh.Date > homNay.AddYears(-tuoi))
            tuoi--;

        if (tuoi < tuoiToiThieu || tuoi > tuoiToiDa)
            throw new ValidationException(
                $"Tuổi {doiTuong} phải từ {tuoiToiThieu} đến {tuoiToiDa} tuổi.");
    }

    public static void KiemTraDiaChi(string? diaChi)
    {
        if (string.IsNullOrWhiteSpace(diaChi))
            throw new ValidationException("Vui lòng nhập địa chỉ.");
        if (diaChi.Trim().Length > 200)
            throw new ValidationException("Địa chỉ tối đa 200 ký tự.");
    }

    public static void KiemTraGioiTinh(string? gioiTinh)
    {
        if (!DanhSachGioiTinh.Contains(gioiTinh))
            throw new ValidationException("Giới tính phải là Nam hoặc Nữ.");
    }

    public static void KiemTraSoDienThoai(string? soDienThoai)
    {
        if (string.IsNullOrWhiteSpace(soDienThoai))
            throw new ValidationException("Vui lòng nhập số điện thoại.");
        var sdt = soDienThoai.Trim();
        if (sdt.Length != 10 || !sdt.All(char.IsDigit) || !sdt.StartsWith('0'))
            throw new ValidationException("Số điện thoại phải gồm 10 số và bắt đầu bằng số 0.");
    }

    public static void KiemTraEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ValidationException("Vui lòng nhập email.");
        if (email.Trim().Length > 100 ||
            !Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new ValidationException("Email không đúng định dạng, ví dụ ten@truong.edu.vn.");
    }

    /// <summary>Khóa học dạng YYYY-YYYY, năm kết thúc lớn hơn năm bắt đầu.</summary>
    public static void KiemTraKhoaHoc(string? khoaHoc)
    {
        if (string.IsNullOrWhiteSpace(khoaHoc))
            throw new ValidationException("Vui lòng nhập khóa học, ví dụ 2024-2028.");

        var match = Regex.Match(khoaHoc.Trim(), @"^(\d{4})-(\d{4})$");
        if (!match.Success)
            throw new ValidationException("Khóa học phải có dạng YYYY-YYYY, ví dụ 2024-2028.");

        var namBatDau = int.Parse(match.Groups[1].Value);
        var namKetThuc = int.Parse(match.Groups[2].Value);
        if (namKetThuc <= namBatDau)
            throw new ValidationException("Năm kết thúc khóa học phải lớn hơn năm bắt đầu.");
    }

    private static string VietHoaChuDau(string text) =>
        text.Length == 0 ? text : char.ToUpperInvariant(text[0]) + text[1..];
}
