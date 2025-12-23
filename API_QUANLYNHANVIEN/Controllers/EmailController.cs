using API_QUANLYNHANVIEN.Data;
using API_QUANLYNHANVIEN.Models.Entities;
using API_QUANLYNHANVIEN.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_QUANLYNHANVIEN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.HrManager)]
    public class EmailController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public EmailController(ApplicationDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // GET: api/Email?maNhanVien=1
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int? maNhanVien)
        {
            var query = _context.Emails.AsQueryable();

            if (maNhanVien.HasValue)
                query = query.Where(e => e.MaNhanVien == maNhanVien.Value);

            var list = await query
                .OrderByDescending(e => e.ThoiDiemGui)
                .ToListAsync();

            return Ok(list);
        }

        public class GuiEmailRequest
        {
            public int? MaNhanVien { get; set; }
            public string EmailNhan { get; set; } = null!;
            public string TieuDe { get; set; } = null!;
            public string NoiDung { get; set; } = null!;
            public bool IsHtml { get; set; } = false;
        }

        // POST: api/Email/gui
        [HttpPost("gui")]
        public async Task<IActionResult> GuiEmail([FromBody] GuiEmailRequest req)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var email = await _emailService.GuiEmailAsync(
                req.MaNhanVien,
                req.EmailNhan,
                req.TieuDe,
                req.NoiDung,
                req.IsHtml);

            // TODO: ghi NhatKyKiemTra nếu bạn muốn

            return Ok(email);
        }
    }
}
