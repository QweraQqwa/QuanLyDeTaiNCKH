using Microsoft.EntityFrameworkCore;
using QLDeTaiNCKH.Models;
using System.Reflection.Emit;

namespace QLDeTaiNCKH.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<LinhVuc> LinhVucs { get; set; }
        public DbSet<DotDangKy> DotDangKys { get; set; }
        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<DeTai> DeTais { get; set; }
        public DbSet<ThanhVienDeTai> ThanhVienDeTais { get; set; }
        public DbSet<DanhGia> DanhGias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<ThanhVienDeTai>()
                .HasKey(tv => new { tv.MaDT, tv.MaNguoiDung });

            modelBuilder.Entity<ThanhVienDeTai>()
                .HasOne(tv => tv.DeTai)
                .WithMany(dt => dt.ThanhVienDeTais)
                .HasForeignKey(tv => tv.MaDT)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ThanhVienDeTai>()
                .HasOne(tv => tv.NguoiDung)
                .WithMany(nd => nd.ThanhVienDeTais)
                .HasForeignKey(tv => tv.MaNguoiDung)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}