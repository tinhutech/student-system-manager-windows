-- ============================================================
-- Cơ sở dữ liệu QuanLySinhVien - Student System Manager
-- Chạy bằng SSMS hoặc sqlcmd. Script chạy lại được an toàn:
-- chỉ tạo cơ sở dữ liệu/bảng khi chưa có, chỉ chèn dữ liệu
-- mẫu khi khóa chưa tồn tại (không trùng khóa).
-- Dữ liệu mẫu: 4 khoa, 7 lớp, 25 sinh viên,
-- 10 giáo viên, 10 môn học, 52 dòng điểm.
-- ============================================================

IF DB_ID(N'QuanLySinhVien') IS NULL
    CREATE DATABASE QuanLySinhVien;
GO

USE QuanLySinhVien;
GO

-- ------------------------- Bảng Khoa -------------------------
IF OBJECT_ID(N'dbo.Khoa', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Khoa (
        MaKhoa      NVARCHAR(20)  NOT NULL CONSTRAINT PK_Khoa PRIMARY KEY,
        TenKhoa     NVARCHAR(100) NOT NULL,
        TruongKhoa  NVARCHAR(100) NOT NULL,
        SoDienThoai NVARCHAR(10)  NOT NULL,
        Email       NVARCHAR(100) NOT NULL
    );
END
GO

-- ------------------------- Bảng Lop --------------------------
IF OBJECT_ID(N'dbo.Lop', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Lop (
        MaLop   NVARCHAR(20)  NOT NULL CONSTRAINT PK_Lop PRIMARY KEY,
        TenLop  NVARCHAR(100) NOT NULL,
        MaKhoa  NVARCHAR(20)  NOT NULL
            CONSTRAINT FK_Lop_Khoa REFERENCES dbo.Khoa (MaKhoa),
        KhoaHoc NVARCHAR(20)  NOT NULL
    );
END
GO

-- ----------------------- Bảng SinhVien -----------------------
IF OBJECT_ID(N'dbo.SinhVien', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SinhVien (
        MaSinhVien  NVARCHAR(10)  NOT NULL CONSTRAINT PK_SinhVien PRIMARY KEY,
        HoTen       NVARCHAR(100) NOT NULL,
        MaLop       NVARCHAR(20)  NOT NULL
            CONSTRAINT FK_SinhVien_Lop REFERENCES dbo.Lop (MaLop),
        HeDaoTao    NVARCHAR(50)  NOT NULL,
        NgaySinh    DATE          NOT NULL,
        DiaChi      NVARCHAR(200) NOT NULL,
        GioiTinh    NVARCHAR(10)  NOT NULL,
        SoDienThoai NVARCHAR(10)  NOT NULL
    );
    CREATE INDEX IX_SinhVien_HoTen ON dbo.SinhVien (HoTen);
END
GO

-- ----------------------- Bảng GiaoVien -----------------------
IF OBJECT_ID(N'dbo.GiaoVien', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GiaoVien (
        MaGiaoVien  NVARCHAR(20)  NOT NULL CONSTRAINT PK_GiaoVien PRIMARY KEY,
        HoTen       NVARCHAR(100) NOT NULL,
        MaKhoa      NVARCHAR(20)  NOT NULL
            CONSTRAINT FK_GiaoVien_Khoa REFERENCES dbo.Khoa (MaKhoa),
        NgaySinh    DATE          NOT NULL,
        GioiTinh    NVARCHAR(10)  NOT NULL,
        DiaChi      NVARCHAR(200) NOT NULL,
        SoDienThoai NVARCHAR(10)  NOT NULL,
        Email       NVARCHAR(100) NOT NULL,
        HocVi       NVARCHAR(50)  NOT NULL
    );
    CREATE INDEX IX_GiaoVien_HoTen ON dbo.GiaoVien (HoTen);
END
GO

-- ------------------------ Bảng MonHoc ------------------------
IF OBJECT_ID(N'dbo.MonHoc', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MonHoc (
        MaMonHoc  NVARCHAR(20)  NOT NULL CONSTRAINT PK_MonHoc PRIMARY KEY,
        TenMonHoc NVARCHAR(100) NOT NULL,
        SoTinChi  INT           NOT NULL CONSTRAINT CK_MonHoc_SoTinChi CHECK (SoTinChi > 0),
        SoTiet    INT           NOT NULL CONSTRAINT CK_MonHoc_SoTiet CHECK (SoTiet > 0),
        HocKy     INT           NOT NULL CONSTRAINT CK_MonHoc_HocKy CHECK (HocKy >= 1),
        MaKhoa    NVARCHAR(20)  NOT NULL
            CONSTRAINT FK_MonHoc_Khoa REFERENCES dbo.Khoa (MaKhoa)
    );
END
GO

-- ------------------------- Bảng Diem -------------------------
IF OBJECT_ID(N'dbo.Diem', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Diem (
        Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Diem PRIMARY KEY,
        MaSinhVien   NVARCHAR(10) NOT NULL
            CONSTRAINT FK_Diem_SinhVien REFERENCES dbo.SinhVien (MaSinhVien),
        MaMonHoc     NVARCHAR(20) NOT NULL
            CONSTRAINT FK_Diem_MonHoc REFERENCES dbo.MonHoc (MaMonHoc),
        HocKy        INT          NOT NULL CONSTRAINT CK_Diem_HocKy CHECK (HocKy >= 1),
        DiemQuaTrinh DECIMAL(4,2) NOT NULL
            CONSTRAINT CK_Diem_DiemQuaTrinh CHECK (DiemQuaTrinh >= 0 AND DiemQuaTrinh <= 10),
        DiemCuoiKy   DECIMAL(4,2) NOT NULL
            CONSTRAINT CK_Diem_DiemCuoiKy CHECK (DiemCuoiKy >= 0 AND DiemCuoiKy <= 10),
        DiemTongKet  DECIMAL(4,2) NOT NULL
            CONSTRAINT CK_Diem_DiemTongKet CHECK (DiemTongKet >= 0 AND DiemTongKet <= 10),
        XepLoai      NVARCHAR(20) NOT NULL,
        GhiChu       NVARCHAR(200) NULL,
        CONSTRAINT UQ_Diem_SinhVien_MonHoc_HocKy
            UNIQUE (MaSinhVien, MaMonHoc, HocKy)
    );
END
GO

-- ===================== DỮ LIỆU MẪU ===========================
-- Chỉ chèn khi khóa chưa tồn tại để chạy lại không bị trùng.

-- Khoa: 4 dòng
INSERT INTO dbo.Khoa (MaKhoa, TenKhoa, TruongKhoa, SoDienThoai, Email)
SELECT v.* FROM (VALUES
    (N'CNTT', N'Công nghệ thông tin', N'Nguyễn Minh Tuấn', N'0901000001', N'khoa.cntt@truong.edu.vn'),
    (N'QTKD', N'Quản trị kinh doanh', N'Trần Thu Hiền', N'0901000002', N'khoa.qtkd@truong.edu.vn'),
    (N'NNA', N'Ngôn ngữ Anh', N'Lê Phương Anh', N'0901000003', N'khoa.nna@truong.edu.vn'),
    (N'KTXD', N'Kỹ thuật xây dựng', N'Phạm Văn Hùng', N'0901000004', N'khoa.ktxd@truong.edu.vn')
) AS v (MaKhoa, TenKhoa, TruongKhoa, SoDienThoai, Email)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Khoa t WHERE t.MaKhoa = v.MaKhoa);
GO

-- Lop: 7 dòng
INSERT INTO dbo.Lop (MaLop, TenLop, MaKhoa, KhoaHoc)
SELECT v.* FROM (VALUES
    (N'24CNTT01', N'Công nghệ thông tin 1', N'CNTT', N'2024-2028'),
    (N'24CNTT02', N'Công nghệ thông tin 2', N'CNTT', N'2024-2028'),
    (N'23CNTT01', N'Công nghệ thông tin 1', N'CNTT', N'2023-2027'),
    (N'24QTKD01', N'Quản trị kinh doanh 1', N'QTKD', N'2024-2028'),
    (N'24NNA01', N'Ngôn ngữ Anh 1', N'NNA', N'2024-2028'),
    (N'23KTXD01', N'Kỹ thuật xây dựng 1', N'KTXD', N'2023-2027'),
    (N'24CNTT03', N'Công nghệ thông tin 3', N'CNTT', N'2024-2028')
) AS v (MaLop, TenLop, MaKhoa, KhoaHoc)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Lop t WHERE t.MaLop = v.MaLop);
GO

-- SinhVien: 25 dòng
INSERT INTO dbo.SinhVien (MaSinhVien, HoTen, MaLop, HeDaoTao, NgaySinh, DiaChi, GioiTinh, SoDienThoai)
SELECT v.* FROM (VALUES
    (N'2410100001', N'Nguyễn Văn An', N'24CNTT01', N'Chính quy', '2006-03-15', N'Quận 1, TP.HCM', N'Nam', N'0901234501'),
    (N'2410100002', N'Trần Thị Bình', N'24CNTT01', N'Chính quy', '2006-07-22', N'Quận 3, TP.HCM', N'Nữ', N'0901234502'),
    (N'2410100003', N'Lê Hoàng Cường', N'24CNTT01', N'Chính quy', '2005-11-05', N'Bình Thạnh, TP.HCM', N'Nam', N'0901234503'),
    (N'2410100004', N'Phạm Thu Dung', N'24CNTT01', N'Chính quy', '2006-01-18', N'Gò Vấp, TP.HCM', N'Nữ', N'0901234504'),
    (N'2410100005', N'Võ Minh Đức', N'24CNTT01', N'Chính quy', '2005-09-30', N'Tân Bình, TP.HCM', N'Nam', N'0901234505'),
    (N'2410100006', N'Đặng Ngọc Hà', N'24CNTT01', N'Chính quy', '2006-04-12', N'Phú Nhuận, TP.HCM', N'Nữ', N'0901234506'),
    (N'2410100007', N'Bùi Quốc Huy', N'24CNTT01', N'Chính quy', '2005-12-25', N'Quận 7, TP.HCM', N'Nam', N'0901234507'),
    (N'2410100008', N'Hồ Thanh Lan', N'24CNTT01', N'Chính quy', '2006-06-08', N'TP. Thủ Đức, TP.HCM', N'Nữ', N'0901234508'),
    (N'2410100101', N'Ngô Văn Khánh', N'24CNTT02', N'Chính quy', '2006-02-14', N'Quận 10, TP.HCM', N'Nam', N'0912345601'),
    (N'2410100102', N'Dương Thị Mai', N'24CNTT02', N'Chính quy', '2006-08-27', N'Quận 5, TP.HCM', N'Nữ', N'0912345602'),
    (N'2410100103', N'Lý Tuấn Nam', N'24CNTT02', N'Liên thông', '2005-10-03', N'Bình Tân, TP.HCM', N'Nam', N'0912345603'),
    (N'2410100104', N'Trịnh Phương Linh', N'24CNTT02', N'Chính quy', '2006-05-19', N'Tân Phú, TP.HCM', N'Nữ', N'0912345604'),
    (N'2310100001', N'Phan Văn Phúc', N'23CNTT01', N'Chính quy', '2005-01-11', N'Quận 12, TP.HCM', N'Nam', N'0923456701'),
    (N'2310100002', N'Vũ Thị Quỳnh', N'23CNTT01', N'Chính quy', '2005-03-23', N'Hóc Môn, TP.HCM', N'Nữ', N'0923456702'),
    (N'2310100003', N'Đỗ Minh Sơn', N'23CNTT01', N'Vừa học vừa làm', '2004-07-16', N'Củ Chi, TP.HCM', N'Nam', N'0923456703'),
    (N'2310100004', N'Huỳnh Ngọc Trâm', N'23CNTT01', N'Chính quy', '2005-09-29', N'Bình Chánh, TP.HCM', N'Nữ', N'0923456704'),
    (N'2410200001', N'Nguyễn Thị Uyên', N'24QTKD01', N'Chính quy', '2006-04-07', N'Quận 4, TP.HCM', N'Nữ', N'0934567801'),
    (N'2410200002', N'Trần Quốc Việt', N'24QTKD01', N'Liên thông', '2005-11-20', N'Quận 8, TP.HCM', N'Nam', N'0934567802'),
    (N'2410200003', N'Lê Thị Xuân', N'24QTKD01', N'Chính quy', '2006-06-13', N'Nhà Bè, TP.HCM', N'Nữ', N'0934567803'),
    (N'2410300001', N'Phạm Ngọc Yến', N'24NNA01', N'Chính quy', '2006-02-26', N'TP. Thủ Đức, TP.HCM', N'Nữ', N'0945678901'),
    (N'2410300002', N'Võ Hoàng Anh', N'24NNA01', N'Chính quy', '2005-08-09', N'Biên Hòa, Đồng Nai', N'Nam', N'0945678902'),
    (N'2410300003', N'Đặng Thu Hằng', N'24NNA01', N'Vừa học vừa làm', '2006-10-31', N'Thủ Dầu Một, Bình Dương', N'Nữ', N'0945678903'),
    (N'2310400001', N'Bùi Văn Khoa', N'23KTXD01', N'Chính quy', '2004-05-17', N'Tân An, Long An', N'Nam', N'0956789001'),
    (N'2310400002', N'Hồ Thị Lam', N'23KTXD01', N'Liên thông', '2005-12-04', N'Mỹ Tho, Tiền Giang', N'Nữ', N'0956789002'),
    (N'2410100025', N'Nguyễn Văn Mẫu', N'24CNTT03', N'Chính quy', '2006-06-15', N'TP. Hồ Chí Minh', N'Nam', N'0900000000')
) AS v (MaSinhVien, HoTen, MaLop, HeDaoTao, NgaySinh, DiaChi, GioiTinh, SoDienThoai)
WHERE NOT EXISTS (SELECT 1 FROM dbo.SinhVien t WHERE t.MaSinhVien = v.MaSinhVien);
GO

-- GiaoVien: 10 dòng
INSERT INTO dbo.GiaoVien (MaGiaoVien, HoTen, MaKhoa, NgaySinh, GioiTinh, DiaChi, SoDienThoai, Email, HocVi)
SELECT v.* FROM (VALUES
    (N'GV001', N'Nguyễn Minh Tuấn', N'CNTT', '1980-05-12', N'Nam', N'Quận 1, TP.HCM', N'0902111001', N'gv001@truong.edu.vn', N'Tiến sĩ'),
    (N'GV002', N'Trần Khánh Linh', N'CNTT', '1988-09-03', N'Nữ', N'Quận 3, TP.HCM', N'0902111002', N'gv002@truong.edu.vn', N'Thạc sĩ'),
    (N'GV003', N'Lê Văn Đức', N'CNTT', '1985-02-20', N'Nam', N'Bình Thạnh, TP.HCM', N'0902111003', N'gv003@truong.edu.vn', N'Thạc sĩ'),
    (N'GV004', N'Phạm Thu Trang', N'CNTT', '1990-11-15', N'Nữ', N'Gò Vấp, TP.HCM', N'0902111004', N'gv004@truong.edu.vn', N'Thạc sĩ'),
    (N'GV005', N'Trần Thu Hiền', N'QTKD', '1982-07-08', N'Nữ', N'Quận 5, TP.HCM', N'0902111005', N'gv005@truong.edu.vn', N'Tiến sĩ'),
    (N'GV006', N'Ngô Quốc Bảo', N'QTKD', '1987-04-25', N'Nam', N'Quận 10, TP.HCM', N'0902111006', N'gv006@truong.edu.vn', N'Thạc sĩ'),
    (N'GV007', N'Lê Phương Anh', N'NNA', '1984-12-01', N'Nữ', N'Phú Nhuận, TP.HCM', N'0902111007', N'gv007@truong.edu.vn', N'Tiến sĩ'),
    (N'GV008', N'Đỗ Thanh Tùng', N'NNA', '1991-06-18', N'Nam', N'Tân Bình, TP.HCM', N'0902111008', N'gv008@truong.edu.vn', N'Thạc sĩ'),
    (N'GV009', N'Phạm Văn Hùng', N'KTXD', '1978-03-30', N'Nam', N'Quận 7, TP.HCM', N'0902111009', N'gv009@truong.edu.vn', N'Tiến sĩ'),
    (N'GV010', N'Vũ Ngọc Mai', N'KTXD', '1989-10-09', N'Nữ', N'TP. Thủ Đức, TP.HCM', N'0902111010', N'gv010@truong.edu.vn', N'Thạc sĩ')
) AS v (MaGiaoVien, HoTen, MaKhoa, NgaySinh, GioiTinh, DiaChi, SoDienThoai, Email, HocVi)
WHERE NOT EXISTS (SELECT 1 FROM dbo.GiaoVien t WHERE t.MaGiaoVien = v.MaGiaoVien);
GO

-- MonHoc: 10 dòng
INSERT INTO dbo.MonHoc (MaMonHoc, TenMonHoc, SoTinChi, SoTiet, HocKy, MaKhoa)
SELECT v.* FROM (VALUES
    (N'MH001', N'Lập trình C#', 3, 45, 1, N'CNTT'),
    (N'MH002', N'Cơ sở dữ liệu', 3, 45, 2, N'CNTT'),
    (N'MH003', N'Lập trình Web', 3, 45, 3, N'CNTT'),
    (N'MH004', N'Mạng máy tính', 2, 30, 4, N'CNTT'),
    (N'MH005', N'Quản trị học', 3, 45, 1, N'QTKD'),
    (N'MH006', N'Marketing căn bản', 2, 30, 2, N'QTKD'),
    (N'MH007', N'Tiếng Anh 1', 3, 45, 1, N'NNA'),
    (N'MH008', N'Kỹ năng nghe nói', 2, 30, 2, N'NNA'),
    (N'MH009', N'Cơ học kết cấu', 3, 45, 1, N'KTXD'),
    (N'MH010', N'Vật liệu xây dựng', 2, 30, 2, N'KTXD')
) AS v (MaMonHoc, TenMonHoc, SoTinChi, SoTiet, HocKy, MaKhoa)
WHERE NOT EXISTS (SELECT 1 FROM dbo.MonHoc t WHERE t.MaMonHoc = v.MaMonHoc);
GO

-- Diem: 52 dòng (điểm tổng kết = 0,4 x quá trình + 0,6 x cuối kỳ)
INSERT INTO dbo.Diem (MaSinhVien, MaMonHoc, HocKy, DiemQuaTrinh, DiemCuoiKy, DiemTongKet, XepLoai, GhiChu)
SELECT v.* FROM (VALUES
    (N'2410100001', N'MH001', 1, 8.50, 8.00, 8.20, N'Giỏi', NULL),
    (N'2410100001', N'MH002', 2, 7.00, 7.50, 7.30, N'Khá', NULL),
    (N'2410100001', N'MH003', 3, 9.00, 8.50, 8.70, N'Giỏi', NULL),
    (N'2410100002', N'MH001', 1, 6.50, 7.00, 6.80, N'Khá', NULL),
    (N'2410100002', N'MH002', 2, 5.50, 6.00, 5.80, N'Trung bình', NULL),
    (N'2410100002', N'MH003', 3, 8.00, 9.00, 8.60, N'Giỏi', NULL),
    (N'2410100003', N'MH001', 1, 4.50, 5.00, 4.80, N'Yếu', NULL),
    (N'2410100003', N'MH002', 2, 7.50, 8.00, 7.80, N'Khá', NULL),
    (N'2410100003', N'MH003', 3, 9.50, 9.00, 9.20, N'Xuất sắc', NULL),
    (N'2410100004', N'MH001', 1, 6.00, 5.50, 5.70, N'Trung bình', NULL),
    (N'2410100004', N'MH002', 2, 8.50, 8.00, 8.20, N'Giỏi', NULL),
    (N'2410100004', N'MH003', 3, 7.00, 7.50, 7.30, N'Khá', NULL),
    (N'2410100005', N'MH001', 1, 9.00, 8.50, 8.70, N'Giỏi', NULL),
    (N'2410100005', N'MH002', 2, 6.50, 7.00, 6.80, N'Khá', NULL),
    (N'2410100005', N'MH003', 3, 5.50, 6.00, 5.80, N'Trung bình', NULL),
    (N'2410100006', N'MH001', 1, 8.00, 9.00, 8.60, N'Giỏi', NULL),
    (N'2410100006', N'MH002', 2, 4.50, 5.00, 4.80, N'Yếu', NULL),
    (N'2410100006', N'MH003', 3, 7.50, 8.00, 7.80, N'Khá', NULL),
    (N'2410100007', N'MH001', 1, 9.50, 9.00, 9.20, N'Xuất sắc', NULL),
    (N'2410100007', N'MH002', 2, 6.00, 5.50, 5.70, N'Trung bình', NULL),
    (N'2410100007', N'MH003', 3, 8.50, 8.00, 8.20, N'Giỏi', NULL),
    (N'2410100008', N'MH001', 1, 7.00, 7.50, 7.30, N'Khá', NULL),
    (N'2410100008', N'MH002', 2, 9.00, 8.50, 8.70, N'Giỏi', NULL),
    (N'2410100008', N'MH003', 3, 6.50, 7.00, 6.80, N'Khá', NULL),
    (N'2410100101', N'MH001', 1, 5.50, 6.00, 5.80, N'Trung bình', NULL),
    (N'2410100101', N'MH002', 2, 8.00, 9.00, 8.60, N'Giỏi', NULL),
    (N'2410100102', N'MH001', 1, 4.50, 5.00, 4.80, N'Yếu', NULL),
    (N'2410100102', N'MH002', 2, 7.50, 8.00, 7.80, N'Khá', NULL),
    (N'2410100103', N'MH001', 1, 9.50, 9.00, 9.20, N'Xuất sắc', NULL),
    (N'2410100103', N'MH002', 2, 6.00, 5.50, 5.70, N'Trung bình', NULL),
    (N'2410100104', N'MH001', 1, 8.50, 8.00, 8.20, N'Giỏi', NULL),
    (N'2410100104', N'MH002', 2, 7.00, 7.50, 7.30, N'Khá', NULL),
    (N'2410200001', N'MH005', 1, 9.00, 8.50, 8.70, N'Giỏi', NULL),
    (N'2410200001', N'MH006', 2, 6.50, 7.00, 6.80, N'Khá', NULL),
    (N'2410200002', N'MH005', 1, 5.50, 6.00, 5.80, N'Trung bình', NULL),
    (N'2410200002', N'MH006', 2, 8.00, 9.00, 8.60, N'Giỏi', NULL),
    (N'2410200003', N'MH005', 1, 4.50, 5.00, 4.80, N'Yếu', NULL),
    (N'2410200003', N'MH006', 2, 7.50, 8.00, 7.80, N'Khá', NULL),
    (N'2410300001', N'MH007', 1, 9.50, 9.00, 9.20, N'Xuất sắc', NULL),
    (N'2410300001', N'MH008', 2, 6.00, 5.50, 5.70, N'Trung bình', NULL),
    (N'2410300002', N'MH007', 1, 8.50, 8.00, 8.20, N'Giỏi', NULL),
    (N'2410300002', N'MH008', 2, 7.00, 7.50, 7.30, N'Khá', NULL),
    (N'2410300003', N'MH007', 1, 9.00, 8.50, 8.70, N'Giỏi', NULL),
    (N'2410300003', N'MH008', 2, 6.50, 7.00, 6.80, N'Khá', NULL),
    (N'2310400001', N'MH009', 1, 5.50, 6.00, 5.80, N'Trung bình', NULL),
    (N'2310400001', N'MH010', 2, 8.00, 9.00, 8.60, N'Giỏi', NULL),
    (N'2310400002', N'MH009', 1, 4.50, 5.00, 4.80, N'Yếu', NULL),
    (N'2310400002', N'MH010', 2, 7.50, 8.00, 7.80, N'Khá', NULL),
    (N'2410100025', N'MH001', 1, 9.00, 8.50, 8.70, N'Giỏi', NULL),
    (N'2410100025', N'MH002', 2, 8.50, 9.00, 8.80, N'Giỏi', NULL),
    (N'2410100025', N'MH003', 3, 9.50, 9.00, 9.20, N'Xuất sắc', NULL),
    (N'2410100025', N'MH004', 4, 8.00, 8.50, 8.30, N'Giỏi', NULL)
) AS v (MaSinhVien, MaMonHoc, HocKy, DiemQuaTrinh, DiemCuoiKy, DiemTongKet, XepLoai, GhiChu)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Diem t
                  WHERE t.MaSinhVien = v.MaSinhVien
                    AND t.MaMonHoc = v.MaMonHoc
                    AND t.HocKy = v.HocKy);
GO

-- Kiểm tra nhanh số dòng sau khi chạy:
-- SELECT (SELECT COUNT(*) FROM dbo.Khoa) AS Khoa,
--        (SELECT COUNT(*) FROM dbo.Lop) AS Lop,
--        (SELECT COUNT(*) FROM dbo.SinhVien) AS SinhVien,
--        (SELECT COUNT(*) FROM dbo.GiaoVien) AS GiaoVien,
--        (SELECT COUNT(*) FROM dbo.MonHoc) AS MonHoc,
--        (SELECT COUNT(*) FROM dbo.Diem) AS Diem;
