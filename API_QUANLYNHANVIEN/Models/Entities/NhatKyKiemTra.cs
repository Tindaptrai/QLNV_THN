using System.ComponentModel.DataAnnotations;

namespace API_QUANLYNHANVIEN.Models.Entities
{
    public class NhatKyKiemTra
    {
        [Key]                      // KHÓA CHÍNH
        public int AuditId { get; set; }

        public int AdminID { get; set; }
        public Admin? Admin { get; set; }
        public string? HanhDong { get; set; }
        public DateTime ThoiDiemTao { get; set; }
    }
}
