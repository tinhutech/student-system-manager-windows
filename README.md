# Quản lý sinh viên (Windows Forms)

Phần mềm Windows Forms (.NET 8, C#) quản lý **sinh viên, giáo viên, lớp, khoa,
môn học và điểm**, dữ liệu lưu trên **SQL Server** qua Entity Framework Core 8.
Kiến trúc 3 lớp GUI / BUS / DAL, có xuất báo cáo **PDF** (QuestPDF) và
**Excel** (ClosedXML).

## Chức năng

| Chức năng | Mô tả |
|---|---|
| Sinh Viên | Xem, tìm theo mã/họ tên (không cần gõ dấu), lọc theo lớp, thêm/sửa/xóa, làm mới |
| Giáo Viên | Xem, tìm kiếm, lọc theo khoa, thêm/sửa/xóa, làm mới |
| Lớp | Xem kèm sĩ số, tìm kiếm, thêm/sửa/xóa, làm mới |
| Khoa | Xem kèm số lớp/giáo viên/môn thuộc khoa, tìm kiếm, thêm/sửa/xóa, làm mới |
| Môn Học | Xem, tìm kiếm, lọc theo khoa, thêm/sửa/xóa, làm mới |
| Điểm | Lọc theo lớp/môn/học kỳ, tìm theo mã/tên sinh viên, thêm/sửa/xóa; điểm tổng kết = 0,4 × quá trình + 0,6 × cuối kỳ, xếp loại tự tính |
| Báo Cáo | Xem trước và xuất PDF/Excel: danh sách sinh viên (toàn bộ/theo lớp), danh sách lớp, danh sách giáo viên (toàn bộ/theo khoa), bảng điểm theo lớp/môn/học kỳ, thống kê xếp loại |
| Tìm nhanh | Ctrl+F tìm toàn cục sinh viên, giáo viên, lớp, môn học; chọn kết quả mở đúng tab |

Ràng buộc dữ liệu: không xóa lớp còn sinh viên; không xóa khoa còn lớp/giáo viên/môn học;
không xóa sinh viên/môn học còn điểm; một sinh viên chỉ có một dòng điểm cho một môn
trong một học kỳ; điểm từ 0 đến 10; mã sinh viên đúng 10 số; số điện thoại 10 số bắt đầu
bằng 0; khóa học dạng `YYYY-YYYY`.

Phím tắt: F1 Sinh Viên, F2 Giáo Viên, F3 Lớp, F4 Khoa, F5 Môn Học, F6 Điểm,
Ctrl+P Báo Cáo, Ctrl+F Tìm nhanh, Ctrl+R Làm mới dữ liệu.

## Yêu cầu

- Windows 10/11.
- Visual Studio 2022 (bản 17.8 trở lên) với workload **.NET desktop development**,
  hoặc .NET SDK 8.0.
- **SQL Server Express LocalDB** (cài kèm Visual Studio 2022: trong trình cài đặt,
  mục *Individual components* → *SQL Server Express LocalDB*), hoặc một máy chủ
  SQL Server / SQL Server Express bất kỳ.

Nếu máy chưa có LocalDB, tải SQL Server Express từ trang Microsoft:
<https://www.microsoft.com/en-us/sql-server/sql-server-downloads>
(chọn bản Express, khi cài nhớ bật tính năng LocalDB), hoặc cài bổ sung qua
Visual Studio Installer như mô tả ở trên.

## Cách chạy

### Cách 1: Visual Studio 2022

1. Mở file `StudentSystemManager.sln`.
2. Đặt `StudentSystemManager.GUI` làm Startup Project (mặc định đã đặt).
3. Bấm **F5** để chạy. Lần chạy đầu tiên, chương trình tự tạo cơ sở dữ liệu
   `QuanLySinhVien` trên LocalDB và nạp dữ liệu mẫu.

### Cách 2: file .bat

Bấm đúp `Chay-StudentSystemManager.bat` ở thư mục gốc. File này kiểm tra lệnh
`dotnet`, chuyển vào đúng thư mục rồi chạy `dotnet run --project StudentSystemManager.GUI`.
Nếu có lỗi, cửa sổ sẽ dừng lại để đọc thông báo.

### Cách 3: dòng lệnh

```powershell
dotnet run --project StudentSystemManager.GUI
```

## Cơ sở dữ liệu

Mặc định chương trình kết nối SQL Server Express LocalDB, cấu hình trong
`StudentSystemManager.GUI/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "QuanLySinhVien": "Server=(localdb)\\MSSQLLocalDB;Database=QuanLySinhVien;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Khi chạy lần đầu, chương trình tự tạo cơ sở dữ liệu và nạp dữ liệu mẫu
(4 khoa, 7 lớp, 25 sinh viên, 10 giáo viên, 10 môn học, 52 dòng điểm)
nếu các bảng còn trống.
Người dùng demo hiển thị trên giao diện: Quản trị viên (quantrivien@hutech.edu.vn). Email giáo viên và khoa trong dữ liệu mẫu dùng đuôi @hutech.edu.vn. Toàn bộ dữ liệu mẫu — gồm ngày sinh, địa chỉ, số điện
thoại, email — chỉ là dữ liệu minh họa cho việc học tập.

### Dùng SQL Server thật thay cho LocalDB

Sửa chuỗi kết nối trong `appsettings.json`, ví dụ máy chủ tên `.\SQLEXPRESS`
đăng nhập bằng tài khoản Windows:

```
Server=.\SQLEXPRESS;Database=QuanLySinhVien;Trusted_Connection=True;TrustServerCertificate=True
```

Hoặc đăng nhập bằng tài khoản SQL Server:

```
Server=ten-may-chu;Database=QuanLySinhVien;User Id=sa;Password=mat-khau;TrustServerCertificate=True
```

### Tạo cơ sở dữ liệu bằng script SQL

File `Database/QuanLySinhVien.sql` tạo cơ sở dữ liệu `QuanLySinhVien`, 6 bảng
(`Khoa`, `Lop`, `SinhVien`, `GiaoVien`, `MonHoc`, `Diem`) kèm khóa chính,
khóa ngoại, ràng buộc kiểm tra và dữ liệu mẫu khớp với chương trình.
Script chạy lại được an toàn: chỉ tạo khi chưa có, chỉ chèn khi khóa chưa tồn tại.

Chạy bằng SSMS: mở file, bấm **Execute**.
Chạy bằng sqlcmd:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -i Database\QuanLySinhVien.sql
```

Lưu ý: nếu đã chạy chương trình trước (cơ sở dữ liệu đã được tạo tự động) thì
không cần chạy script nữa. Muốn làm lại từ đầu, xóa cơ sở dữ liệu
`QuanLySinhVien` rồi chạy lại chương trình hoặc script.

## Cấu trúc thư mục

```
StudentSystemManager.sln
Chay-StudentSystemManager.bat        Chạy nhanh bằng một cú bấm đúp
Database/
  QuanLySinhVien.sql                 Script tạo CSDL + dữ liệu mẫu
StudentSystemManager.GUI/            Lớp giao diện (Windows Forms)
  Program.cs                         Khởi động, đọc appsettings.json, tạo CSDL
  FrmChinh.cs                        Form chính: menu, danh sách chức năng, thống kê
  ThongTinNguoiDung.cs               Tên và email người dùng hiển thị trên form chính
  FrmSinhVien.cs  FrmGiaoVien.cs     Các form quản lý từng chức năng
  FrmLop.cs       FrmKhoa.cs
  FrmMonHoc.cs    FrmDiem.cs
  FrmBaoCao.cs                       Xem trước, xuất PDF/Excel
  FrmTimKiemNhanh.cs                 Tìm nhanh toàn cục
  GiaoDien.cs                        Định dạng giao diện dùng chung
  appsettings.json                   Chuỗi kết nối SQL Server
StudentSystemManager.BUS/            Lớp nghiệp vụ
  Services/                          KhoaService, LopService, SinhVienService,
                                     GiaoVienService, MonHocService, DiemService,
                                     ReportService (PDF/Excel)
  KiemTraDuLieu.cs                   Kiểm tra dữ liệu nhập
  Dtos.cs                            Đối tượng hiển thị
StudentSystemManager.DAL/            Lớp truy cập dữ liệu
  Entities/                          Khoa, Lop, SinhVien, GiaoVien, MonHoc, Diem
  QuanLySinhVienDbContext.cs         EF Core DbContext (Fluent API)
  DbInitializer.cs                   Tạo CSDL và nạp dữ liệu mẫu
StudentSystemManager.Tests/          Kiểm thử xUnit (EF Core InMemory)
```

Quan hệ tham chiếu: GUI → BUS + DAL, BUS → DAL, Tests → BUS + DAL.

## Kiểm thử

```powershell
dotnet test StudentSystemManager.sln
```

Bộ kiểm thử gồm kiểm tra dữ liệu nhập, thêm/sửa/xóa/tìm kiếm/lọc cho cả 6 chức
năng, ràng buộc xóa, tính điểm tổng kết/xếp loại, trùng điểm và xuất báo cáo
PDF/Excel (mở lại file để đọc kiểm tra).

## Hình ảnh giao diện

### Sinh Viên
![Quản lý Sinh Viên](screenshots/01-sinh-vien.png)

### Giáo Viên
![Quản lý Giáo Viên](screenshots/02-giao-vien.png)

### Lớp
![Quản lý Lớp](screenshots/03-lop.png)

### Khoa
![Quản lý Khoa](screenshots/04-khoa.png)

### Môn Học
![Quản lý Môn Học](screenshots/05-mon-hoc.png)

### Điểm
![Quản lý Điểm](screenshots/06-diem.png)

### Báo Cáo
![Báo cáo và xuất dữ liệu](screenshots/07-bao-cao.png)
