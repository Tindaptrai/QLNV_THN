using API_QUANLYNHANVIEN.Models.Entities;

namespace API_QUANLYNHANVIEN.Models.DTOs
{
    public class NhanVienDto
    {
        public int MaNhanVien { get; set; }
        // Mã hiển thị 8 chữ số
        public string MaNhanVienHienThi => MaNhanVien.ToString("D8");
        public string HoTen { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string SoDienThoai { get; set; } = null!;

        public int MaPhongBan { get; set; }
        public string? TenPhongBan { get; set; }

        public int MaVaiTro { get; set; }
        public string? TenVaiTro { get; set; }

        public DateTime NgayTuyenDung { get; set; }
        public DateTime? NgayNghiViec { get; set; }
        public decimal LuongCoBan { get; set; }
        public bool IsActive { get; set; }

        public static NhanVienDto FromEntity(NhanVien nv)
        {
            return new NhanVienDto
            {
                MaNhanVien = nv.MaNhanVien,
                HoTen = nv.HoTen,
                Email = nv.Email,
                SoDienThoai = nv.SoDienThoai,
                MaPhongBan = nv.MaPhongBan,
                TenPhongBan = nv.PhongBan?.TenPhongBan,
                MaVaiTro = nv.MaVaiTro,
                TenVaiTro = nv.VaiTro?.TenVaiTro,
                NgayTuyenDung = nv.NgayTuyenDung,
                NgayNghiViec = nv.NgayNghiViec,
                LuongCoBan = nv.LuongCoBan,
                IsActive = nv.IsActive
            };
        }
    }
}
