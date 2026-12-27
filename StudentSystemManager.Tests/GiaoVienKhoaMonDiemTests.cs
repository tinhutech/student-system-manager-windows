using StudentSystemManager.BUS;
using StudentSystemManager.BUS.Services;
using StudentSystemManager.DAL.Entities;
using Xunit;

namespace StudentSystemManager.Tests;

public class GiaoVienKhoaMonDiemTests
{
    // ---------------------------------------------------------- Giáo viên

    [Fact]
    public void ThemSuaXoaGiaoVien_ThanhCong()
    {
        using var context = TestDb.TaoContext();
        var service = new GiaoVienService(context);

        service.Them(TestDb.GiaoVienMau());
        Assert.Equal(11, service.Dem());
        Assert.Equal("Công nghệ thông tin", service.LayTheoMa("GV999")!.TenKhoa);

        var sua = TestDb.GiaoVienMau();
        sua.HoTen = "Tên Giáo Viên Đã Sửa";
        sua.HocVi = "Tiến sĩ";
        service.Sua(sua);
        Assert.Equal("Tiến sĩ", service.LayTheoMa("GV999")!.HocVi);

        service.Xoa("GV999");
        Assert.Equal(10, service.Dem());
    }

    [Fact]
    public void ThemGiaoVien_TrungMaVaKhoaKhongTonTai_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new GiaoVienService(context);

        Assert.Throws<ValidationException>(() => service.Them(TestDb.GiaoVienMau("GV001")));

