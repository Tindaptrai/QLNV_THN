using API_QUANLYNHANVIEN.Data;
using API_QUANLYNHANVIEN.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace API_QUANLYNHANVIEN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.HrManager)]
    public class AuditController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuditController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Audit?adminId=1&from=2025-11-01&to=2025-11-30&keyword=tạo
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int? adminId,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to,
            [FromQuery] string? keyword)
        {
            var query = _context.NhatKyKiemTras
                .Include(a => a.Admin)
                .AsQueryable();

            if (adminId.HasValue)
                query = query.Where(a => a.AdminID == adminId.Value);

            if (from.HasValue)
                query = query.Where(a => a.ThoiDiemTao >= from.Value);

            if (to.HasValue)
                query = query.Where(a => a.ThoiDiemTao <= to.Value);

            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(a => a.HanhDong != null &&
                                         a.HanhDong.Contains(keyword));

            var list = await query
                .OrderByDescending(a => a.ThoiDiemTao)
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/Audit/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var audit = await _context.NhatKyKiemTras
                .Include(a => a.Admin)
                .FirstOrDefaultAsync(a => a.AuditId == id);

            if (audit == null) return NotFound();
            return Ok(audit);
        }

        // POST: api/Audit
        // Các controller khác có thể gọi API này để ghi log
        public class CreateAuditRequest
        {
            public string HanhDong { get; set; } = null!;
            public int? AdminId { get; set; }  // nếu null sẽ lấy từ token
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAuditRequest req)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            int adminId;

            if (req.AdminId.HasValue)
            {
                adminId = req.AdminId.Value;
            }
            else
            {
                // Lấy AdminID từ JWT token (ClaimTypes.NameIdentifier)
                var claim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (claim == null) return Unauthorized();

                adminId = int.Parse(claim.Value);
            }

            var audit = new NhatKyKiemTra
            {
                AdminID = adminId,
                HanhDong = req.HanhDong,
                ThoiDiemTao = DateTime.Now
            };

            _context.NhatKyKiemTras.Add(audit);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = audit.AuditId }, audit);
        }
    }
}
