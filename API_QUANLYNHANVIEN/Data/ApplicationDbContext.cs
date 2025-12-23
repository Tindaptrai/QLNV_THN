using Microsoft.EntityFrameworkCore;
using API_QUANLYNHANVIEN.Models.Entities;

namespace API_QUANLYNHANVIEN.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<VaiTro> VaiTros { get; set; }
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<PhongBan> PhongBans { get; set; }
        public DbSet<TrangThaiLamViec> TrangThaiLamViecs { get; set; }
        public DbSet<CaLamViec> CaLamViecs { get; set; }
        public DbSet<LichLamViec> LichLamViecs { get; set; }
        public DbSet<BangLuong> BangLuongs { get; set; }
        public DbSet<EmailEntity> Emails { get; set; }
        public DbSet<NhatKyKiemTra> NhatKyKiemTras { get; set; }
        public DbSet<DonXinNghiPhep> DonXinNghiPheps { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            //  LỊCH LÀM VIỆC – CA LÀM VIỆC – NHÂN VIÊN
            // =========================

            // Khoá chính phức hợp cho LichLamViec (MaNhanVien, NgayLamViec, MaCa)
            modelBuilder.Entity<LichLamViec>()
                .HasKey(x => new { x.MaNhanVien, x.NgayLamViec, x.MaCa });

            // 1 CaLamViec có nhiều LichLamViec
            modelBuilder.Entity<LichLamViec>()
                .HasOne(llv => llv.CaLamViec)
                .WithMany(ca => ca.LichLamViecs)
                .HasForeignKey(llv => llv.MaCa)
                .OnDelete(DeleteBehavior.Cascade);

            // 1 NhanVien có nhiều LichLamViec
            modelBuilder.Entity<LichLamViec>()
                .HasOne(llv => llv.NhanVien)
                .WithMany(nv => nv.LichLamViecs)
                .HasForeignKey(llv => llv.MaNhanVien)
                .OnDelete(DeleteBehavior.Cascade);



            // =========================
            //  NHÂN VIÊN – PHÒNG BAN
            // =========================
            modelBuilder.Entity<NhanVien>()
                .HasOne(nv => nv.PhongBan)
                .WithMany(pb => pb.NhanViens)
                .HasForeignKey(nv => nv.MaPhongBan)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            //  NHÂN VIÊN – VAI TRÒ
            // =========================
            modelBuilder.Entity<NhanVien>()
                .HasOne(nv => nv.VaiTro)
                .WithMany(vt => vt.NhanViens)
                .HasForeignKey(nv => nv.MaVaiTro)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            //  NHÂN VIÊN – BẢNG LƯƠNG
            // =========================

            // Unique (MaNhanVien, Nam, Thang) cho BangLuong
            modelBuilder.Entity<BangLuong>()
                .HasIndex(b => new { b.MaNhanVien, b.Nam, b.Thang })
                .IsUnique();

            modelBuilder.Entity<BangLuong>()
                .HasOne(b => b.NhanVien)
                .WithMany(nv => nv.BangLuongs)
                .HasForeignKey(b => b.MaNhanVien)
                .OnDelete(DeleteBehavior.Cascade);

            // =========================
            //  NHÂN VIÊN – EMAIL (optional)
            // =========================
            modelBuilder.Entity<EmailEntity>()
                .HasOne(e => e.NhanVien)
                .WithMany()                         // NhanVien hiện chưa có ICollection<EmailEntity>
                .HasForeignKey(e => e.MaNhanVien)   // MaNhanVien trong Emails là nullable
                .OnDelete(DeleteBehavior.SetNull);  // Xoá nhân viên thì set null trong Email

            // =========================
            //  ADMIN – NHẬT KÝ KIỂM TRA
            // =========================
            modelBuilder.Entity<NhatKyKiemTra>()
                .HasOne(nk => nk.Admin)
                .WithMany(a => a.NhatKyKiemTras)
                .HasForeignKey(nk => nk.AdminID)
                .OnDelete(DeleteBehavior.Cascade);

            // TrangThaiLamViec hiện chưa có FK trong NhanVien,
            // nên tạm thời vẫn là bảng danh mục độc lập.
            // ĐƠN NGHỈ PHÉP – NHÂN VIÊN
            // ĐƠN NGHỈ PHÉP – NHÂN VIÊN
            // ĐƠN NGHỈ PHÉP – NHÂN VIÊN
            modelBuilder.Entity<DonXinNghiPhep>()
                .HasOne(d => d.NhanVien)
                .WithMany()
                .HasForeignKey(d => d.MaNhanVien)
                .OnDelete(DeleteBehavior.Cascade);

            // ĐƠN NGHỈ PHÉP – ADMIN DUYỆT (optional)
            modelBuilder.Entity<DonXinNghiPhep>()
                .HasOne(d => d.AdminDuyet)
                .WithMany()
                .HasForeignKey(d => d.AdminDuyetId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
