namespace StudentSystemManager.DAL.Entities;

/// <summary>Khoa đào tạo, ví dụ Công nghệ thông tin.</summary>
public class Khoa
{
    public string MaKhoa { get; set; } = string.Empty;
    public string TenKhoa { get; set; } = string.Empty;
    public string TruongKhoa { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    /// <summary>Các lớp thuộc khoa này.</summary>
    public ICollection<Lop> DanhSachLop { get; set; } = new List<Lop>();

    /// <summary>Giáo viên thuộc khoa này.</summary>
    public ICollection<GiaoVien> DanhSachGiaoVien { get; set; } = new List<GiaoVien>();

    /// <summary>Môn học do khoa phụ trách.</summary>
    public ICollection<MonHoc> DanhSachMonHoc { get; set; } = new List<MonHoc>();
}
