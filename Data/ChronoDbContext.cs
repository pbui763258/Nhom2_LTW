using ChronoWatch.Models;
using Microsoft.EntityFrameworkCore;
namespace ChronoWatch.Data;

/// <summary>
/// DbContext của Entity Framework Core (cách làm Database First: bảng đã có sẵn từ các file .sql trong thư mục Database,
/// ở đây chỉ khai báo tên bảng, khóa và quan hệ). Không dùng Migration.
/// </summary>
public class ChronoDbContext : DbContext
{
    public ChronoDbContext(DbContextOptions<ChronoDbContext> options) : base(options) { }

    public DbSet<DongHo> DongHos => Set<DongHo>();
    public DbSet<ThuongHieu> ThuongHieus => Set<ThuongHieu>();
    public DbSet<LoaiMay> LoaiMays => Set<LoaiMay>();
    public DbSet<HinhAnh> HinhAnhs => Set<HinhAnh>();
    public DbSet<TaiKhoan> TaiKhoans => Set<TaiKhoan>();
    public DbSet<DonHang> DonHangs => Set<DonHang>();
    public DbSet<ChiTietDonHang> ChiTietDonHangs => Set<ChiTietDonHang>();
    public DbSet<DanhGia> DanhGias => Set<DanhGia>();
    public DbSet<YeuThich> YeuThichs => Set<YeuThich>();
    public DbSet<MaGiamGia> MaGiamGias => Set<MaGiamGia>();
    public DbSet<LichSuDon> LichSuDons => Set<LichSuDon>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<ThuongHieu>(e => { e.ToTable("ThuongHieu"); e.HasKey(x => x.MaTH); });
        b.Entity<LoaiMay>(e => { e.ToTable("LoaiMay"); e.HasKey(x => x.MaLM); });

        b.Entity<DongHo>(e =>
        {
            e.ToTable("DongHo");
            e.HasKey(x => x.MaDH);
            e.Property(x => x.NgayTao).HasDefaultValueSql("GETDATE()");   // để trống thì SQL Server tự điền
            e.Property(x => x.GiaBan).HasPrecision(18, 2);
            e.Property(x => x.GiaKhuyenMai).HasPrecision(18, 2);
            e.Property(x => x.DuongKinh).HasPrecision(18, 2);
            e.HasOne(x => x.ThuongHieu).WithMany(t => t.DongHos).HasForeignKey(x => x.MaTH);
            e.HasOne(x => x.LoaiMay).WithMany(t => t.DongHos).HasForeignKey(x => x.MaLM);
        });

        b.Entity<HinhAnh>(e => { e.ToTable("HinhAnh"); e.HasNoKey(); });

        b.Entity<TaiKhoan>(e => { e.ToTable("TaiKhoan"); e.HasKey(x => x.MaTK); });   // NgayTao không map: SQL Server tự điền

        b.Entity<DonHang>(e =>
        {
            e.ToTable("DonHang");
            e.HasKey(x => x.MaDon);
            e.Property(x => x.TongTien).HasPrecision(18, 2);
            e.Property(x => x.TienGiam).HasPrecision(18, 2);
        });

        b.Entity<ChiTietDonHang>(e =>
        {
            e.ToTable("ChiTietDonHang");
            e.HasKey(x => new { x.MaDon, x.MaDH });
            e.Property(x => x.DonGia).HasPrecision(18, 2);
            e.HasOne(x => x.DonHang).WithMany(o => o.ChiTiets).HasForeignKey(x => x.MaDon);
            e.HasOne(x => x.DongHo).WithMany().HasForeignKey(x => x.MaDH);
        });

        b.Entity<YeuThich>(e =>
        {
            e.ToTable("YeuThich");
            e.HasKey(x => new { x.MaTK, x.MaDH });
            e.Property(x => x.NgayThem).HasDefaultValueSql("GETDATE()");
            e.HasOne(x => x.DongHo).WithMany().HasForeignKey(x => x.MaDH);
        });

        b.Entity<MaGiamGia>(e =>
        {
            e.ToTable("MaGiamGia");
            e.HasKey(x => x.MaGG);
            e.Property(x => x.GiaTri).HasPrecision(18, 2);
            e.Property(x => x.DonToiThieu).HasPrecision(18, 2);
        });

        b.Entity<LichSuDon>(e =>
        {
            e.ToTable("LichSuDon");
            e.HasKey(x => x.MaLS);
            e.Property(x => x.ThoiGian).HasDefaultValueSql("GETDATE()");
            e.HasOne<DonHang>().WithMany().HasForeignKey(x => x.MaDon);
        });

        b.Entity<DanhGia>(e =>
        {
            e.ToTable("DanhGia");
            e.HasKey(x => x.MaDG);
            e.Property(x => x.NgayTao).HasDefaultValueSql("GETDATE()");
            e.HasOne<DongHo>().WithMany(d => d.DanhGias).HasForeignKey(x => x.MaDH);
            e.HasOne(x => x.TaiKhoan).WithMany().HasForeignKey(x => x.MaTK);
        });
    }
}
