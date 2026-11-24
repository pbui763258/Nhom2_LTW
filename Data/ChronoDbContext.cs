using System;
using System.Collections.Generic;
using ChronoWatch.Models;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Data;

public partial class ChronoDbContext : DbContext
{
    public ChronoDbContext()
    {
    }

    public ChronoDbContext(DbContextOptions<ChronoDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

    public virtual DbSet<DanhGium> DanhGia { get; set; }

    public virtual DbSet<DonHang> DonHangs { get; set; }

    public virtual DbSet<DongHo> DongHos { get; set; }

    public virtual DbSet<HinhAnh> HinhAnhs { get; set; }

    public virtual DbSet<KhachHang> KhachHangs { get; set; }

    public virtual DbSet<LichSuDon> LichSuDons { get; set; }

    public virtual DbSet<LoaiMay> LoaiMays { get; set; }

    public virtual DbSet<MaGiamGium> MaGiamGia { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    public virtual DbSet<ThuongHieu> ThuongHieus { get; set; }

    public virtual DbSet<YeuThich> YeuThiches { get; set; }

    public virtual DbSet<YeuCauHoan> YeuCauHoans { get; set; }

    public virtual DbSet<LoaiKhachHang> LoaiKhachHangs { get; set; }

    public virtual DbSet<PhanLoaiKhachHang> PhanLoaiKhachHangs { get; set; }

//     protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
// #warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//         => optionsBuilder.UseSqlServer("Server=QuanLyShopDongHo.mssql.somee.com;Database=QuanLyShopDongHo;User Id=Nhom2_LTW_SQLLogin_2;Password=ud6f4ko7vw;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChiTietDonHang>(entity =>
        {
            entity.HasKey(e => new { e.MaDon, e.MaDh }).HasName("PK__ChiTietD__3FFBAD0E0AA5BBC5");

            entity.ToTable("ChiTietDonHang");

            entity.Property(e => e.MaDh).HasColumnName("MaDH");
            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.MaDhNavigation).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.MaDh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTDH_DongHo");

            entity.HasOne(d => d.MaDonNavigation).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.MaDon)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTDH_DonHang");
        });

        modelBuilder.Entity<DanhGium>(entity =>
        {
            entity.HasKey(e => e.MaDg);

            entity.HasIndex(e => new { e.MaDh, e.MaTk }, "UQ_DanhGia").IsUnique();

            entity.Property(e => e.MaDg).HasColumnName("MaDG");
            entity.Property(e => e.MaDh).HasColumnName("MaDH");
            entity.Property(e => e.MaTk).HasColumnName("MaTK");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NoiDung).HasMaxLength(1000);

            entity.HasOne(d => d.MaDhNavigation).WithMany(p => p.DanhGia)
                .HasForeignKey(d => d.MaDh)
                .HasConstraintName("FK_DanhGia_DongHo");

            entity.HasOne(d => d.MaTkNavigation).WithMany(p => p.DanhGia)
                .HasForeignKey(d => d.MaTk)
                .HasConstraintName("FK_DanhGia_TaiKhoan");
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.MaDon).HasName("PK__DonHang__3D89F56814206290");

            entity.ToTable("DonHang");

            entity.Property(e => e.DiaChi).HasMaxLength(300);
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.HoTenNhan).HasMaxLength(100);
            entity.Property(e => e.MaGiamGia).HasMaxLength(30);
            entity.Property(e => e.MaNvxuLy).HasColumnName("MaNVXuLy");
            entity.Property(e => e.MaTk).HasColumnName("MaTK");
            entity.Property(e => e.NgayDat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PhuongThucTt)
                .HasMaxLength(10)
                .HasColumnName("PhuongThucTT");
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TienGiam).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.MaNvxuLyNavigation).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.MaNvxuLy)
                .HasConstraintName("FK_DonHang_NhanVien");

            entity.HasOne(d => d.MaTkNavigation).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.MaTk)
                .HasConstraintName("FK_DonHang_TaiKhoan");
        });

        modelBuilder.Entity<DongHo>(entity =>
        {
            entity.HasKey(e => e.MaDh).HasName("PK__DongHo__272586614D36A89A");

            entity.ToTable("DongHo");

            entity.Property(e => e.MaDh).HasColumnName("MaDH");
            entity.Property(e => e.AnhBia).HasMaxLength(255);
            entity.Property(e => e.ChatLieuDay).HasMaxLength(50);
            entity.Property(e => e.DuongKinh).HasColumnType("decimal(4, 1)");
            entity.Property(e => e.GiaBan).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.GiaKhuyenMai).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.GioiTinh).HasMaxLength(10);
            entity.Property(e => e.Kinh).HasMaxLength(50);
            entity.Property(e => e.MaLm).HasColumnName("MaLM");
            entity.Property(e => e.MaTh).HasColumnName("MaTH");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PhongCach).HasMaxLength(20);
            entity.Property(e => e.TenDh)
                .HasMaxLength(200)
                .HasColumnName("TenDH");
            entity.Property(e => e.TrangThai).HasDefaultValue(1);

            entity.HasOne(d => d.MaLmNavigation).WithMany(p => p.DongHos)
                .HasForeignKey(d => d.MaLm)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DongHo_LoaiMay");

            entity.HasOne(d => d.MaThNavigation).WithMany(p => p.DongHos)
                .HasForeignKey(d => d.MaTh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DongHo_ThuongHieu");
        });

        modelBuilder.Entity<HinhAnh>(entity =>
        {
            entity.HasKey(e => e.MaAnh).HasName("PK__HinhAnh__356240DFC0528F21");

            entity.ToTable("HinhAnh");

            entity.Property(e => e.DuongDan).HasMaxLength(255);
            entity.Property(e => e.MaDh).HasColumnName("MaDH");

            entity.HasOne(d => d.MaDhNavigation).WithMany(p => p.HinhAnhs)
                .HasForeignKey(d => d.MaDh)
                .HasConstraintName("FK_HinhAnh_DongHo");
        });

        modelBuilder.Entity<KhachHang>(entity =>
        {
            entity.HasKey(e => e.MaKh).HasName("PK__KhachHan__2725CF1EEBFDC8AB");

            entity.ToTable("KhachHang");

            entity.HasIndex(e => e.Email, "UQ__KhachHan__A9D105349343336F").IsUnique();

            entity.Property(e => e.MaKh).HasColumnName("MaKH");
            entity.Property(e => e.DiaChi).HasMaxLength(255);
            entity.Property(e => e.DienThoai)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.MatKhauHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NgayDangKy)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TrangThai).HasDefaultValue(1);
        });

        modelBuilder.Entity<LichSuDon>(entity =>
        {
            entity.HasKey(e => e.MaLs);

            entity.ToTable("LichSuDon");

            entity.Property(e => e.MaLs).HasColumnName("MaLS");
            entity.Property(e => e.ThoiGian)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.MaDonNavigation).WithMany(p => p.LichSuDons)
                .HasForeignKey(d => d.MaDon)
                .HasConstraintName("FK_LichSuDon_DonHang");
        });

        modelBuilder.Entity<LoaiMay>(entity =>
        {
            entity.HasKey(e => e.MaLm).HasName("PK__LoaiMay__2725C7746EAEBB92");

            entity.ToTable("LoaiMay");

            entity.HasIndex(e => e.TenLm, "UQ__LoaiMay__4CF9A46F7FBF03B4").IsUnique();

            entity.Property(e => e.MaLm).HasColumnName("MaLM");
            entity.Property(e => e.TenLm)
                .HasMaxLength(50)
                .HasColumnName("TenLM");
            entity.Property(e => e.TrangThai).HasDefaultValue(1);
        });

        modelBuilder.Entity<MaGiamGium>(entity =>
        {
            entity.HasKey(e => e.MaGg);

            entity.HasIndex(e => e.Ma, "UQ_MaGiamGia_Ma").IsUnique();

            entity.Property(e => e.MaGg).HasColumnName("MaGG");
            entity.Property(e => e.DonToiThieu).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.GiaTri).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.HetHan).HasColumnType("datetime");
            entity.Property(e => e.LoaiGiam).HasMaxLength(3);
            entity.Property(e => e.Ma).HasMaxLength(30);
            entity.Property(e => e.TrangThai).HasDefaultValue(1);
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.MaNv).HasName("PK__NhanVien__2725D70AD3F5A083");

            entity.ToTable("NhanVien");

            entity.HasIndex(e => e.Email, "UQ__NhanVien__A9D10534024720CF").IsUnique();

            entity.Property(e => e.MaNv).HasColumnName("MaNV");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.MatKhauHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TrangThai).HasDefaultValue(1);
            entity.Property(e => e.VaiTro)
                .HasMaxLength(20)
                .HasDefaultValue("NhanVien");
        });

        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            entity.HasKey(e => e.MaTk);

            entity.ToTable("TaiKhoan");

            entity.HasIndex(e => e.TenDangNhap, "UQ_TaiKhoan_TenDangNhap").IsUnique();

            entity.Property(e => e.MaTk).HasColumnName("MaTK");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.MatKhauHash).HasMaxLength(200);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TenDangNhap).HasMaxLength(50);
            entity.Property(e => e.TrangThai).HasDefaultValue(1);
            entity.Property(e => e.VaiTro)
                .HasMaxLength(20)
                .HasDefaultValue("KhachHang");
        });

        modelBuilder.Entity<ThuongHieu>(entity =>
        {
            entity.HasKey(e => e.MaTh).HasName("PK__ThuongHi__27250075713A7C25");

            entity.ToTable("ThuongHieu");

            entity.HasIndex(e => e.TenTh, "UQ__ThuongHi__4CF9E74A1ACE636A").IsUnique();

            entity.Property(e => e.MaTh).HasColumnName("MaTH");
            entity.Property(e => e.TenTh)
                .HasMaxLength(100)
                .HasColumnName("TenTH");
            entity.Property(e => e.TrangThai).HasDefaultValue(1);
        });

        modelBuilder.Entity<YeuThich>(entity =>
        {
            entity.HasKey(e => new { e.MaTk, e.MaDh });

            entity.ToTable("YeuThich");

            entity.Property(e => e.MaTk).HasColumnName("MaTK");
            entity.Property(e => e.MaDh).HasColumnName("MaDH");
            entity.Property(e => e.NgayThem)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.MaDhNavigation).WithMany(p => p.YeuThiches)
                .HasForeignKey(d => d.MaDh)
                .HasConstraintName("FK_YeuThich_DongHo");

            entity.HasOne(d => d.MaTkNavigation).WithMany(p => p.YeuThiches)
                .HasForeignKey(d => d.MaTk)
                .HasConstraintName("FK_YeuThich_TaiKhoan");
        });

        modelBuilder.Entity<YeuCauHoan>(entity =>
        {
            entity.HasKey(e => e.MaYc);

            entity.ToTable("YeuCauHoan");

            entity.HasIndex(e => e.MaDon, "UQ_YeuCauHoan_Don").IsUnique();

            entity.Property(e => e.MaYc).HasColumnName("MaYC");
            entity.Property(e => e.MaTk).HasColumnName("MaTK");
            entity.Property(e => e.LyDo).HasMaxLength(100);
            entity.Property(e => e.MoTa).HasMaxLength(1000);
            entity.Property(e => e.PhanHoi).HasMaxLength(500);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NgayXuLy).HasColumnType("datetime");

            entity.HasOne<DonHang>().WithMany().HasForeignKey(e => e.MaDon);
            entity.HasOne<TaiKhoan>().WithMany().HasForeignKey(e => e.MaTk);
        });

        modelBuilder.Entity<LoaiKhachHang>(entity =>
        {
            entity.HasKey(e => e.MaLoaiKh);

            entity.ToTable("LoaiKhachHang");

            entity.HasIndex(e => e.TenLoai, "UQ_LoaiKhachHang_Ten").IsUnique();

            entity.Property(e => e.MaLoaiKh).HasColumnName("MaLoaiKH");
            entity.Property(e => e.TenLoai).HasMaxLength(50);
            entity.Property(e => e.MoTa).HasMaxLength(200);
        });

        modelBuilder.Entity<PhanLoaiKhachHang>(entity =>
        {
            entity.HasKey(e => e.MaTk);

            entity.ToTable("PhanLoaiKhachHang");

            entity.Property(e => e.MaTk).HasColumnName("MaTK").ValueGeneratedNever();
            entity.Property(e => e.MaLoaiKh).HasColumnName("MaLoaiKH");

            entity.HasOne<TaiKhoan>().WithMany().HasForeignKey(e => e.MaTk).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<LoaiKhachHang>().WithMany().HasForeignKey(e => e.MaLoaiKh);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
