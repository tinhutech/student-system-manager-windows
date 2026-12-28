using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using StudentSystemManager.BUS;
using StudentSystemManager.DAL;

namespace StudentSystemManager.GUI;

/// <summary>
/// Điểm khởi động: đọc chuỗi kết nối từ appsettings.json, tạo cơ sở dữ liệu
/// và dữ liệu mẫu lần đầu (SQL Server Express LocalDB), rồi mở form chính.
/// </summary>
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var chuoiKetNoi = DocChuoiKetNoi();
        var options = new DbContextOptionsBuilder<QuanLySinhVienDbContext>()
            .UseSqlServer(chuoiKetNoi)
            .Options;

        QuanLySinhVienDbContext TaoContext() => new(options);

        try
        {
            using var context = TaoContext();
            DbInitializer.Initialize(context);
        }
        catch (Exception ex)
        {
            if (CheDoDemo.Bat)
            {
                CheDoDemo.GhiLog(
                    "Không kết nối được tới cơ sở dữ liệu SQL Server: " +
                    (ex.InnerException?.Message ?? ex.Message));
                return;
            }
            MessageBox.Show(
                "Không kết nối được tới cơ sở dữ liệu SQL Server.\n\n" +
                "Cách khắc phục:\n" +
                "1. Cài SQL Server Express LocalDB (kèm trong Visual Studio 2022, " +
                "mục \"SQL Server Express LocalDB\" khi cài đặt), hoặc tải SQL Server Express " +
                "từ trang Microsoft.\n" +
                "2. Nếu máy đã có SQL Server thật, mở file appsettings.json cạnh chương trình " +
                "và sửa chuỗi kết nối \"QuanLySinhVien\" cho đúng tên máy chủ của bạn.\n" +
                "3. Mở lại chương trình, cơ sở dữ liệu QuanLySinhVien và dữ liệu mẫu " +
                "sẽ được tạo tự động.\n\n" +
                "Chi tiết lỗi: " + (ex.InnerException?.Message ?? ex.Message),
                "Lỗi kết nối cơ sở dữ liệu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        Application.Run(new FrmChinh(TaoContext));
    }

    private static string DocChuoiKetNoi()
    {
        const string macDinh =
            @"Server=(localdb)\MSSQLLocalDB;Database=QuanLySinhVien;" +
            "Trusted_Connection=True;TrustServerCertificate=True";

        try
        {
            var cauHinh = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
                .Build();

            var chuoi = cauHinh.GetConnectionString("QuanLySinhVien");
            return string.IsNullOrWhiteSpace(chuoi) ? macDinh : chuoi;
        }
        catch (Exception ex)
        {
            if (CheDoDemo.Bat)
            {
                CheDoDemo.GhiLog(
                    "File appsettings.json bị lỗi, dùng chuỗi kết nối mặc định: " +
                    ex.Message);
                return macDinh;
            }
            MessageBox.Show(
                "File appsettings.json bị lỗi nên chương trình dùng chuỗi kết nối mặc định.\n\n" +
                $"Chi tiết lỗi: {ex.Message}",
                "Lỗi file cấu hình", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return macDinh;
        }
    }
}
