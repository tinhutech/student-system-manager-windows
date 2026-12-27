namespace StudentSystemManager.DAL.Entities;

/// <summary>Giáo viên thuộc một khoa.</summary>
public class GiaoVien
{
    public string MaGiaoVien { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string MaKhoa { get; set; } = string.Empty;
    public DateTime NgaySinh { get; set; }
    public string GioiTinh { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string HocVi { get; set; } = string.Empty;

    /// <summary>Khoa mà giáo viên trực thuộc.</summary>
    public Khoa? Khoa { get; set; }
}
