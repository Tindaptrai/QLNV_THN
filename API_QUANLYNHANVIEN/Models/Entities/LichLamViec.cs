using System.Text.Json.Serialization;

namespace API_QUANLYNHANVIEN.Models.Entities
{
    public class LichLamViec
    {
        public int MaNhanVien { get; set; }
        public DateTime NgayLamViec { get; set; }
        public int MaCa { get; set; }

        [JsonIgnore]
        public NhanVien? NhanVien { get; set; }

        [JsonIgnore]
        public CaLamViec? CaLamViec { get; set; }

        public string? GhiChu { get; set; }
    }
}
