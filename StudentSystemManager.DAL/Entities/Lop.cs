namespace StudentSystemManager.DAL.Entities;

/// <summary>Lớp học thuộc một khoa, theo khóa học (ví dụ 2024-2028).</summary>
public class Lop
{
    public string MaLop { get; set; } = string.Empty;
    public string TenLop { get; set; } = string.Empty;
    public string MaKhoa { get; set; } = string.Empty;
    public string KhoaHoc { get; set; } = string.Empty;

    /// <summary>Khoa mà lớp trực thuộc.</summary>
    public Khoa? Khoa { get; set; }

    /// <summary>Sinh viên của lớp.</summary>
    public ICollection<SinhVien> DanhSachSinhVien { get; set; } = new List<SinhVien>();
}
