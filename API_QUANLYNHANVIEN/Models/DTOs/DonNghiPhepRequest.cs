namespace API_QUANLYNHANVIEN.Models.DTOs
{
    public class DonNghiPhepRequest
    {
        public int MaNhanVien { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string? LoaiNghi { get; set; }
        public string LyDo { get; set; } = null!;
    }
}
