using Microsoft.EntityFrameworkCore;
using StudentSystemManager.DAL;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.BUS.Services;

/// <summary>Nghiệp vụ môn học: lấy danh sách, tìm kiếm, lọc theo khoa, thêm/sửa/xóa, đếm.</summary>
public class MonHocService
{
    private readonly QuanLySinhVienDbContext _context;

    public MonHocService(QuanLySinhVienDbContext context) => _context = context;

    public List<MonHocDto> LayTatCa() =>
        _context.MonHoc.AsNoTracking()
                .Include(m => m.Khoa)
                .OrderBy(m => m.MaMonHoc)
                .Select(m => new MonHocDto(
                    m.MaMonHoc,
                    m.TenMonHoc,
                    m.SoTinChi,
                    m.SoTiet,
                    m.HocKy,
                    m.MaKhoa,
                    m.Khoa != null ? m.Khoa.TenKhoa : string.Empty))
                .ToList();

    /// <summary>Tìm theo mã hoặc tên môn học (bỏ dấu, không phân biệt hoa thường).</summary>
    public List<MonHocDto> TimKiem(string? tuKhoa) =>
        LayTatCa().Where(m => TextHelper.Chua(m.MaMonHoc, tuKhoa)
                           || TextHelper.Chua(m.TenMonHoc, tuKhoa))
                  .ToList();

    public List<MonHocDto> LocTheoKhoa(string? maKhoa)
    {
        if (string.IsNullOrWhiteSpace(maKhoa))
            return LayTatCa();
        return LayTatCa().Where(m => m.MaKhoa == maKhoa).ToList();
    }

    public List<MonHocDto> TimKiemVaLoc(string? tuKhoa, string? maKhoa) =>
        LocTheoKhoa(maKhoa).Where(m => TextHelper.Chua(m.MaMonHoc, tuKhoa)
                                    || TextHelper.Chua(m.TenMonHoc, tuKhoa))
                           .ToList();

    public MonHocDto? LayTheoMa(string maMonHoc) =>
        LayTatCa().FirstOrDefault(m => m.MaMonHoc == maMonHoc);

    public void Them(MonHoc monHoc)
    {
        KiemTraDuLieu.KiemTraMonHoc(monHoc);
        ChuanHoa(monHoc);

        if (_context.MonHoc.Any(m => m.MaMonHoc == monHoc.MaMonHoc))
            throw new ValidationException($"Mã môn học \"{monHoc.MaMonHoc}\" đã tồn tại.");

        KiemTraKhoaTonTai(monHoc.MaKhoa);

        _context.MonHoc.Add(monHoc);
        _context.SaveChanges();
    }

    public void Sua(MonHoc monHoc)
    {
        KiemTraDuLieu.KiemTraMonHoc(monHoc);
        ChuanHoa(monHoc);

        var hienTai = _context.MonHoc.Find(monHoc.MaMonHoc)
            ?? throw new ValidationException(
                $"Không tìm thấy môn học có mã \"{monHoc.MaMonHoc}\".");

        KiemTraKhoaTonTai(monHoc.MaKhoa);

        hienTai.TenMonHoc = monHoc.TenMonHoc;
        hienTai.SoTinChi = monHoc.SoTinChi;
        hienTai.SoTiet = monHoc.SoTiet;
        hienTai.HocKy = monHoc.HocKy;
        hienTai.MaKhoa = monHoc.MaKhoa;
        _context.SaveChanges();
    }

    public void Xoa(string maMonHoc)
    {
        var monHoc = _context.MonHoc.Find(maMonHoc)
            ?? throw new ValidationException(
                $"Không tìm thấy môn học có mã \"{maMonHoc}\".");

        var soDiem = _context.Diem.Count(d => d.MaMonHoc == maMonHoc);
        if (soDiem > 0)
            throw new ValidationException(
                $"Không thể xóa môn học \"{monHoc.TenMonHoc}\" ({maMonHoc}) vì môn vẫn còn " +
                $"{soDiem} dòng điểm. Hãy xóa điểm của môn trước.");

        _context.MonHoc.Remove(monHoc);
        _context.SaveChanges();
    }

    public int Dem() => _context.MonHoc.Count();

    private void KiemTraKhoaTonTai(string maKhoa)
    {
        if (!_context.Khoa.Any(k => k.MaKhoa == maKhoa))
            throw new ValidationException($"Khoa có mã \"{maKhoa}\" không tồn tại.");
    }

    private static void ChuanHoa(MonHoc mon)
    {
        mon.MaMonHoc = mon.MaMonHoc.Trim();
        mon.TenMonHoc = mon.TenMonHoc.Trim();
        mon.MaKhoa = mon.MaKhoa.Trim();
    }
}
