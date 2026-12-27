using StudentSystemManager.BUS;
using StudentSystemManager.BUS.Services;
using StudentSystemManager.DAL.Entities;
using Xunit;

namespace StudentSystemManager.Tests;

public class SinhVienLopTests
{
    [Fact]
    public void Seed_DuSoLuongMau()
    {
        using var context = TestDb.TaoContext();
        Assert.Equal(4, context.Khoa.Count());
        Assert.Equal(7, context.Lop.Count());
        Assert.Equal(25, context.SinhVien.Count());
        Assert.Equal(10, context.GiaoVien.Count());
        Assert.Equal(10, context.MonHoc.Count());
        Assert.Equal(52, context.Diem.Count());
    }

    [Fact]
    public void ThemSinhVien_HopLe()
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);

        service.Them(TestDb.SinhVienMau());

        var daThem = service.LayTheoMa("2410999999");
        Assert.NotNull(daThem);
        Assert.Equal("Công nghệ thông tin 1", daThem!.TenLop);
        Assert.Equal(26, service.Dem());
    }

    [Theory]
    [InlineData("241099999")]    // thiếu 1 số
    [InlineData("24109999999")]  // thừa 1 số
    [InlineData("241099999A")]   // chứa chữ
    [InlineData("")]             // trống
    public void ThemSinhVien_MaKhongHopLe_BaoLoi(string ma)
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);

        Assert.Throws<ValidationException>(() => service.Them(TestDb.SinhVienMau(ma)));
    }

    [Theory]
    [InlineData("090999999")]    // 9 số
    [InlineData("1909999999")]   // không bắt đầu bằng 0
    [InlineData("090999999A")]   // chứa chữ
    public void ThemSinhVien_SoDienThoaiSai_BaoLoi(string soDienThoai)
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);
        var sv = TestDb.SinhVienMau();
        sv.SoDienThoai = soDienThoai;

        Assert.Throws<ValidationException>(() => service.Them(sv));
    }

    [Fact]
    public void ThemSinhVien_NgaySinhTuongLai_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);
        var sv = TestDb.SinhVienMau();
        sv.NgaySinh = DateTime.Today.AddDays(1);

        Assert.Throws<ValidationException>(() => service.Them(sv));
    }

    [Fact]
    public void ThemSinhVien_TuoiQuaNho_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);
        var sv = TestDb.SinhVienMau();
        sv.NgaySinh = DateTime.Today.AddYears(-10);

        Assert.Throws<ValidationException>(() => service.Them(sv));
    }

    [Fact]
    public void ThemSinhVien_HoTenTrong_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);
        var sv = TestDb.SinhVienMau();
        sv.HoTen = "   ";

        Assert.Throws<ValidationException>(() => service.Them(sv));
    }

    [Fact]
    public void ThemSinhVien_TrungMa_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);

        // Mã đã có trong dữ liệu mẫu.
        Assert.Throws<ValidationException>(
            () => service.Them(TestDb.SinhVienMau("2410100001")));
    }

    [Fact]
    public void ThemSinhVien_LopKhongTonTai_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);
        var sv = TestDb.SinhVienMau();
        sv.MaLop = "LOP_KHONG_CO";

        Assert.Throws<ValidationException>(() => service.Them(sv));
    }

    [Fact]
    public void ThemSinhVien_GioiTinhVaHeDaoTaoSai_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);

        var sv1 = TestDb.SinhVienMau();
        sv1.GioiTinh = "Khác";
        Assert.Throws<ValidationException>(() => service.Them(sv1));

        var sv2 = TestDb.SinhVienMau();
        sv2.HeDaoTao = "Tại chức";
        Assert.Throws<ValidationException>(() => service.Them(sv2));
    }

    [Fact]
    public void SuaSinhVien_CapNhatThongTin()
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);
        service.Them(TestDb.SinhVienMau());

        var sua = TestDb.SinhVienMau();
        sua.HoTen = "Tên Đã Sửa";
        sua.MaLop = "24CNTT02";
        service.Sua(sua);

        var sauSua = service.LayTheoMa("2410999999");
        Assert.Equal("Tên Đã Sửa", sauSua!.HoTen);
        Assert.Equal("24CNTT02", sauSua.MaLop);
    }

    [Fact]
    public void SuaSinhVien_KhongTonTai_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);

        Assert.Throws<ValidationException>(() => service.Sua(TestDb.SinhVienMau()));
    }

    [Fact]
    public void XoaSinhVien_KhongCoDiem_ThanhCong()
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);
        service.Them(TestDb.SinhVienMau());

        service.Xoa("2410999999");

        Assert.Null(service.LayTheoMa("2410999999"));
        Assert.Equal(25, service.Dem());
    }

    [Fact]
    public void XoaSinhVien_ConDiem_BiChan()
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);

        // Sinh viên mẫu đầu tiên đã có điểm.
        var loi = Assert.Throws<ValidationException>(() => service.Xoa("2410100001"));
        Assert.Contains("dòng điểm", loi.Message);
    }

    [Fact]
    public void XoaSinhVien_KhongTonTai_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);

        Assert.Throws<ValidationException>(() => service.Xoa("2400000000"));
    }

    [Fact]
    public void TimKiemSinhVien_TheoTenKhongDau()
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);

        var ketQua = service.TimKiem("nguyen van an");
        Assert.Single(ketQua);
        Assert.Equal("2410100001", ketQua[0].MaSinhVien);

        Assert.NotEmpty(service.TimKiem("ĐẶNG NGỌC"));
    }

    [Fact]
    public void TimKiemSinhVien_TheoMa()
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);

        var ketQua = service.TimKiem("241010000");
        Assert.Equal(8, ketQua.Count);
    }

    [Fact]
    public void LocSinhVien_TheoLop()
    {
        using var context = TestDb.TaoContext();
        var service = new SinhVienService(context);

        Assert.Equal(8, service.LocTheoLop("24CNTT01").Count);
        Assert.Equal(25, service.LocTheoLop(null).Count);
        Assert.Equal(25, service.LocTheoLop(string.Empty).Count);
    }

    [Fact]
    public void ThongKe_KhopDuLieuMau()
    {
        using var context = TestDb.TaoContext();
        var thongKe = new SinhVienService(context).LayThongKe();

        Assert.Equal(25, thongKe.TongSinhVien);
        Assert.Equal(7, thongKe.TongLop);
        Assert.Equal(4, thongKe.TongKhoa);
        Assert.Equal(10, thongKe.TongGiaoVien);
        Assert.Equal(10, thongKe.TongMonHoc);
    }

    // --------------------------------------------------------------- Lớp

    [Fact]
    public void ThemSuaXoaLop_ThanhCong()
    {
        using var context = TestDb.TaoContext();
        var service = new LopService(context);

        service.Them(new Lop
        {
            MaLop = "25CNTT01",
            TenLop = "Công nghệ thông tin 1",
            MaKhoa = "CNTT",
            KhoaHoc = "2025-2029",
        });
        Assert.Equal(8, service.Dem());
        Assert.Equal(0, service.LayTheoMa("25CNTT01")!.SoSinhVien);

        service.Sua(new Lop
        {
            MaLop = "25CNTT01",
            TenLop = "Tên lớp đã sửa",
            MaKhoa = "QTKD",
            KhoaHoc = "2025-2029",
        });
        Assert.Equal("Tên lớp đã sửa", service.LayTheoMa("25CNTT01")!.TenLop);
        Assert.Equal("Quản trị kinh doanh", service.LayTheoMa("25CNTT01")!.TenKhoa);

        service.Xoa("25CNTT01");
        Assert.Equal(7, service.Dem());
    }

    [Fact]
    public void ThemLop_TrungMa_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new LopService(context);

        Assert.Throws<ValidationException>(() => service.Them(new Lop
        {
            MaLop = "24CNTT01",
            TenLop = "Lớp trùng mã",
            MaKhoa = "CNTT",
            KhoaHoc = "2024-2028",
        }));
    }

    [Fact]
    public void ThemLop_KhoaKhongTonTai_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new LopService(context);

        Assert.Throws<ValidationException>(() => service.Them(new Lop
        {
            MaLop = "25XXXX01",
            TenLop = "Lớp khoa không có",
            MaKhoa = "XXXX",
            KhoaHoc = "2025-2029",
        }));
    }

    [Theory]
    [InlineData("2024/2028")]
    [InlineData("2028-2024")]
    [InlineData("2024-2024")]
    [InlineData("")]
    public void ThemLop_KhoaHocSaiDinhDang_BaoLoi(string khoaHoc)
    {
        using var context = TestDb.TaoContext();
        var service = new LopService(context);

        Assert.Throws<ValidationException>(() => service.Them(new Lop
        {
            MaLop = "25CNTT99",
            TenLop = "Lớp kiểm thử",
            MaKhoa = "CNTT",
            KhoaHoc = khoaHoc,
        }));
    }

    [Fact]
    public void ThemLop_MaCoKhoangTrang_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new LopService(context);

        Assert.Throws<ValidationException>(() => service.Them(new Lop
        {
            MaLop = "25 CNTT",
            TenLop = "Lớp kiểm thử",
            MaKhoa = "CNTT",
            KhoaHoc = "2025-2029",
        }));
    }

    [Fact]
    public void XoaLop_ConSinhVien_BiChan()
    {
        using var context = TestDb.TaoContext();
        var service = new LopService(context);

        var loi = Assert.Throws<ValidationException>(() => service.Xoa("24CNTT01"));
        Assert.Contains("8 sinh viên", loi.Message);
        Assert.Equal(7, service.Dem());
    }

    [Fact]
    public void TimKiemLop_TheoTenKhongDau()
    {
        using var context = TestDb.TaoContext();
        var service = new LopService(context);

        Assert.NotEmpty(service.TimKiem("ngon ngu anh"));
        Assert.Single(service.TimKiem("24QTKD01"));
    }
}
