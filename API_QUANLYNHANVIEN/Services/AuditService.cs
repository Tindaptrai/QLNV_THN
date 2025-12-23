using API_QUANLYNHANVIEN.Data;
using API_QUANLYNHANVIEN.Models.Entities;
using System.Security.Claims;

namespace API_QUANLYNHANVIEN.Services
{
    public class AuditService
    {
        private readonly ApplicationDbContext _context;

        public AuditService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task GhiNhatKyAsync(int adminId, string hanhDong)
        {
            var log = new NhatKyKiemTra
            {
                AdminID = adminId,
                HanhDong = hanhDong,
                ThoiDiemTao = DateTime.Now
            };

            _context.NhatKyKiemTras.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task GhiNhatKyAsync(ClaimsPrincipal user, string hanhDong)
        {
            var claim = user.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null) return;

            if (int.TryParse(claim.Value, out var adminId))
            {
                await GhiNhatKyAsync(adminId, hanhDong);
            }
        }
    }
}
