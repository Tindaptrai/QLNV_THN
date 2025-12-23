using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace API_QUANLYNHANVIEN.Models.Entities
{
    public class Admin
    {
        [Key]                      // KHÓA CHÍNH
        public int AdminID { get; set; }

        public string TenDangNhap { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public bool IsActive { get; set; }

        // Khóa ngoại tới VaiTro (1: Admin, 2: HR, 3: Manager, ...)
        public int MaVaiTro { get; set; }

        [JsonIgnore]
        public VaiTro? VaiTro { get; set; }

        // Số lần đăng nhập sai liên tiếp
        public int FailedLoginCount { get; set; } = 0;

        // Thời điểm bị khoá, null = không bị khoá
        public DateTime? LockoutEnd { get; set; }

        [JsonIgnore]
        public ICollection<NhatKyKiemTra> NhatKyKiemTras { get; set; } = new List<NhatKyKiemTra>();
    }
}
