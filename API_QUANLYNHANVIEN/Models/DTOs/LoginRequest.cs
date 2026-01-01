using System.ComponentModel.DataAnnotations;

namespace API_QUANLYNHANVIEN.Models.DTOs
{
    public class LoginRequest
    {
        // Username: chỉ cho phép chữ/số và . _ - @ (không space, không %, không ký tự lạ)
        [Required(ErrorMessage = "Username là bắt buộc")]
        [StringLength(32, MinimumLength = 3, ErrorMessage = "Username 3-32 ký tự")]
        [RegularExpression(@"^[A-Za-z0-9._@-]{3,32}$",
            ErrorMessage = "Username chỉ gồm chữ/số và . _ - @")]
        public string Username { get; set; } = null!;

        // Password: cho phép chữ/số + một số ký tự đặc biệt phổ biến
        // (Cố tình KHÔNG cho phép '%' để chặn URL-encode kiểu %27, %2f,...)
        [Required(ErrorMessage = "Password là bắt buộc")]
        [StringLength(64, MinimumLength = 8, ErrorMessage = "Password 8-64 ký tự")]
        [RegularExpression(@"^[A-Za-z0-9!@#$\^&*\(\)_+\-=\[\]{};':""\\|,.<>\/\?]{8,64}$",
            ErrorMessage = "Password có ký tự không hợp lệ")]
        public string Password { get; set; } = null!;
    }
}
