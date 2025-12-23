using API_QUANLYNHANVIEN.Models.Entities;

namespace API_QUANLYNHANVIEN.Models.DTOs
{
    public class DonNghiPhepDto
    {
        public int MaDon { get; set; }
        public int MaNhanVien { get; set; }
        public string HoTen { get; set; } = null!;
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string? LoaiNghi { get; set; }
        public string LyDo { get; set; } = null!;
        //public TrangThaiDonNghi TrangThai { get; set; }
        public DateTime NgayTao { get; set; }
        public string? AdminDuyet { get; set; }
        public DateTime? NgayDuyet { get; set; }
    }
}
