using Microsoft.EntityFrameworkCore;
using StudentSystemManager.DAL;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.BUS.Services;

/// <summary>Nghiệp vụ giáo viên: lấy danh sách, tìm kiếm, lọc theo khoa, thêm/sửa/xóa, đếm.</summary>
public class GiaoVienService
{
    private readonly QuanLySinhVienDbContext _context;

    public GiaoVienService(QuanLySinhVienDbContext context) => _context = context;

    public List<GiaoVienDto> LayTatCa() =>
        _context.GiaoVien.AsNoTracking()
                .Include(g => g.Khoa)
                .OrderBy(g => g.MaGiaoVien)
                .Select(g => new GiaoVienDto(
                    g.MaGiaoVien,
                    g.HoTen,
                    g.MaKhoa,
                    g.Khoa != null ? g.Khoa.TenKhoa : string.Empty,
                    g.NgaySinh,
                    g.GioiTinh,
                    g.DiaChi,
                    g.SoDienThoai,
                    g.Email,
                    g.HocVi))
                .ToList();

    /// <summary>Tìm theo mã hoặc họ tên giáo viên (bỏ dấu, không phân biệt hoa thường).</summary>
    public List<GiaoVienDto> TimKiem(string? tuKhoa) =>
        LayTatCa().Where(g => TextHelper.Chua(g.MaGiaoVien, tuKhoa)
                           || TextHelper.Chua(g.HoTen, tuKhoa))
                  .ToList();

    /// <summary>Lọc giáo viên theo khoa; truyền null hoặc chuỗi rỗng để lấy tất cả.</summary>
    public List<GiaoVienDto> LocTheoKhoa(string? maKhoa)
    {
        if (string.IsNullOrWhiteSpace(maKhoa))
            return LayTatCa();
        return LayTatCa().Where(g => g.MaKhoa == maKhoa).ToList();
    }

    public List<GiaoVienDto> TimKiemVaLoc(string? tuKhoa, string? maKhoa) =>
        LocTheoKhoa(maKhoa).Where(g => TextHelper.Chua(g.MaGiaoVien, tuKhoa)
                                    || TextHelper.Chua(g.HoTen, tuKhoa))
                           .ToList();

    public GiaoVienDto? LayTheoMa(string maGiaoVien) =>
        LayTatCa().FirstOrDefault(g => g.MaGiaoVien == maGiaoVien);

    public void Them(GiaoVien giaoVien)
    {
        KiemTraDuLieu.KiemTraGiaoVien(giaoVien);
        ChuanHoa(giaoVien);

        if (_context.GiaoVien.Any(g => g.MaGiaoVien == giaoVien.MaGiaoVien))
            throw new ValidationException($"Mã giáo viên \"{giaoVien.MaGiaoVien}\" đã tồn tại.");

        KiemTraKhoaTonTai(giaoVien.MaKhoa);

        _context.GiaoVien.Add(giaoVien);
        _context.SaveChanges();
    }

    public void Sua(GiaoVien giaoVien)
    {
        KiemTraDuLieu.KiemTraGiaoVien(giaoVien);
        ChuanHoa(giaoVien);

        var hienTai = _context.GiaoVien.Find(giaoVien.MaGiaoVien)
            ?? throw new ValidationException(
                $"Không tìm thấy giáo viên có mã \"{giaoVien.MaGiaoVien}\".");

        KiemTraKhoaTonTai(giaoVien.MaKhoa);

        hienTai.HoTen = giaoVien.HoTen;
        hienTai.MaKhoa = giaoVien.MaKhoa;
        hienTai.NgaySinh = giaoVien.NgaySinh.Date;
        hienTai.GioiTinh = giaoVien.GioiTinh;
        hienTai.DiaChi = giaoVien.DiaChi;
        hienTai.SoDienThoai = giaoVien.SoDienThoai;
        hienTai.Email = giaoVien.Email;
        hienTai.HocVi = giaoVien.HocVi;
        _context.SaveChanges();
    }

    public void Xoa(string maGiaoVien)
    {
        var giaoVien = _context.GiaoVien.Find(maGiaoVien)
            ?? throw new ValidationException(
                $"Không tìm thấy giáo viên có mã \"{maGiaoVien}\".");

        _context.GiaoVien.Remove(giaoVien);
        _context.SaveChanges();
    }

    public int Dem() => _context.GiaoVien.Count();

    private void KiemTraKhoaTonTai(string maKhoa)
    {
        if (!_context.Khoa.Any(k => k.MaKhoa == maKhoa))
            throw new ValidationException($"Khoa có mã \"{maKhoa}\" không tồn tại.");
    }

    private static void ChuanHoa(GiaoVien gv)
    {
        gv.MaGiaoVien = gv.MaGiaoVien.Trim();
        gv.HoTen = gv.HoTen.Trim();
        gv.MaKhoa = gv.MaKhoa.Trim();
        gv.NgaySinh = gv.NgaySinh.Date;
        gv.GioiTinh = gv.GioiTinh.Trim();
        gv.DiaChi = gv.DiaChi.Trim();
        gv.SoDienThoai = gv.SoDienThoai.Trim();
        gv.Email = gv.Email.Trim();
        gv.HocVi = gv.HocVi.Trim();
    }
}
