using API_QUANLYNHANVIEN.Data;
using API_QUANLYNHANVIEN.Models.DTOs;
using API_QUANLYNHANVIEN.Models.Entities;
using API_QUANLYNHANVIEN.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Linq;

// Alias cho BCrypt
using BCryptNet = BCrypt.Net.BCrypt;

namespace API_QUANLYNHANVIEN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        private readonly AuditService _auditService;

        private const int MAX_FAILED_LOGIN = 3;
        private const int LOCKOUT_MINUTES = 15;

        // CHỈ CÁC ROLE ID NÀY ĐƯỢC LOGIN
        // MaVaiTro: 1 = Admin, 2 = HR, 3 = Manager
        private static readonly int[] AllowedRoleIds = new[] { 1, 2, 3 };

        public AuthController(
            ApplicationDbContext context,
            IConfiguration config,
            AuditService auditService)
        {
            _context = context;
            _config = config;
            _auditService = auditService;
        }

        // =========================
        //  ĐĂNG KÝ TÀI KHOẢN (Admin/HR/Manager)
        // =========================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterAdminRequest model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Kiểm tra tên đăng nhập trùng
            var existed = await _context.Admins
                .FirstOrDefaultAsync(a => a.TenDangNhap == model.TenDangNhap);

            if (existed != null)
                return Conflict("Tên đăng nhập đã tồn tại.");

            // Tìm vai trò theo MaVaiTro
            var role = await _context.VaiTros.FindAsync(model.MaVaiTro);
            if (role == null)
            {
                return BadRequest("Vai trò không tồn tại.");
            }

            // Chỉ cho các MaVaiTro trong AllowedRoleIds được tạo tài khoản login
            if (!AllowedRoleIds.Contains(model.MaVaiTro))
            {
                return BadRequest("Chỉ Admin, HR, Manager được phép đăng nhập hệ thống.");
            }

            // Kiểm tra độ mạnh mật khẩu
            if (!IsStrongPassword(model.Password))
            {
                return BadRequest("Mật khẩu phải từ 8 ký tự, có chữ hoa, chữ thường, số và ký tự đặc biệt.");
            }

            // HASH mật khẩu trước khi lưu DB
            var passwordHash = BCryptNet.HashPassword(model.Password);

            var admin = new Admin
            {
                TenDangNhap = model.TenDangNhap,
                Email = model.Email,
                PasswordHash = passwordHash,
                IsActive = true,
                FailedLoginCount = 0,
                LockoutEnd = null,
                MaVaiTro = model.MaVaiTro,
                VaiTro = role
            };

            _context.Admins.Add(admin);
            await _context.SaveChangesAsync();

            // Ghi log với tên role chuẩn
            var canonicalRole = GetCanonicalRoleName(admin);
            await _auditService.GhiNhatKyAsync(
                admin.AdminID,
                $"Tạo tài khoản đăng nhập ({canonicalRole}) cho: {admin.TenDangNhap}");

            return Ok(new
            {
                Message = "Tạo tài khoản đăng nhập thành công.",
                admin.AdminID,
                admin.TenDangNhap,
                admin.Email,
                VaiTro = canonicalRole
            });
        }

        // =========================
        //         ĐĂNG NHẬP
        // =========================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var admin = await _context.Admins
                .Include(a => a.VaiTro)
                .FirstOrDefaultAsync(a => a.TenDangNhap == model.Username && a.IsActive);

            // Không tìm thấy tài khoản
            if (admin == null)
            {
                return Unauthorized("Sai tài khoản hoặc mật khẩu");
            }

            // Check MaVaiTro có nằm trong nhóm được login không
            if (!AllowedRoleIds.Contains(admin.MaVaiTro))
            {
                return Unauthorized("Vai trò của bạn không được phép đăng nhập hệ thống.");
            }

            // 1. Kiểm tra xem có đang bị khoá không
            if (admin.LockoutEnd.HasValue && admin.LockoutEnd.Value > DateTime.Now)
            {
                var seconds = (int)(admin.LockoutEnd.Value - DateTime.Now).TotalSeconds;
                if (seconds < 0) seconds = 0;

                var minutes = seconds / 60;
                return Unauthorized($"Tài khoản đang bị khoá. Thử lại sau khoảng {minutes} phút.");
            }

            // 2. Kiểm tra mật khẩu (VERIFY hash)
            var isPasswordCorrect = BCryptNet.Verify(model.Password, admin.PasswordHash);

            if (!isPasswordCorrect)
            {
                admin.FailedLoginCount++;

                // Nếu sai >= 3 lần -> khoá 15 phút
                if (admin.FailedLoginCount >= MAX_FAILED_LOGIN)
                {
                    admin.LockoutEnd = DateTime.Now.AddMinutes(LOCKOUT_MINUTES);
                    admin.FailedLoginCount = 0; // reset sau khi khoá
                }

                await _context.SaveChangesAsync();

                if (admin.LockoutEnd.HasValue && admin.LockoutEnd.Value > DateTime.Now)
                {
                    return Unauthorized(
                        $"Đăng nhập sai quá {MAX_FAILED_LOGIN} lần. " +
                        $"Tài khoản đã bị khoá {LOCKOUT_MINUTES} phút.");
                }

                return Unauthorized("Sai tài khoản hoặc mật khẩu");
            }

            // 3. Đăng nhập đúng -> reset đếm sai + mở khoá
            admin.FailedLoginCount = 0;
            admin.LockoutEnd = null;
            await _context.SaveChangesAsync();

            var roleName = GetCanonicalRoleName(admin);

            // Ghi nhật ký
            await _auditService.GhiNhatKyAsync(
                admin.AdminID,
                $"Tài khoản {admin.TenDangNhap} ({roleName}) đăng nhập hệ thống");

            // 4. Tạo JWT
            var token = GenerateToken(admin, roleName);
            var jwtSettings = _config.GetSection("JWTKey");
            var expires = DateTime.UtcNow.AddHours(
                double.Parse(jwtSettings["TokenExpiryTimeInHour"]!));

            return Ok(new LoginResponse
            {
                Token = token,
                Username = admin.TenDangNhap,
                ExpiresAt = expires
            });
        }

        // =========================
        //    HÀM CHECK MẬT KHẨU
        // =========================
        private bool IsStrongPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                return false;

            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecial = password.Any(ch => !char.IsLetterOrDigit(ch));

            return hasUpper && hasLower && hasDigit && hasSpecial;
        }

        // =========================
        //   MAP MaVaiTro -> TÊN ROLE CHUẨN
        // =========================
        private string GetCanonicalRoleName(Admin admin)
        {
            return admin.MaVaiTro switch
            {
                1 => RoleNames.Admin,      // Admin
                2 => RoleNames.HrManager,  // HR
                3 => RoleNames.HrManager,  // Manager (chung nhóm HR/Manager)
                _ => admin.VaiTro?.TenVaiTro?.Trim() ?? string.Empty
            };
        }

        // =========================
        //        TẠO JWT TOKEN
        // =========================
        private string GenerateToken(Admin admin, string canonicalRole)
        {
            var jwtSettings = _config.GetSection("JWTKey");
            var secretKey = jwtSettings["Secret"];

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, admin.AdminID.ToString()),
                new Claim(ClaimTypes.Name, admin.TenDangNhap),
                new Claim(ClaimTypes.Email, admin.Email),
            };

            // claim Role dùng tên role CHUẨN, không phụ thuộc DB
            if (!string.IsNullOrWhiteSpace(canonicalRole))
            {
                claims.Add(new Claim(ClaimTypes.Role, canonicalRole));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(
                    double.Parse(jwtSettings["TokenExpiryTimeInHour"]!)),
                Issuer = jwtSettings["ValidIssuer"],
                Audience = jwtSettings["ValidAudience"],
                SigningCredentials = new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256)
            };

            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(tokenDescriptor);
            return handler.WriteToken(token);
        }
    }
}
