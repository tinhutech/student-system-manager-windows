namespace StudentSystemManager.DAL.Entities;

/// <summary>Sinh viên thuộc một lớp. MaSinhVien gồm đúng 10 ký tự số.</summary>
public class SinhVien
{
    public string MaSinhVien { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string MaLop { get; set; } = string.Empty;
    public string HeDaoTao { get; set; } = string.Empty;
    public DateTime NgaySinh { get; set; }
    public string DiaChi { get; set; } = string.Empty;
    public string GioiTinh { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;

    /// <summary>Lớp mà sinh viên đang theo học.</summary>
    public Lop? Lop { get; set; }

    /// <summary>Các dòng điểm của sinh viên.</summary>
    public ICollection<Diem> DanhSachDiem { get; set; } = new List<Diem>();
}
