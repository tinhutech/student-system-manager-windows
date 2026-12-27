using Microsoft.EntityFrameworkCore;
using StudentSystemManager.DAL;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.BUS.Services;

/// <summary>Nghiệp vụ lớp: lấy danh sách, tìm kiếm, thêm/sửa/xóa, đếm.</summary>
public class LopService
{
    private readonly QuanLySinhVienDbContext _context;

    public LopService(QuanLySinhVienDbContext context) => _context = context;

    public List<LopDto> LayTatCa() =>
        _context.Lop.AsNoTracking()
                .Include(l => l.Khoa)
                .OrderBy(l => l.MaLop)
                .Select(l => new LopDto(
                    l.MaLop,
                    l.TenLop,
                    l.MaKhoa,
                    l.Khoa != null ? l.Khoa.TenKhoa : string.Empty,
                    l.KhoaHoc,
                    l.DanhSachSinhVien.Count))
                .ToList();

    /// <summary>Tìm theo mã lớp, tên lớp hoặc tên khoa (bỏ dấu, không phân biệt hoa thường).</summary>
    public List<LopDto> TimKiem(string? tuKhoa) =>
        LayTatCa().Where(l => TextHelper.Chua(l.MaLop, tuKhoa)
                           || TextHelper.Chua(l.TenLop, tuKhoa)
                           || TextHelper.Chua(l.TenKhoa, tuKhoa))
                  .ToList();

    public LopDto? LayTheoMa(string maLop) =>
        LayTatCa().FirstOrDefault(l => l.MaLop == maLop);

    public void Them(Lop lop)
    {
        KiemTraDuLieu.KiemTraLop(lop);
        ChuanHoa(lop);

        if (_context.Lop.Any(l => l.MaLop == lop.MaLop))
            throw new ValidationException($"Mã lớp \"{lop.MaLop}\" đã tồn tại.");

        KiemTraKhoaTonTai(lop.MaKhoa);

        _context.Lop.Add(lop);
        _context.SaveChanges();
    }

    public void Sua(Lop lop)
    {
        KiemTraDuLieu.KiemTraLop(lop);
        ChuanHoa(lop);

        var hienTai = _context.Lop.Find(lop.MaLop)
            ?? throw new ValidationException($"Không tìm thấy lớp có mã \"{lop.MaLop}\".");

        KiemTraKhoaTonTai(lop.MaKhoa);

        hienTai.TenLop = lop.TenLop;
        hienTai.MaKhoa = lop.MaKhoa;
        hienTai.KhoaHoc = lop.KhoaHoc;
        _context.SaveChanges();
    }

    public void Xoa(string maLop)
    {
        var lop = _context.Lop.Find(maLop)
            ?? throw new ValidationException($"Không tìm thấy lớp có mã \"{maLop}\".");

        var soSinhVien = _context.SinhVien.Count(s => s.MaLop == maLop);
        if (soSinhVien > 0)
            throw new ValidationException(
                $"Không thể xóa lớp \"{lop.TenLop}\" ({maLop}) vì lớp vẫn còn {soSinhVien} sinh viên. " +
                "Hãy chuyển hoặc xóa sinh viên của lớp trước.");

        _context.Lop.Remove(lop);
        _context.SaveChanges();
    }

    public int Dem() => _context.Lop.Count();

    private void KiemTraKhoaTonTai(string maKhoa)
    {
        if (!_context.Khoa.Any(k => k.MaKhoa == maKhoa))
            throw new ValidationException($"Khoa có mã \"{maKhoa}\" không tồn tại.");
    }

    private static void ChuanHoa(Lop lop)
    {
        lop.MaLop = lop.MaLop.Trim();
        lop.TenLop = lop.TenLop.Trim();
        lop.MaKhoa = lop.MaKhoa.Trim();
        lop.KhoaHoc = lop.KhoaHoc.Trim();
    }
}
