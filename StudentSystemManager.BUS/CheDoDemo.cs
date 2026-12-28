namespace StudentSystemManager.BUS;

/// <summary>
/// Chế độ demo dùng khi chụp ảnh và quay video thao tác tự động.
/// Chỉ bật khi biến môi trường STUDENT_SYSTEM_DEMO có giá trị "1";
/// chạy bình thường chương trình vẫn hiện hộp thoại như cũ.
/// </summary>
public static class CheDoDemo
{
    public const string BienMoiTruong = "STUDENT_SYSTEM_DEMO";
    public const string BienThuMucXuat = "STUDENT_SYSTEM_DEMO_OUTPUT";

    /// <summary>Đang chạy ở chế độ demo chụp/quay hay không.</summary>
    public static bool Bat =>
        string.Equals(
            Environment.GetEnvironmentVariable(BienMoiTruong)?.Trim(),
            "1",
            StringComparison.Ordinal);

    /// <summary>
    /// Thư mục nhận file báo cáo xuất trong chế độ demo.
    /// Script chụp/quay đặt STUDENT_SYSTEM_DEMO_OUTPUT trỏ vào thư mục
    /// artifact; không đặt thì dùng thư mục ket-qua cạnh thư mục làm việc.
    /// </summary>
    public static string ThuMucXuat
    {
        get
        {
            var thuMuc = Environment.GetEnvironmentVariable(BienThuMucXuat)?.Trim();
            return string.IsNullOrWhiteSpace(thuMuc)
                ? Path.Combine(Directory.GetCurrentDirectory(), "ket-qua")
                : Path.GetFullPath(thuMuc);
        }
    }

    /// <summary>Đường dẫn file báo cáo xuất thẳng trong chế độ demo.</summary>
    public static string DuongDanXuatBaoCao(bool pdf) =>
        Path.Combine(ThuMucXuat, pdf ? "bao-cao.pdf" : "bao-cao.xlsx");

    /// <summary>
    /// Ghi lại thông báo lẽ ra hiện hộp thoại vào file log trong thư mục
    /// artifact để xem lại sau khi quay, thay vì chặn màn hình chờ bấm OK.
    /// </summary>
    public static void GhiLog(string noiDung)
    {
        if (!Bat)
            return;

        try
        {
            Directory.CreateDirectory(ThuMucXuat);
            File.AppendAllText(
                Path.Combine(ThuMucXuat, "demo-thong-bao.log"),
                $"[{DateTime.Now:HH:mm:ss}] {noiDung}{Environment.NewLine}");
        }
        catch
        {
            // Ghi log chỉ để hỗ trợ chụp/quay, lỗi ghi log không được
            // làm gián đoạn thao tác đang quay.
        }
    }
}
