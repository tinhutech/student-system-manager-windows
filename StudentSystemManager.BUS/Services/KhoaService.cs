using Microsoft.EntityFrameworkCore;
using StudentSystemManager.DAL;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.BUS.Services;

/// <summary>Nghiệp vụ khoa: lấy danh sách, tìm kiếm, thêm/sửa/xóa, đếm.</summary>
public class KhoaService
{
    private readonly QuanLySinhVienDbContext _context;

    public KhoaService(QuanLySinhVienDbContext context) => _context = context;

    public List<KhoaDto> LayTatCa() =>
        _context.Khoa.AsNoTracking()
                .OrderBy(k => k.MaKhoa)
                .Select(k => new KhoaDto(
                    k.MaKhoa,
                    k.TenKhoa,
                    k.TruongKhoa,
                    k.SoDienThoai,
                    k.Email,
                    k.DanhSachLop.Count,
                    k.DanhSachGiaoVien.Count,
                    k.DanhSachMonHoc.Count))
                .ToList();

    /// <summary>Tìm theo mã khoa, tên khoa hoặc trưởng khoa (bỏ dấu, không phân biệt hoa thường).</summary>
    public List<KhoaDto> TimKiem(string? tuKhoa) =>
        LayTatCa().Where(k => TextHelper.Chua(k.MaKhoa, tuKhoa)
                           || TextHelper.Chua(k.TenKhoa, tuKhoa)
                           || TextHelper.Chua(k.TruongKhoa, tuKhoa))
                  .ToList();

    public KhoaDto? LayTheoMa(string maKhoa) =>
        LayTatCa().FirstOrDefault(k => k.MaKhoa == maKhoa);

    public void Them(Khoa khoa)
    {
        KiemTraDuLieu.KiemTraKhoa(khoa);
        ChuanHoa(khoa);

        if (_context.Khoa.Any(k => k.MaKhoa == khoa.MaKhoa))
            throw new ValidationException($"Mã khoa \"{khoa.MaKhoa}\" đã tồn tại.");

        _context.Khoa.Add(khoa);
        _context.SaveChanges();
    }

    public void Sua(Khoa khoa)
    {
        KiemTraDuLieu.KiemTraKhoa(khoa);
        ChuanHoa(khoa);

        var hienTai = _context.Khoa.Find(khoa.MaKhoa)
            ?? throw new ValidationException($"Không tìm thấy khoa có mã \"{khoa.MaKhoa}\".");

        hienTai.TenKhoa = khoa.TenKhoa;
        hienTai.TruongKhoa = khoa.TruongKhoa;
        hienTai.SoDienThoai = khoa.SoDienThoai;
        hienTai.Email = khoa.Email;
        _context.SaveChanges();
    }

    public void Xoa(string maKhoa)
    {
        var khoa = _context.Khoa.Find(maKhoa)
            ?? throw new ValidationException($"Không tìm thấy khoa có mã \"{maKhoa}\".");

        var soLop = _context.Lop.Count(l => l.MaKhoa == maKhoa);
        var soGiaoVien = _context.GiaoVien.Count(g => g.MaKhoa == maKhoa);
        var soMonHoc = _context.MonHoc.Count(m => m.MaKhoa == maKhoa);
        if (soLop > 0 || soGiaoVien > 0 || soMonHoc > 0)
            throw new ValidationException(
                $"Không thể xóa khoa \"{khoa.TenKhoa}\" ({maKhoa}) vì khoa vẫn còn " +
                $"{soLop} lớp, {soGiaoVien} giáo viên và {soMonHoc} môn học. " +
                "Hãy chuyển hoặc xóa các dữ liệu thuộc khoa trước.");

        _context.Khoa.Remove(khoa);
        _context.SaveChanges();
    }

    public int Dem() => _context.Khoa.Count();

    private static void ChuanHoa(Khoa khoa)
    {
        khoa.MaKhoa = khoa.MaKhoa.Trim();
        khoa.TenKhoa = khoa.TenKhoa.Trim();
        khoa.TruongKhoa = khoa.TruongKhoa.Trim();
        khoa.SoDienThoai = khoa.SoDienThoai.Trim();
        khoa.Email = khoa.Email.Trim();
    }
}
