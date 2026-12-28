# 1. Tên dự án – Tên phần mềm

**Quản lý sinh viên (Student System Manager)**

Đồ án môn **Lập trình trên môi trường Windows**.

- Giảng viên hướng dẫn: THS. Võ Phạm Thành Luân
- Sinh viên thực hiện: Nguyễn Trọng Tín
- Mã số sinh viên: 2410060337
- Lớp: 24TXTHH1

## 2. Giới thiệu

Phần mềm quản lý sinh viên được xây dựng để hỗ trợ lưu trữ và tra cứu thông tin
sinh viên, giáo viên, lớp, khoa, môn học và điểm trong một chương trình chạy
trên Windows. Người dùng có thể xem danh sách, tìm kiếm, lọc dữ liệu,
thêm/sửa/xóa thông tin, nhập điểm, xem điểm tổng kết và xuất báo cáo.

Dữ liệu được lưu trong cơ sở dữ liệu SQL Server nên thông tin vẫn còn sau khi
đóng chương trình. Lần chạy đầu tiên, chương trình tự tạo cơ sở dữ liệu và nạp
dữ liệu mẫu để người dùng xem và thử các chức năng.

## 3. Công nghệ sử dụng

| Thành phần | Công nghệ |
|---|---|
| Ngôn ngữ lập trình | C# |
| Giao diện | .NET 8, Windows Forms |
| Truy cập dữ liệu | Entity Framework Core 8 |
| Cơ sở dữ liệu | SQL Server, mặc định dùng SQL Server Express LocalDB |
| Xuất báo cáo PDF | QuestPDF |
| Xuất báo cáo Excel | ClosedXML |
| Kiểm thử | xUnit |
| Kiến trúc | 3 lớp GUI / BUS / DAL |

Trong kiến trúc 3 lớp, GUI phụ trách giao diện, BUS xử lý nghiệp vụ và kiểm
tra dữ liệu, còn DAL làm việc với cơ sở dữ liệu.

## 4. Chức năng chính

| Chức năng | Mô tả |
|---|---|
| Sinh Viên | Xem, tìm theo mã hoặc họ tên, lọc theo lớp, thêm/sửa/xóa và làm mới dữ liệu |
| Giáo Viên | Xem, tìm kiếm, lọc theo khoa, thêm/sửa/xóa và làm mới dữ liệu |
| Lớp | Xem danh sách lớp kèm sĩ số, tìm kiếm, thêm/sửa/xóa và làm mới dữ liệu |
| Khoa | Xem khoa kèm số lớp, giáo viên và môn học thuộc khoa; tìm kiếm, thêm/sửa/xóa |
| Môn Học | Xem, tìm kiếm, lọc theo khoa, thêm/sửa/xóa và làm mới dữ liệu |
| Điểm | Lọc theo lớp, môn học và học kỳ; tìm theo mã hoặc tên sinh viên; thêm/sửa/xóa điểm |
| Báo Cáo | Xem trước và xuất PDF/Excel danh sách sinh viên, danh sách lớp, danh sách giáo viên, bảng điểm và thống kê xếp loại |
| Tìm nhanh | Tìm sinh viên, giáo viên, lớp và môn học; chọn kết quả để mở đúng màn hình |

Điểm tổng kết được tính tự động theo công thức:

```text
Điểm tổng kết = 0,4 × điểm quá trình + 0,6 × điểm cuối kỳ
```

Chương trình cũng tự xếp loại kết quả học tập và kiểm tra một số ràng buộc,
chẳng hạn không xóa lớp còn sinh viên, không xóa khoa còn dữ liệu liên quan,
không xóa sinh viên hoặc môn học còn điểm. Một sinh viên chỉ có một dòng điểm
cho một môn học trong một học kỳ.

Phím tắt chính:

- `F1` đến `F6`: mở Sinh Viên, Giáo Viên, Lớp, Khoa, Môn Học và Điểm.
- `Ctrl+P`: mở Báo Cáo.
- `Ctrl+F`: tìm nhanh.
- `Ctrl+R`: làm mới dữ liệu.

## 5. Cài đặt và chạy

### Yêu cầu

- Windows 10 hoặc Windows 11.
- Visual Studio 2022 với workload **.NET desktop development**, hoặc .NET SDK 8.
- SQL Server Express LocalDB hoặc một máy chủ SQL Server/SQL Server Express.

LocalDB thường được cài kèm Visual Studio. Nếu máy chưa có, có thể cài bổ sung
trong Visual Studio Installer tại mục *Individual components* →
*SQL Server Express LocalDB*, hoặc tải SQL Server Express từ trang Microsoft:
<https://www.microsoft.com/en-us/sql-server/sql-server-downloads>

### Cách 1: chạy bằng Visual Studio

1. Mở file `StudentSystemManager.sln`.
2. Đặt `StudentSystemManager.GUI` làm Startup Project.
3. Bấm **F5** để chạy chương trình.

### Cách 2: chạy bằng file .bat

Bấm đúp file `Chay-StudentSystemManager.bat` ở thư mục gốc của dự án.

### Cách 3: chạy bằng dòng lệnh

Mở PowerShell tại thư mục gốc của dự án và chạy:

```powershell
dotnet run --project StudentSystemManager.GUI
```

### Cơ sở dữ liệu và dữ liệu mẫu

Chuỗi kết nối nằm trong file `StudentSystemManager.GUI/appsettings.json`.
Mặc định chương trình kết nối LocalDB:

