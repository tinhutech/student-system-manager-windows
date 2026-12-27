using Microsoft.EntityFrameworkCore;
using StudentSystemManager.DAL;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.BUS.Services;

/// <summary>
/// Nghiệp vụ điểm: lấy danh sách, tìm kiếm, lọc theo lớp/môn/học kỳ,
/// thêm/sửa/xóa và thống kê xếp loại. Điểm tổng kết và xếp loại tự tính.
/// </summary>
public class DiemService
{
    /// <summary>Thứ tự hiển thị xếp loại từ cao xuống thấp.</summary>
    public static readonly string[] ThuTuXepLoai =
        { "Xuất sắc", "Giỏi", "Khá", "Trung bình", "Yếu" };

    private readonly QuanLySinhVienDbContext _context;

    public DiemService(QuanLySinhVienDbContext context) => _context = context;

    public List<DiemDto> LayTatCa() =>
        _context.Diem.AsNoTracking()
                .Include(d => d.SinhVien)
                .Include(d => d.MonHoc)
                .OrderBy(d => d.MaSinhVien)
                .ThenBy(d => d.HocKy)
                .ThenBy(d => d.MaMonHoc)
                .Select(d => new DiemDto(
                    d.Id,
                    d.MaSinhVien,
                    d.SinhVien != null ? d.SinhVien.HoTen : string.Empty,
                    d.SinhVien != null ? d.SinhVien.MaLop : string.Empty,
                    d.MaMonHoc,
                    d.MonHoc != null ? d.MonHoc.TenMonHoc : string.Empty,
                    d.HocKy,
                    d.DiemQuaTrinh,
                    d.DiemCuoiKy,
                    d.DiemTongKet,
                    d.XepLoai,
                    d.GhiChu))
                .ToList();

    /// <summary>Tìm theo mã hoặc họ tên sinh viên (bỏ dấu, không phân biệt hoa thường).</summary>
    public List<DiemDto> TimKiem(string? tuKhoa) =>
        LayTatCa().Where(d => TextHelper.Chua(d.MaSinhVien, tuKhoa)
                           || TextHelper.Chua(d.HoTen, tuKhoa))
                  .ToList();

    /// <summary>
    /// Lọc điểm theo lớp, môn học, học kỳ và từ khóa tìm kiếm.
    /// Tham số nào để null/rỗng thì không lọc theo tiêu chí đó.
    /// </summary>
    public List<DiemDto> Loc(string? maLop = null, string? maMonHoc = null,
        int? hocKy = null, string? tuKhoa = null)
    {
        IEnumerable<DiemDto> ketQua = LayTatCa();

        if (!string.IsNullOrWhiteSpace(maLop))
            ketQua = ketQua.Where(d => d.MaLop == maLop);
        if (!string.IsNullOrWhiteSpace(maMonHoc))
            ketQua = ketQua.Where(d => d.MaMonHoc == maMonHoc);
        if (hocKy.HasValue)
            ketQua = ketQua.Where(d => d.HocKy == hocKy.Value);
        if (!string.IsNullOrWhiteSpace(tuKhoa))
            ketQua = ketQua.Where(d => TextHelper.Chua(d.MaSinhVien, tuKhoa)
                                    || TextHelper.Chua(d.HoTen, tuKhoa));

        return ketQua.ToList();
    }

    public DiemDto? LayTheoId(int id) =>
        LayTatCa().FirstOrDefault(d => d.Id == id);

    public void Them(Diem diem)
    {
        diem.Id = 0; // Id do CSDL cap, tranh trung khoa khi form gui kem Id dong dang chon
        KiemTraDuLieu.KiemTraDiem(diem);
        ChuanHoa(diem);
        KiemTraSinhVienVaMonHocTonTai(diem);
        KiemTraKhongTrung(diem, idBoQua: null);

        diem.TinhLai();
        _context.Diem.Add(diem);
        _context.SaveChanges();
    }

    /// <summary>Sửa dòng điểm theo Id; bộ ba sinh viên-môn-học kỳ không được trùng dòng khác.</summary>
    public void Sua(Diem diem)
    {
        KiemTraDuLieu.KiemTraDiem(diem);
        ChuanHoa(diem);

        var hienTai = _context.Diem.Find(diem.Id)
            ?? throw new ValidationException($"Không tìm thấy dòng điểm có mã {diem.Id}.");

        KiemTraSinhVienVaMonHocTonTai(diem);
        KiemTraKhongTrung(diem, idBoQua: diem.Id);

        hienTai.MaSinhVien = diem.MaSinhVien;
        hienTai.MaMonHoc = diem.MaMonHoc;
        hienTai.HocKy = diem.HocKy;
        hienTai.DiemQuaTrinh = diem.DiemQuaTrinh;
        hienTai.DiemCuoiKy = diem.DiemCuoiKy;
        hienTai.GhiChu = diem.GhiChu;
        hienTai.TinhLai();
        _context.SaveChanges();
    }

    public void Xoa(int id)
    {
        var diem = _context.Diem.Find(id)
            ?? throw new ValidationException($"Không tìm thấy dòng điểm có mã {id}.");

        _context.Diem.Remove(diem);
        _context.SaveChanges();
    }

    public int Dem() => _context.Diem.Count();

    /// <summary>
    /// Thống kê số dòng điểm theo từng xếp loại (kèm tỉ lệ phần trăm),
    /// có thể lọc theo lớp/môn/học kỳ.
    /// </summary>
    public List<ThongKeXepLoaiDto> ThongKeXepLoai(
        string? maLop = null, string? maMonHoc = null, int? hocKy = null)
    {
        var danhSach = Loc(maLop, maMonHoc, hocKy);
        var tong = danhSach.Count;

        return ThuTuXepLoai
            .Select(xepLoai =>
            {
                var soLuong = danhSach.Count(d => d.XepLoai == xepLoai);
                return new ThongKeXepLoaiDto(xepLoai, soLuong)
                {
                    TiLe = tong == 0 ? 0 : Math.Round(100.0 * soLuong / tong, 1),
                };
            })
            .ToList();
    }

    private void KiemTraSinhVienVaMonHocTonTai(Diem diem)
    {
        if (!_context.SinhVien.Any(s => s.MaSinhVien == diem.MaSinhVien))
            throw new ValidationException(
                $"Sinh viên có mã \"{diem.MaSinhVien}\" không tồn tại.");
        if (!_context.MonHoc.Any(m => m.MaMonHoc == diem.MaMonHoc))
            throw new ValidationException(
                $"Môn học có mã \"{diem.MaMonHoc}\" không tồn tại.");
    }

    private void KiemTraKhongTrung(Diem diem, int? idBoQua)
    {
        var trung = _context.Diem.Any(d =>
            d.MaSinhVien == diem.MaSinhVien &&
            d.MaMonHoc == diem.MaMonHoc &&
            d.HocKy == diem.HocKy &&
            (idBoQua == null || d.Id != idBoQua.Value));

        if (trung)
            throw new ValidationException(
                $"Sinh viên {diem.MaSinhVien} đã có điểm môn {diem.MaMonHoc} " +
                $"ở học kỳ {diem.HocKy}. Mỗi sinh viên chỉ có một dòng điểm " +
                "cho một môn trong một học kỳ.");
    }

    private static void ChuanHoa(Diem diem)
    {
        diem.MaSinhVien = diem.MaSinhVien.Trim();
        diem.MaMonHoc = diem.MaMonHoc.Trim();
        diem.GhiChu = string.IsNullOrWhiteSpace(diem.GhiChu) ? null : diem.GhiChu.Trim();
    }
}
