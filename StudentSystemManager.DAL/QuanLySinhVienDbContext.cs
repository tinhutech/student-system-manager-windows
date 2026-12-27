using Microsoft.EntityFrameworkCore;
using StudentSystemManager.DAL.Entities;

namespace StudentSystemManager.DAL;

/// <summary>
/// DbContext của cơ sở dữ liệu QuanLySinhVien (SQL Server), gồm 6 bảng:
/// Khoa, Lop, SinhVien, GiaoVien, MonHoc, Diem.
/// Cấu hình khóa chính, khóa ngoại, chỉ mục duy nhất và ràng buộc kiểm tra
/// bằng Fluent API. Mọi khóa ngoại đều Restrict để không xóa dây chuyền.
/// </summary>
public class QuanLySinhVienDbContext : DbContext
{
    public QuanLySinhVienDbContext(DbContextOptions<QuanLySinhVienDbContext> options)
        : base(options)
    {
    }

    public DbSet<Khoa> Khoa => Set<Khoa>();
    public DbSet<Lop> Lop => Set<Lop>();
    public DbSet<SinhVien> SinhVien => Set<SinhVien>();
    public DbSet<GiaoVien> GiaoVien => Set<GiaoVien>();
    public DbSet<MonHoc> MonHoc => Set<MonHoc>();
    public DbSet<Diem> Diem => Set<Diem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Khoa>(entity =>
        {
            entity.ToTable("Khoa");
            entity.HasKey(k => k.MaKhoa);
            entity.Property(k => k.MaKhoa).HasMaxLength(20).IsRequired();
            entity.Property(k => k.TenKhoa).HasMaxLength(100).IsRequired();
            entity.Property(k => k.TruongKhoa).HasMaxLength(100).IsRequired();
            entity.Property(k => k.SoDienThoai).HasMaxLength(10).IsRequired();
            entity.Property(k => k.Email).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Lop>(entity =>
        {
            entity.ToTable("Lop");
            entity.HasKey(l => l.MaLop);
            entity.Property(l => l.MaLop).HasMaxLength(20).IsRequired();
            entity.Property(l => l.TenLop).HasMaxLength(100).IsRequired();
            entity.Property(l => l.MaKhoa).HasMaxLength(20).IsRequired();
            entity.Property(l => l.KhoaHoc).HasMaxLength(20).IsRequired();

            entity.HasOne(l => l.Khoa)
                  .WithMany(k => k.DanhSachLop)
                  .HasForeignKey(l => l.MaKhoa)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SinhVien>(entity =>
        {
            entity.ToTable("SinhVien");
            entity.HasKey(s => s.MaSinhVien);
            entity.Property(s => s.MaSinhVien).HasMaxLength(10).IsRequired();
            entity.Property(s => s.HoTen).HasMaxLength(100).IsRequired();
            entity.Property(s => s.MaLop).HasMaxLength(20).IsRequired();
            entity.Property(s => s.HeDaoTao).HasMaxLength(50).IsRequired();
            entity.Property(s => s.NgaySinh).HasColumnType("date").IsRequired();
            entity.Property(s => s.DiaChi).HasMaxLength(200).IsRequired();
            entity.Property(s => s.GioiTinh).HasMaxLength(10).IsRequired();
            entity.Property(s => s.SoDienThoai).HasMaxLength(10).IsRequired();
            entity.HasIndex(s => s.HoTen);

            entity.HasOne(s => s.Lop)
                  .WithMany(l => l.DanhSachSinhVien)
                  .HasForeignKey(s => s.MaLop)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GiaoVien>(entity =>
        {
            entity.ToTable("GiaoVien");
            entity.HasKey(g => g.MaGiaoVien);
            entity.Property(g => g.MaGiaoVien).HasMaxLength(20).IsRequired();
            entity.Property(g => g.HoTen).HasMaxLength(100).IsRequired();
            entity.Property(g => g.MaKhoa).HasMaxLength(20).IsRequired();
            entity.Property(g => g.NgaySinh).HasColumnType("date").IsRequired();
            entity.Property(g => g.GioiTinh).HasMaxLength(10).IsRequired();
            entity.Property(g => g.DiaChi).HasMaxLength(200).IsRequired();
            entity.Property(g => g.SoDienThoai).HasMaxLength(10).IsRequired();
            entity.Property(g => g.Email).HasMaxLength(100).IsRequired();
            entity.Property(g => g.HocVi).HasMaxLength(50).IsRequired();
            entity.HasIndex(g => g.HoTen);

            entity.HasOne(g => g.Khoa)
                  .WithMany(k => k.DanhSachGiaoVien)
                  .HasForeignKey(g => g.MaKhoa)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MonHoc>(entity =>
        {
            entity.ToTable("MonHoc", table =>
            {
                table.HasCheckConstraint("CK_MonHoc_SoTinChi", "[SoTinChi] > 0");
                table.HasCheckConstraint("CK_MonHoc_SoTiet", "[SoTiet] > 0");
                table.HasCheckConstraint("CK_MonHoc_HocKy", "[HocKy] >= 1");
            });
            entity.HasKey(m => m.MaMonHoc);
            entity.Property(m => m.MaMonHoc).HasMaxLength(20).IsRequired();
            entity.Property(m => m.TenMonHoc).HasMaxLength(100).IsRequired();
            entity.Property(m => m.MaKhoa).HasMaxLength(20).IsRequired();

            entity.HasOne(m => m.Khoa)
                  .WithMany(k => k.DanhSachMonHoc)
                  .HasForeignKey(m => m.MaKhoa)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Diem>(entity =>
        {
            entity.ToTable("Diem", table =>
            {
                table.HasCheckConstraint("CK_Diem_DiemQuaTrinh",
                    "[DiemQuaTrinh] >= 0 AND [DiemQuaTrinh] <= 10");
                table.HasCheckConstraint("CK_Diem_DiemCuoiKy",
                    "[DiemCuoiKy] >= 0 AND [DiemCuoiKy] <= 10");
                table.HasCheckConstraint("CK_Diem_DiemTongKet",
                    "[DiemTongKet] >= 0 AND [DiemTongKet] <= 10");
                table.HasCheckConstraint("CK_Diem_HocKy", "[HocKy] >= 1");
            });
            entity.HasKey(d => d.Id);
            entity.Property(d => d.MaSinhVien).HasMaxLength(10).IsRequired();
            entity.Property(d => d.MaMonHoc).HasMaxLength(20).IsRequired();
            entity.Property(d => d.DiemQuaTrinh).HasPrecision(4, 2).IsRequired();
            entity.Property(d => d.DiemCuoiKy).HasPrecision(4, 2).IsRequired();
            entity.Property(d => d.DiemTongKet).HasPrecision(4, 2).IsRequired();
            entity.Property(d => d.XepLoai).HasMaxLength(20).IsRequired();
            entity.Property(d => d.GhiChu).HasMaxLength(200);

            // Một sinh viên chỉ có một dòng điểm cho một môn trong một học kỳ.
            entity.HasIndex(d => new { d.MaSinhVien, d.MaMonHoc, d.HocKy })
                  .IsUnique();

            entity.HasOne(d => d.SinhVien)
                  .WithMany(s => s.DanhSachDiem)
                  .HasForeignKey(d => d.MaSinhVien)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.MonHoc)
                  .WithMany(m => m.DanhSachDiem)
                  .HasForeignKey(d => d.MaMonHoc)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
