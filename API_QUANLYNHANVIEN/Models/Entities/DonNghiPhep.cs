using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace API_QUANLYNHANVIEN.Models.Entities
{
    public class DonXinNghiPhep
    {
        [Key]
        public int MaDon { get; set; }

        public int MaNhanVien { get; set; }

        [JsonIgnore]
        public NhanVien? NhanVien { get; set; }

        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }

        public string LyDo { get; set; } = null!;

        /// <summary>
        /// "ChoDuyet" / "DaDuyet" / "TuChoi"
        /// </summary>
        public string TrangThai { get; set; } = "ChoDuyet";

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public int? AdminDuyetId { get; set; }

        [JsonIgnore]
        public Admin? AdminDuyet { get; set; }
    }
}
