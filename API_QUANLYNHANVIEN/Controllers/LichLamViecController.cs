using API_QUANLYNHANVIEN.Data;
using API_QUANLYNHANVIEN.Models.Entities;
using API_QUANLYNHANVIEN.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_QUANLYNHANVIEN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.HrManager)]
    public class LichLamViecController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LichLamViecController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/LichLamViec?from=2025-11-01&to=2025-11-30
        [HttpGet]
        // GET: api/LichLamViec?from=2025-11-01&to=2025-11-30
        [HttpGet]
        public async Task<IActionResult> GetRange(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
            {
            var query = _context.LichLamViecs
                .Include(l => l.NhanVien)
                .Include(l => l.CaLamViec)
                .AsQueryable();

            if (from.HasValue)
                query = query.Where(l => l.NgayLamViec >= from.Value.Date);
            if (to.HasValue)
                query = query.Where(l => l.NgayLamViec <= to.Value.Date);

            var list = await query
                .OrderBy(l => l.NgayLamViec)
                .ThenBy(l => l.MaCa)
                .Select(l => new LichLamViecDto
                {
                    MaNhanVien = l.MaNhanVien,
                    HoTen = l.NhanVien != null ? l.NhanVien.HoTen : $"Mã NV {l.MaNhanVien}",
                    NgayLamViec = l.NgayLamViec,
                    MaCa = l.MaCa,
                    TenCa = l.CaLamViec != null ? l.CaLamViec.TenCa : $"Ca {l.MaCa}",
                    GhiChu = l.GhiChu
                })
                .ToListAsync();

            return Ok(list);
        }


        // GET: api/LichLamViec/2025-11-01/1
        [HttpGet("{ngay}/{maCa}")]
        public async Task<IActionResult> GetByKey(DateTime ngay, int maCa)
        {
            var llv = await _context.LichLamViecs
                .Include(l => l.CaLamViec)
                .FirstOrDefaultAsync(l => l.NgayLamViec == ngay.Date && l.MaCa == maCa);

            if (llv == null) return NotFound();
            return Ok(llv);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LichLamViec llv)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.LichLamViecs.Add(llv);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetByKey),
                new { ngay = llv.NgayLamViec, maCa = llv.MaCa }, llv);
        }

        [HttpPut("{ngay}/{maCa}")]
        public async Task<IActionResult> Update(DateTime ngay, int maCa, [FromBody] LichLamViec llv)
        {
            if (ngay.Date != llv.NgayLamViec.Date || maCa != llv.MaCa)
                return BadRequest("Khóa chính không khớp");

            _context.Entry(llv).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{ngay}/{maCa}")]
        public async Task<IActionResult> Delete(DateTime ngay, int maCa)
        {
            var llv = await _context.LichLamViecs
                .FirstOrDefaultAsync(l => l.NgayLamViec == ngay.Date && l.MaCa == maCa);

            if (llv == null) return NotFound();

            _context.LichLamViecs.Remove(llv);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