```json
{
  "ConnectionStrings": {
    "QuanLySinhVien": "Server=(localdb)\\MSSQLLocalDB;Database=QuanLySinhVien;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Khi chạy lần đầu, chương trình tự tạo cơ sở dữ liệu `QuanLySinhVien` và nạp
dữ liệu mẫu gồm 4 khoa, 7 lớp, 25 sinh viên, 10 giáo viên, 10 môn học và
52 dòng điểm.

Người dùng demo hiển thị trên giao diện là Quản trị viên
(quantrivien@hutech.edu.vn). Dữ liệu mẫu dùng sinh viên thay thế để minh họa
các chức năng. Email giáo viên và khoa dùng đuôi @hutech.edu.vn.

Nếu muốn dùng SQL Server thật, sửa chuỗi kết nối trong `appsettings.json`.
Ví dụ kết nối SQL Server Express bằng tài khoản Windows:

```text
Server=.\SQLEXPRESS;Database=QuanLySinhVien;Trusted_Connection=True;TrustServerCertificate=True
```

Ngoài cách tạo tự động, có thể tạo cơ sở dữ liệu bằng script
`Database/QuanLySinhVien.sql`. Mở file bằng SQL Server Management Studio rồi
bấm **Execute**, hoặc chạy bằng sqlcmd:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -i Database\QuanLySinhVien.sql
```

Script tạo 6 bảng `Khoa`, `Lop`, `SinhVien`, `GiaoVien`, `MonHoc` và `Diem`
cùng khóa chính, khóa ngoại, ràng buộc kiểm tra và dữ liệu mẫu.

### Kiểm thử

```powershell
dotnet test StudentSystemManager.sln
```

## 6. Cấu trúc dự án

```text
StudentSystemManager.sln
Chay-StudentSystemManager.bat        Chạy nhanh chương trình
README.md                            Giới thiệu và hướng dẫn sử dụng
Database/
  QuanLySinhVien.sql                 Script tạo cơ sở dữ liệu và dữ liệu mẫu
screenshots/                         Hình ảnh giao diện phần mềm
StudentSystemManager.GUI/            Lớp giao diện Windows Forms
  Program.cs                         Khởi động chương trình, đọc cấu hình
  FrmChinh.cs                        Form chính, menu và danh sách chức năng
  FrmSinhVien.cs                     Quản lý sinh viên
  FrmGiaoVien.cs                     Quản lý giáo viên
  FrmLop.cs                          Quản lý lớp
  FrmKhoa.cs                         Quản lý khoa
  FrmMonHoc.cs                       Quản lý môn học
  FrmDiem.cs                         Quản lý điểm
  FrmBaoCao.cs                       Xem trước và xuất báo cáo
  FrmTimKiemNhanh.cs                 Tìm kiếm nhanh
  GiaoDien.cs                        Định dạng giao diện dùng chung
  ThongTinNguoiDung.cs               Tên và email người dùng hiển thị
  appsettings.json                   Chuỗi kết nối SQL Server
StudentSystemManager.BUS/            Lớp nghiệp vụ
  Services/                          Xử lý nghiệp vụ từng chức năng
  KiemTraDuLieu.cs                   Kiểm tra dữ liệu nhập
  Dtos.cs                            Đối tượng hiển thị dữ liệu
  CheDoDemo.cs                       Chế độ demo khi quay màn hình
StudentSystemManager.DAL/            Lớp truy cập dữ liệu
  Entities/                          Các thực thể Khoa, Lop, SinhVien,
                                     GiaoVien, MonHoc và Diem
  QuanLySinhVienDbContext.cs         Entity Framework Core DbContext
  DbInitializer.cs                   Tạo cơ sở dữ liệu và nạp dữ liệu mẫu
StudentSystemManager.Tests/          Kiểm thử bằng xUnit
```

Quan hệ giữa các project: GUI tham chiếu BUS và DAL, BUS tham chiếu DAL,
project kiểm thử tham chiếu BUS và DAL.

## 7. Giao diện phần mềm

### Màn hình quản lý Sinh Viên

![Màn hình quản lý Sinh Viên](screenshots/01-sinh-vien.png)

### Màn hình quản lý Giáo Viên

![Màn hình quản lý Giáo Viên](screenshots/02-giao-vien.png)

### Màn hình quản lý Lớp

![Màn hình quản lý Lớp](screenshots/03-lop.png)

### Màn hình quản lý Khoa

![Màn hình quản lý Khoa](screenshots/04-khoa.png)

### Màn hình quản lý Môn Học

![Màn hình quản lý Môn Học](screenshots/05-mon-hoc.png)

### Màn hình quản lý Điểm

![Màn hình quản lý Điểm](screenshots/06-diem.png)

### Màn hình Báo Cáo

![Màn hình Báo Cáo và xuất dữ liệu](screenshots/07-bao-cao.png)

## 8. Kết luận

Phần mềm đã hoàn thành các chức năng quản lý sinh viên, giáo viên, lớp, khoa,
môn học và điểm; hỗ trợ tìm kiếm, lọc dữ liệu, tính điểm tổng kết, xếp loại
và xuất báo cáo PDF/Excel. Dữ liệu được lưu trên SQL Server và chương trình có
thể tự tạo cơ sở dữ liệu cùng dữ liệu mẫu trong lần chạy đầu tiên.

Hướng phát triển tiếp theo là bổ sung đăng nhập và phân quyền người dùng, sao lưu
và khôi phục dữ liệu, thêm biểu đồ thống kê kết quả học tập, đồng thời đóng gói
thành bộ cài để việc cài đặt trên máy khác thuận tiện hơn.
