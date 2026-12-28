using StudentSystemManager.BUS;
using Xunit;

namespace StudentSystemManager.Tests;

/// <summary>
/// Kiểm tra chế độ demo chụp/quay: chỉ bật khi STUDENT_SYSTEM_DEMO=1,
/// đường dẫn xuất báo cáo nằm trong thư mục artifact được chỉ định.
/// </summary>
public class CheDoDemoTests : IDisposable
{
    private readonly string? _demoCu =
        Environment.GetEnvironmentVariable(CheDoDemo.BienMoiTruong);
    private readonly string? _thuMucCu =
        Environment.GetEnvironmentVariable(CheDoDemo.BienThuMucXuat);
    private readonly string _thuMucTam =
        Path.Combine(Path.GetTempPath(), "StudentSystemManagerTests", Guid.NewGuid().ToString());

    public void Dispose()
    {
        Environment.SetEnvironmentVariable(CheDoDemo.BienMoiTruong, _demoCu);
        Environment.SetEnvironmentVariable(CheDoDemo.BienThuMucXuat, _thuMucCu);
        if (Directory.Exists(_thuMucTam))
            Directory.Delete(_thuMucTam, recursive: true);
    }

    [Fact]
    public void CheDoDemo_ChiBatKhiBienMoiTruongBangMot()
    {
        Environment.SetEnvironmentVariable(CheDoDemo.BienMoiTruong, null);
        Assert.False(CheDoDemo.Bat);

        Environment.SetEnvironmentVariable(CheDoDemo.BienMoiTruong, "0");
        Assert.False(CheDoDemo.Bat);

        Environment.SetEnvironmentVariable(CheDoDemo.BienMoiTruong, "1");
        Assert.True(CheDoDemo.Bat);
    }

    [Fact]
    public void CheDoDemo_DuongDanXuatVaLogNamTrongThuMucArtifact()
    {
        Environment.SetEnvironmentVariable(CheDoDemo.BienMoiTruong, "1");
        Environment.SetEnvironmentVariable(CheDoDemo.BienThuMucXuat, _thuMucTam);

        Assert.Equal(Path.Combine(_thuMucTam, "bao-cao.pdf"),
            CheDoDemo.DuongDanXuatBaoCao(pdf: true));
        Assert.Equal(Path.Combine(_thuMucTam, "bao-cao.xlsx"),
            CheDoDemo.DuongDanXuatBaoCao(pdf: false));

        CheDoDemo.GhiLog("Đã thêm lớp thành công.");
        var log = File.ReadAllText(Path.Combine(_thuMucTam, "demo-thong-bao.log"));
        Assert.Contains("Đã thêm lớp thành công.", log);
    }
}
