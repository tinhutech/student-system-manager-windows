namespace StudentSystemManager.DAL.Entities;

/// <summary>Môn học do một khoa phụ trách.</summary>
public class MonHoc
{
    public string MaMonHoc { get; set; } = string.Empty;
    public string TenMonHoc { get; set; } = string.Empty;
    public int SoTinChi { get; set; }
    public int SoTiet { get; set; }
    public int HocKy { get; set; }
    public string MaKhoa { get; set; } = string.Empty;

    /// <summary>Khoa phụ trách môn học.</summary>
    public Khoa? Khoa { get; set; }

    /// <summary>Các dòng điểm của môn học này.</summary>
    public ICollection<Diem> DanhSachDiem { get; set; } = new List<Diem>();
}
