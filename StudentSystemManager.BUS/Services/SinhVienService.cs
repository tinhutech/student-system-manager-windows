using Microsoft.EntityFrameworkCore;
using StudentSystemManager.DAL;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.BUS.Services;

/// <summary>
/// Nghiệp vụ sinh viên: lấy danh sách, tìm kiếm, lọc theo lớp,
/// thêm/sửa/xóa và thống kê tổng số sinh viên/lớp/khoa.
/// </summary>
public class SinhVienService
{
    private readonly QuanLySinhVienDbContext _context;

    public SinhVienService(QuanLySinhVienDbContext context) => _context = context;

    public List<SinhVienDto> LayTatCa() =>
        _context.SinhVien.AsNoTracking()
                .Include(s => s.Lop)
                .OrderBy(s => s.MaSinhVien)
                .Select(s => new SinhVienDto(
                    s.MaSinhVien,
                    s.HoTen,
                    s.MaLop,
                    s.Lop != null ? s.Lop.TenLop : string.Empty,
                    s.HeDaoTao,
                    s.NgaySinh,
                    s.DiaChi,
                    s.GioiTinh,
                    s.SoDienThoai))
                .ToList();

    /// <summary>Tìm theo mã sinh viên hoặc họ tên (bỏ dấu, không phân biệt hoa thường).</summary>
    public List<SinhVienDto> TimKiem(string? tuKhoa) =>
        LayTatCa().Where(s => TextHelper.Chua(s.MaSinhVien, tuKhoa)
                           || TextHelper.Chua(s.HoTen, tuKhoa))
                  .ToList();

    /// <summary>Lọc sinh viên theo lớp; truyền null hoặc chuỗi rỗng để lấy tất cả.</summary>
    public List<SinhVienDto> LocTheoLop(string? maLop)
    {
        if (string.IsNullOrWhiteSpace(maLop))
            return LayTatCa();
        return LayTatCa().Where(s => s.MaLop == maLop).ToList();
    }

    /// <summary>Tìm kiếm kết hợp lọc theo lớp, dùng cho màn hình sinh viên.</summary>
    public List<SinhVienDto> TimKiemVaLoc(string? tuKhoa, string? maLop) =>
        LocTheoLop(maLop).Where(s => TextHelper.Chua(s.MaSinhVien, tuKhoa)
                                  || TextHelper.Chua(s.HoTen, tuKhoa))
                         .ToList();

    public SinhVienDto? LayTheoMa(string maSinhVien) =>
        LayTatCa().FirstOrDefault(s => s.MaSinhVien == maSinhVien);

    public void Them(SinhVien sinhVien)
    {
        KiemTraDuLieu.KiemTraSinhVien(sinhVien);
        ChuanHoa(sinhVien);

        if (_context.SinhVien.Any(s => s.MaSinhVien == sinhVien.MaSinhVien))
            throw new ValidationException($"Mã sinh viên \"{sinhVien.MaSinhVien}\" đã tồn tại.");

        KiemTraLopTonTai(sinhVien.MaLop);

        _context.SinhVien.Add(sinhVien);
        _context.SaveChanges();
    }

    public void Sua(SinhVien sinhVien)
    {
        KiemTraDuLieu.KiemTraSinhVien(sinhVien);
        ChuanHoa(sinhVien);

        var hienTai = _context.SinhVien.Find(sinhVien.MaSinhVien)
            ?? throw new ValidationException(
                $"Không tìm thấy sinh viên có mã \"{sinhVien.MaSinhVien}\".");

        KiemTraLopTonTai(sinhVien.MaLop);

        hienTai.HoTen = sinhVien.HoTen;
        hienTai.MaLop = sinhVien.MaLop;
        hienTai.HeDaoTao = sinhVien.HeDaoTao;
        hienTai.NgaySinh = sinhVien.NgaySinh.Date;
        hienTai.DiaChi = sinhVien.DiaChi;
        hienTai.GioiTinh = sinhVien.GioiTinh;
        hienTai.SoDienThoai = sinhVien.SoDienThoai;
        _context.SaveChanges();
    }

    public void Xoa(string maSinhVien)
    {
        var sinhVien = _context.SinhVien.Find(maSinhVien)
            ?? throw new ValidationException(
                $"Không tìm thấy sinh viên có mã \"{maSinhVien}\".");

        var soDiem = _context.Diem.Count(d => d.MaSinhVien == maSinhVien);
        if (soDiem > 0)
            throw new ValidationException(
                $"Không thể xóa sinh viên \"{sinhVien.HoTen}\" ({maSinhVien}) vì sinh viên vẫn còn " +
                $"{soDiem} dòng điểm. Hãy xóa điểm của sinh viên trước.");

        _context.SinhVien.Remove(sinhVien);
        _context.SaveChanges();
    }

    public int Dem() => _context.SinhVien.Count();

    /// <summary>Thống kê tổng số sinh viên, lớp, khoa, giáo viên, môn học cho màn hình chính.</summary>
    public ThongKeDto LayThongKe() => new(
        _context.SinhVien.Count(),
        _context.Lop.Count(),
        _context.Khoa.Count(),
        _context.GiaoVien.Count(),
        _context.MonHoc.Count());

    private void KiemTraLopTonTai(string maLop)
    {
        if (!_context.Lop.Any(l => l.MaLop == maLop))
            throw new ValidationException($"Lớp có mã \"{maLop}\" không tồn tại.");
    }

    private static void ChuanHoa(SinhVien sv)
    {
        sv.MaSinhVien = sv.MaSinhVien.Trim();
        sv.HoTen = sv.HoTen.Trim();
        sv.MaLop = sv.MaLop.Trim();
        sv.HeDaoTao = sv.HeDaoTao.Trim();
        sv.NgaySinh = sv.NgaySinh.Date;
        sv.DiaChi = sv.DiaChi.Trim();
        sv.GioiTinh = sv.GioiTinh.Trim();
        sv.SoDienThoai = sv.SoDienThoai.Trim();
    }
}
