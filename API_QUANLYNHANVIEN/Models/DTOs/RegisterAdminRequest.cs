namespace API_QUANLYNHANVIEN.Models.DTOs
{
    public class RegisterAdminRequest
    {
        public string TenDangNhap { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;

        // Mã vai trò (liên kết với bảng VaiTro)
        public int MaVaiTro { get; set; }
    }
}
