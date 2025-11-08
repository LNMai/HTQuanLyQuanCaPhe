using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HTQuanLyQuanCaPhe.Models;

public partial class HERMOSACAFEContext : DbContext
{
    public HERMOSACAFEContext()
    {
    }

    public HERMOSACAFEContext(DbContextOptions<HERMOSACAFEContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ChiTietHd> ChiTietHds { get; set; }

    public virtual DbSet<DanhMucSp> DanhMucSps { get; set; }

    public virtual DbSet<HoaDon> HoaDons { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    public virtual DbSet<KhachHang> KhachHangs { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = config.GetConnectionString("HermosaCafeContext");
            optionsBuilder.UseSqlServer(connectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChiTietHd>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.ToTable("ChiTietHD");

            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.SoHd).HasColumnName("SoHD");
            entity.Property(e => e.MaSp).HasColumnName("MaSP");
            entity.Property(e => e.ThanhTien).HasColumnType("decimal(18, 2)");

            // ⚡ Thêm cấu hình quan hệ chính xác
            entity.HasOne(d => d.SoHdNavigation)
                .WithMany(p => p.ChiTietHds)
                .HasForeignKey(d => d.SoHd)
                .HasConstraintName("FK_ChiTietHD_HoaDon");

            entity.HasOne(d => d.MaSpNavigation)
                .WithMany(p => p.ChiTietHds)
                .HasForeignKey(d => d.MaSp)
                .HasConstraintName("FK_ChiTietHD_SanPham");
        });


        modelBuilder.Entity<DanhMucSp>(entity =>
        {
            entity.HasKey(e => e.MaDm).HasName("PK__DanhMucS__2725866E65671B26");

            entity.ToTable("DanhMucSP");

            entity.HasIndex(e => e.TenDm, "UQ__DanhMucS__4CF9655924B1BC73").IsUnique();

            entity.Property(e => e.MaDm).HasColumnName("MaDM");
            entity.Property(e => e.MoTa).HasMaxLength(200);
            entity.Property(e => e.TenDm)
                .HasMaxLength(50)
                .HasColumnName("TenDM");
        });

        modelBuilder.Entity<HoaDon>(entity =>
        {
            entity.HasKey(e => e.SoHd).HasName("PK__HoaDon__BC3CAB5781EACBE2");

            entity.ToTable("HoaDon");

            entity.Property(e => e.SoHd).HasColumnName("SoHD");
            entity.Property(e => e.MaNv).HasColumnName("MaNV");
            entity.Property(e => e.NgayBan)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TongTien)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.MaNvNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.MaNv)
                .HasConstraintName("FK__HoaDon__MaNV__571DF1D5");
            entity.Property(e => e.DiaChiNhan)
                  .HasMaxLength(200)
                  .HasColumnName("DiaChiNhan");
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.MaNv).HasName("PK__NhanVien__2725D70A2166159E");

            entity.ToTable("NhanVien");

            entity.Property(e => e.MaNv).HasColumnName("MaNV");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.MaTk).HasColumnName("MaTK");
            entity.Property(e => e.Sdt)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SDT");
            entity.Property(e => e.SoCccd)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SoCCCD");
            entity.Property(e => e.SoTknh)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("SoTKNH");
            entity.Property(e => e.TaiKhoanNh)
                .HasMaxLength(100)
                .HasColumnName("TaiKhoanNH");

            entity.HasOne(d => d.MaTkNavigation).WithMany(p => p.NhanViens)
                .HasForeignKey(d => d.MaTk)
                .HasConstraintName("FK__NhanVien__MaTK__4D94879B");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.MaSp).HasName("PK__SanPham__2725081C67358106");

            entity.ToTable("SanPham");

            entity.Property(e => e.MaSp).HasColumnName("MaSP");
            entity.Property(e => e.Anh).HasMaxLength(255);
            entity.Property(e => e.Gia).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MaDm).HasColumnName("MaDM");
            entity.Property(e => e.TenSp)
                .HasMaxLength(100)
                .HasColumnName("TenSP");

            entity.HasOne(d => d.MaDmNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.MaDm)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SanPham__MaDM__5441852A");
        });

        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            entity.HasKey(e => e.MaTk).HasName("PK__TaiKhoan__27250070B667DE61");

            entity.ToTable("TaiKhoan");

            entity.HasIndex(e => e.TenDangNhap, "UQ__TaiKhoan__55F68FC0E235CB0F").IsUnique();

            entity.Property(e => e.MaTk).HasColumnName("MaTK");
            entity.Property(e => e.MatKhau).HasMaxLength(100);
            entity.Property(e => e.TenDangNhap).HasMaxLength(50);
            entity.Property(e => e.VaiTro).HasMaxLength(20);
        });
        modelBuilder.Entity<KhachHang>(entity =>
        {
            entity.HasKey(e => e.MaKH).HasName("PK__KhachHang__MaKH");
            entity.ToTable("KhachHang"); // 👈 CHÌA KHÓA ở đây: đặt tên đúng bảng SQL

            entity.Property(e => e.MaKH).HasColumnName("MaKH");
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.SDT)
                  .HasMaxLength(15)
                  .IsUnicode(false)
                  .HasColumnName("SDT");
        });


        OnModelCreatingPartial(modelBuilder);
    }


    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
