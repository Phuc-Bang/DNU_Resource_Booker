using Microsoft.EntityFrameworkCore;
using DNUResourceBooker.API.Models;

namespace DNUResourceBooker.API.Data
{
    public class DNUContext : DbContext
    {
        public DNUContext(DbContextOptions<DNUContext> options) : base(options)
        {
        }

        // DbSet cho cac bang
        public DbSet<VaiTro> VaiTros { get; set; }
        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<LoaiTaiNguyen> LoaiTaiNguyens { get; set; }
        public DbSet<TaiNguyen> TaiNguyens { get; set; }
        public DbSet<LichTaiNguyen> LichTaiNguyens { get; set; }
        public DbSet<SystemSettings> SystemSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cau hinh cho bang VaiTro
            modelBuilder.Entity<VaiTro>(entity =>
            {
                entity.HasKey(e => e.VaiTroId);
                entity.Property(e => e.TenVaiTro).IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.TenVaiTro).IsUnique();
            });

            // Cau hinh cho bang NguoiDung
            modelBuilder.Entity<NguoiDung>(entity =>
            {
                entity.HasKey(e => e.NguoiDungId);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.MatKhauHash).IsRequired().HasMaxLength(255);
                entity.Property(e => e.HoTen).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Email).IsUnique();
                
                // Relationship voi VaiTro
                entity.HasOne(e => e.VaiTro)
                      .WithMany(e => e.NguoiDungs)
                      .HasForeignKey(e => e.VaiTroId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Cau hinh cho bang LoaiTaiNguyen
            modelBuilder.Entity<LoaiTaiNguyen>(entity =>
            {
                entity.HasKey(e => e.LoaiTaiNguyenId);
                entity.Property(e => e.TenLoai).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.TenLoai).IsUnique();
            });

            // Cau hinh cho bang TaiNguyen
            modelBuilder.Entity<TaiNguyen>(entity =>
            {
                entity.HasKey(e => e.TaiNguyenId);
                entity.Property(e => e.TenTaiNguyen).IsRequired().HasMaxLength(200);
                
                // Relationship voi LoaiTaiNguyen
                entity.HasOne(e => e.LoaiTaiNguyen)
                      .WithMany(e => e.TaiNguyens)
                      .HasForeignKey(e => e.LoaiTaiNguyenId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Cau hinh cho bang LichTaiNguyen
            modelBuilder.Entity<LichTaiNguyen>(entity =>
            {
                entity.HasKey(e => e.LichTaiNguyenId);
                entity.Property(e => e.TrangThaiDatCho).IsRequired().HasMaxLength(20);
                
                // Check constraint cho TrangThaiDatCho - su dung ToTable
                entity.ToTable(t => t.HasCheckConstraint("CK_TrangThaiDatCho", 
                    "TrangThaiDatCho IN ('Pending', 'Approved', 'CancelledByUser', 'CancelledByAdmin', 'Completed')"));
                
                // Relationship voi NguoiDung (nguoi dat)
                entity.HasOne(e => e.NguoiDung)
                      .WithMany(e => e.LichTaiNguyens)
                      .HasForeignKey(e => e.NguoiDungId)
                      .OnDelete(DeleteBehavior.Restrict);
                
                // Relationship voi TaiNguyen
                entity.HasOne(e => e.TaiNguyen)
                      .WithMany(e => e.LichTaiNguyens)
                      .HasForeignKey(e => e.TaiNguyenId)
                      .OnDelete(DeleteBehavior.Restrict);
                
                // Relationship voi NguoiDung (nguoi duyet)
                entity.HasOne(e => e.NguoiDuyet)
                      .WithMany()
                      .HasForeignKey(e => e.NguoiDuyetId)
                      .OnDelete(DeleteBehavior.Restrict);
                
                // Index cho truy van hieu qua
                entity.HasIndex(e => new { e.TaiNguyenId, e.ThoiGianBatDau, e.ThoiGianKetThuc });
                entity.HasIndex(e => new { e.NguoiDungId, e.ThoiGianBatDau });
            });

            // Seed data cho VaiTro
            modelBuilder.Entity<VaiTro>().HasData(
                new VaiTro { VaiTroId = 1, TenVaiTro = "Admin", MoTa = "Quan tri vien he thong" },
                new VaiTro { VaiTroId = 2, TenVaiTro = "User", MoTa = "Nguoi dung thong thuong" }
            );

            // Cau hinh cho bang SystemSettings
            modelBuilder.Entity<SystemSettings>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Key).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Value).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(200);
                entity.Property(e => e.Category).HasMaxLength(50);
                entity.Property(e => e.NguoiCapNhat).HasMaxLength(100);
                entity.HasIndex(e => e.Key).IsUnique();
                entity.HasIndex(e => e.Category);
            });

            // Seed data cho LoaiTaiNguyen
            modelBuilder.Entity<LoaiTaiNguyen>().HasData(
                new LoaiTaiNguyen { LoaiTaiNguyenId = 1, TenLoai = "Phong hoc", MoTa = "Phong hoc ly thuyet", Icon = "fas fa-chalkboard" },
                new LoaiTaiNguyen { LoaiTaiNguyenId = 2, TenLoai = "Phong lab", MoTa = "Phong thuc hanh may tinh", Icon = "fas fa-laptop" },
                new LoaiTaiNguyen { LoaiTaiNguyenId = 3, TenLoai = "Phong hop", MoTa = "Phong hop, hoi thao", Icon = "fas fa-users" },
                new LoaiTaiNguyen { LoaiTaiNguyenId = 4, TenLoai = "May chieu", MoTa = "May chieu, thiet bi trinh chieu", Icon = "fas fa-projector" },
                new LoaiTaiNguyen { LoaiTaiNguyenId = 5, TenLoai = "Laptop", MoTa = "Laptop, may tinh xach tay", Icon = "fas fa-laptop" }
            );
        }
    }
} 