        var gv = TestDb.GiaoVienMau();
        gv.MaKhoa = "XXXX";
        Assert.Throws<ValidationException>(() => service.Them(gv));
    }

    [Theory]
    [InlineData("khong-phai-email")]
    [InlineData("thieu@tenmien")]
    [InlineData("")]
    public void ThemGiaoVien_EmailSai_BaoLoi(string email)
    {
        using var context = TestDb.TaoContext();
        var service = new GiaoVienService(context);
        var gv = TestDb.GiaoVienMau();
        gv.Email = email;

        Assert.Throws<ValidationException>(() => service.Them(gv));
    }

    [Fact]
    public void ThemGiaoVien_HocViSaiVaTuoiQuaNho_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new GiaoVienService(context);

        var gv1 = TestDb.GiaoVienMau();
        gv1.HocVi = "Sinh viên";
        Assert.Throws<ValidationException>(() => service.Them(gv1));

        var gv2 = TestDb.GiaoVienMau();
        gv2.NgaySinh = DateTime.Today.AddYears(-15);
        Assert.Throws<ValidationException>(() => service.Them(gv2));
    }

    [Fact]
    public void TimKiemVaLocGiaoVien()
    {
        using var context = TestDb.TaoContext();
        var service = new GiaoVienService(context);

        Assert.Equal(4, service.LocTheoKhoa("CNTT").Count);
        Assert.Equal(10, service.LocTheoKhoa(null).Count);
        Assert.Single(service.TimKiem("GV001"));
        Assert.NotEmpty(service.TimKiem("minh tuan"));
    }

    [Fact]
    public void SuaXoaGiaoVien_KhongTonTai_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new GiaoVienService(context);

        Assert.Throws<ValidationException>(() => service.Sua(TestDb.GiaoVienMau()));
        Assert.Throws<ValidationException>(() => service.Xoa("GV000"));
    }

    // --------------------------------------------------------------- Khoa

    [Fact]
    public void ThemSuaXoaKhoa_ThanhCong()
    {
        using var context = TestDb.TaoContext();
        var service = new KhoaService(context);

        service.Them(TestDb.KhoaMau());
        var khoa = service.LayTheoMa("TEST");
        Assert.NotNull(khoa);
        Assert.Equal(0, khoa!.SoLop);
        Assert.Equal(0, khoa.SoGiaoVien);
        Assert.Equal(0, khoa.SoMonHoc);

        var sua = TestDb.KhoaMau();
        sua.TenKhoa = "Khoa đã sửa tên";
        service.Sua(sua);
        Assert.Equal("Khoa đã sửa tên", service.LayTheoMa("TEST")!.TenKhoa);

        service.Xoa("TEST");
        Assert.Equal(4, service.Dem());
    }

    [Fact]
    public void KhoaMau_HienThiSoLopGiaoVienMonHoc()
    {
        using var context = TestDb.TaoContext();
        var cntt = new KhoaService(context).LayTheoMa("CNTT");

        Assert.NotNull(cntt);
        Assert.Equal(4, cntt!.SoLop);
        Assert.Equal(4, cntt.SoGiaoVien);
        Assert.Equal(4, cntt.SoMonHoc);
    }

    [Fact]
    public void XoaKhoa_ConDuLieu_BiChan()
    {
        using var context = TestDb.TaoContext();
        var service = new KhoaService(context);

        var loi = Assert.Throws<ValidationException>(() => service.Xoa("CNTT"));
        Assert.Contains("lớp", loi.Message);
        Assert.Equal(4, service.Dem());
    }

    [Fact]
    public void ThemKhoa_TrungMaVaThieuTruong_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new KhoaService(context);

        Assert.Throws<ValidationException>(() => service.Them(TestDb.KhoaMau("CNTT")));

        var khoa = TestDb.KhoaMau();
        khoa.TruongKhoa = string.Empty;
        Assert.Throws<ValidationException>(() => service.Them(khoa));
    }

    // ----------------------------------------------------------- Môn học

    [Fact]
    public void ThemSuaXoaMonHoc_ThanhCong()
    {
        using var context = TestDb.TaoContext();
        var service = new MonHocService(context);

        service.Them(TestDb.MonHocMau());
        Assert.Equal(11, service.Dem());

        var sua = TestDb.MonHocMau();
        sua.SoTinChi = 4;
        sua.SoTiet = 60;
        service.Sua(sua);
        Assert.Equal(4, service.LayTheoMa("MH999")!.SoTinChi);

        service.Xoa("MH999");
        Assert.Equal(10, service.Dem());
    }

    [Theory]
    [InlineData(0, 45, 1)]
    [InlineData(3, 0, 1)]
    [InlineData(3, 45, 0)]
    [InlineData(-1, 45, 1)]
    public void ThemMonHoc_SoLieuKhongDuong_BaoLoi(int tinChi, int soTiet, int hocKy)
    {
        using var context = TestDb.TaoContext();
        var service = new MonHocService(context);
        var mon = TestDb.MonHocMau();
        mon.SoTinChi = tinChi;
        mon.SoTiet = soTiet;
        mon.HocKy = hocKy;

        Assert.Throws<ValidationException>(() => service.Them(mon));
    }

    [Fact]
    public void ThemMonHoc_TrungMaVaKhoaKhongTonTai_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new MonHocService(context);

        Assert.Throws<ValidationException>(() => service.Them(TestDb.MonHocMau("MH001")));

        var mon = TestDb.MonHocMau();
        mon.MaKhoa = "XXXX";
        Assert.Throws<ValidationException>(() => service.Them(mon));
    }

    [Fact]
    public void XoaMonHoc_ConDiem_BiChan()
    {
        using var context = TestDb.TaoContext();
        var service = new MonHocService(context);

        var loi = Assert.Throws<ValidationException>(() => service.Xoa("MH001"));
        Assert.Contains("dòng điểm", loi.Message);
    }

    [Fact]
    public void TimKiemVaLocMonHoc()
    {
        using var context = TestDb.TaoContext();
        var service = new MonHocService(context);

        Assert.Equal(4, service.LocTheoKhoa("CNTT").Count);
        Assert.Single(service.TimKiem("lap trinh web"));
    }

    // --------------------------------------------------------------- Điểm

    [Theory]
    [InlineData(8.5, 8.0, 8.20, "Giỏi")]
    [InlineData(9.5, 9.0, 9.20, "Xuất sắc")]
    [InlineData(7.0, 7.5, 7.30, "Khá")]
    [InlineData(5.5, 6.0, 5.80, "Trung bình")]
    [InlineData(4.0, 4.5, 4.30, "Yếu")]
    [InlineData(10.0, 10.0, 10.00, "Xuất sắc")]
    [InlineData(0.0, 0.0, 0.00, "Yếu")]
    public void TinhDiemTongKetVaXepLoai(
        double quaTrinh, double cuoiKy, double tongKetMongDoi, string xepLoaiMongDoi)
    {
        var tongKet = Diem.TinhDiemTongKet((decimal)quaTrinh, (decimal)cuoiKy);
        Assert.Equal((decimal)tongKetMongDoi, tongKet);
        Assert.Equal(xepLoaiMongDoi, Diem.TinhXepLoai(tongKet));
    }

    [Fact]
    public void ThemDiem_TuTinhTongKetVaXepLoai()
    {
        using var context = TestDb.TaoContext();
        var service = new DiemService(context);

        // Sinh viên mẫu lớp 23CNTT01 chưa có điểm môn MH001 học kỳ 1.
        service.Them(new Diem
        {
            MaSinhVien = "2310100001",
            MaMonHoc = "MH001",
            HocKy = 1,
            DiemQuaTrinh = 8.5m,
            DiemCuoiKy = 9.0m,
        });

        var daThem = service.Loc(tuKhoa: "2310100001").Single();
        Assert.Equal(8.80m, daThem.DiemTongKet);
        Assert.Equal("Giỏi", daThem.XepLoai);
        Assert.Equal(53, service.Dem());
    }

    [Fact]
    public void ThemDiem_KemIdDongDangChon_VanThanhCong()
    {
        using var context = TestDb.TaoContext();
        var service = new DiemService(context);

        // Form gui kem Id cua dong dang chon tren luoi; Them phai bo qua Id nay.
        service.Them(new Diem
        {
            Id = 1,
            MaSinhVien = "2310100001",
            MaMonHoc = "MH001",
            HocKy = 1,
            DiemQuaTrinh = 8m,
            DiemCuoiKy = 8m,
        });

        Assert.Equal(53, service.Dem());
    }

    [Fact]
    public void ThemDiem_TrungBoBa_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new DiemService(context);

        // Bộ ba này đã có trong dữ liệu mẫu.
        Assert.Throws<ValidationException>(() => service.Them(new Diem
        {
            MaSinhVien = "2410100001",
            MaMonHoc = "MH001",
            HocKy = 1,
            DiemQuaTrinh = 7m,
            DiemCuoiKy = 7m,
        }));
    }

    [Theory]
    [InlineData(-0.5, 7.0)]
    [InlineData(7.0, 10.5)]
    [InlineData(11.0, 11.0)]
    public void ThemDiem_NgoaiKhoang0Den10_BaoLoi(double quaTrinh, double cuoiKy)
    {
        using var context = TestDb.TaoContext();
        var service = new DiemService(context);

        Assert.Throws<ValidationException>(() => service.Them(new Diem
        {
            MaSinhVien = "2310100001",
            MaMonHoc = "MH001",
            HocKy = 1,
            DiemQuaTrinh = (decimal)quaTrinh,
            DiemCuoiKy = (decimal)cuoiKy,
        }));
    }

    [Fact]
    public void ThemDiem_SinhVienHoacMonKhongTonTai_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new DiemService(context);

        Assert.Throws<ValidationException>(() => service.Them(new Diem
        {
            MaSinhVien = "2400000000",
            MaMonHoc = "MH001",
            HocKy = 1,
            DiemQuaTrinh = 7m,
            DiemCuoiKy = 7m,
        }));
        Assert.Throws<ValidationException>(() => service.Them(new Diem
        {
            MaSinhVien = "2310100001",
            MaMonHoc = "MH000",
            HocKy = 1,
            DiemQuaTrinh = 7m,
            DiemCuoiKy = 7m,
        }));
    }

    [Fact]
    public void SuaDiem_CapNhatVaTinhLai()
    {
        using var context = TestDb.TaoContext();
        var service = new DiemService(context);
        var dong = service.Loc(tuKhoa: "2410100001")
            .Single(d => d.MaMonHoc == "MH001");

        service.Sua(new Diem
        {
            Id = dong.Id,
            MaSinhVien = dong.MaSinhVien,
            MaMonHoc = dong.MaMonHoc,
            HocKy = dong.HocKy,
            DiemQuaTrinh = 10m,
            DiemCuoiKy = 10m,
            GhiChu = "Đã sửa",
        });

        var sauSua = service.LayTheoId(dong.Id);
        Assert.Equal(10m, sauSua!.DiemTongKet);
        Assert.Equal("Xuất sắc", sauSua.XepLoai);
        Assert.Equal("Đã sửa", sauSua.GhiChu);
    }

    [Fact]
    public void SuaDiem_TrungVoiDongKhac_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new DiemService(context);
        var dong = service.Loc(tuKhoa: "2410100001")
            .Single(d => d.MaMonHoc == "MH002");

        // Đổi sang bộ ba đã tồn tại (MH001 học kỳ 1 của cùng sinh viên).
        Assert.Throws<ValidationException>(() => service.Sua(new Diem
        {
            Id = dong.Id,
            MaSinhVien = dong.MaSinhVien,
            MaMonHoc = "MH001",
            HocKy = 1,
            DiemQuaTrinh = 7m,
            DiemCuoiKy = 7m,
        }));
    }

    [Fact]
    public void XoaDiem_ThanhCongVaKhongTonTai_BaoLoi()
    {
        using var context = TestDb.TaoContext();
        var service = new DiemService(context);
        var dong = service.LayTatCa().First();

        service.Xoa(dong.Id);
        Assert.Equal(51, service.Dem());
        Assert.Throws<ValidationException>(() => service.Xoa(dong.Id));
    }

    [Fact]
    public void LocDiem_TheoLopMonHocKyVaTimKiem()
    {
        using var context = TestDb.TaoContext();
        var service = new DiemService(context);

        Assert.Equal(24, service.Loc(maLop: "24CNTT01").Count);
        Assert.Equal(13, service.Loc(maMonHoc: "MH001").Count);
        Assert.NotEmpty(service.Loc(hocKy: 1));
        Assert.All(service.Loc(hocKy: 1), d => Assert.Equal(1, d.HocKy));
        Assert.Equal(3, service.TimKiem("nguyen van an").Count);
        Assert.Equal(52, service.Loc().Count);
    }

    [Fact]
    public void ThongKeXepLoai_DuNamLoaiVaTongKhop()
    {
        using var context = TestDb.TaoContext();
        var service = new DiemService(context);

        var thongKe = service.ThongKeXepLoai();

        Assert.Equal(5, thongKe.Count);
        Assert.Equal(52, thongKe.Sum(t => t.SoLuong));
        Assert.Equal(
            new[] { "Xuất sắc", "Giỏi", "Khá", "Trung bình", "Yếu" },
            thongKe.Select(t => t.XepLoai).ToArray());
        Assert.True(Math.Abs(thongKe.Sum(t => t.TiLe) - 100.0) < 1.0);
    }
}
