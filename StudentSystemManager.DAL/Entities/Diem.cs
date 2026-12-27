namespace StudentSystemManager.DAL.Entities;

/// <summary>
/// Điểm của một sinh viên ở một môn học trong một học kỳ.
/// Bộ ba (MaSinhVien, MaMonHoc, HocKy) là duy nhất.
/// Điểm tổng kết = 0,4 × quá trình + 0,6 × cuối kỳ, làm tròn 2 chữ số.
/// </summary>
public class Diem
{
    public int Id { get; set; }
    public string MaSinhVien { get; set; } = string.Empty;
    public string MaMonHoc { get; set; } = string.Empty;
    public int HocKy { get; set; }
    public decimal DiemQuaTrinh { get; set; }
    public decimal DiemCuoiKy { get; set; }
    public decimal DiemTongKet { get; set; }
    public string XepLoai { get; set; } = string.Empty;
    public string? GhiChu { get; set; }

    public SinhVien? SinhVien { get; set; }
    public MonHoc? MonHoc { get; set; }

    /// <summary>Tính điểm tổng kết theo trọng số 40% quá trình, 60% cuối kỳ.</summary>
    public static decimal TinhDiemTongKet(decimal diemQuaTrinh, decimal diemCuoiKy) =>
        Math.Round(0.4m * diemQuaTrinh + 0.6m * diemCuoiKy, 2);

    /// <summary>Xếp loại theo điểm tổng kết.</summary>
    public static string TinhXepLoai(decimal diemTongKet) => diemTongKet switch
    {
        >= 9m => "Xuất sắc",
        >= 8m => "Giỏi",
        >= 6.5m => "Khá",
        >= 5m => "Trung bình",
        _ => "Yếu",
    };

    /// <summary>Tính lại điểm tổng kết và xếp loại từ điểm quá trình/cuối kỳ hiện tại.</summary>
    public void TinhLai()
    {
        DiemTongKet = TinhDiemTongKet(DiemQuaTrinh, DiemCuoiKy);
        XepLoai = TinhXepLoai(DiemTongKet);
    }
}
