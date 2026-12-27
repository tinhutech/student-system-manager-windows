namespace StudentSystemManager.BUS;

/// <summary>Dữ liệu sinh viên để hiển thị trên lưới và xuất báo cáo (kèm tên lớp).</summary>
public record SinhVienDto(
    string MaSinhVien,
    string HoTen,
    string MaLop,
    string TenLop,
    string HeDaoTao,
    DateTime NgaySinh,
    string DiaChi,
    string GioiTinh,
    string SoDienThoai);

/// <summary>Dữ liệu lớp để hiển thị (kèm tên khoa và sĩ số).</summary>
public record LopDto(
    string MaLop,
    string TenLop,
    string MaKhoa,
    string TenKhoa,
    string KhoaHoc,
    int SoSinhVien)
{
    /// <summary>Chuỗi hiển thị trong ComboBox, ví dụ "24CNTT01 - Công nghệ thông tin 1".</summary>
    public string HienThi => $"{MaLop} - {TenLop}";
}

/// <summary>Dữ liệu khoa để hiển thị (kèm số lớp, giáo viên, môn học thuộc khoa).</summary>
public record KhoaDto(
    string MaKhoa,
    string TenKhoa,
    string TruongKhoa,
    string SoDienThoai,
    string Email,
    int SoLop,
    int SoGiaoVien,
    int SoMonHoc)
{
    public string HienThi => $"{MaKhoa} - {TenKhoa}";
}

/// <summary>Dữ liệu giáo viên để hiển thị (kèm tên khoa).</summary>
public record GiaoVienDto(
    string MaGiaoVien,
    string HoTen,
    string MaKhoa,
    string TenKhoa,
    DateTime NgaySinh,
    string GioiTinh,
    string DiaChi,
    string SoDienThoai,
    string Email,
    string HocVi);

/// <summary>Dữ liệu môn học để hiển thị (kèm tên khoa phụ trách).</summary>
public record MonHocDto(
    string MaMonHoc,
    string TenMonHoc,
    int SoTinChi,
    int SoTiet,
    int HocKy,
    string MaKhoa,
    string TenKhoa)
{
    public string HienThi => $"{MaMonHoc} - {TenMonHoc}";
}

/// <summary>Dữ liệu điểm để hiển thị (kèm họ tên, lớp của sinh viên và tên môn).</summary>
public record DiemDto(
    int Id,
    string MaSinhVien,
    string HoTen,
    string MaLop,
    string MaMonHoc,
    string TenMonHoc,
    int HocKy,
    decimal DiemQuaTrinh,
    decimal DiemCuoiKy,
    decimal DiemTongKet,
    string XepLoai,
    string? GhiChu);

/// <summary>Một dòng thống kê xếp loại: tên xếp loại và số lượng dòng điểm.</summary>
public record ThongKeXepLoaiDto(string XepLoai, int SoLuong)
{
    /// <summary>Tỉ lệ phần trăm, giao diện/báo cáo tự gán sau khi có tổng số.</summary>
    public double TiLe { get; init; }
}

/// <summary>Số liệu thống kê trên màn hình chính.</summary>
public record ThongKeDto(
    int TongSinhVien,
    int TongLop,
    int TongKhoa,
    int TongGiaoVien,
    int TongMonHoc);

/// <summary>Kết quả xuất báo cáo: đường dẫn file và số dòng dữ liệu đã xuất.</summary>
public record KetQuaBaoCao(string DuongDan, int SoDong);
