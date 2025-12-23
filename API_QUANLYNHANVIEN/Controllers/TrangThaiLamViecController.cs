using API_QUANLYNHANVIEN.Data;
using API_QUANLYNHANVIEN.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_QUANLYNHANVIEN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.HrManager)]
    public class TrangThaiLamViecController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TrangThaiLamViecController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.TrangThaiLamViecs.ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var tt = await _context.TrangThaiLamViecs.FindAsync(id);
            if (tt == null) return NotFound();
            return Ok(tt);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TrangThaiLamViec tt)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.TrangThaiLamViecs.Add(tt);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = tt.MaTrangThai }, tt);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TrangThaiLamViec tt)
        {
            if (id != tt.MaTrangThai) return BadRequest();

            _context.Entry(tt).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var tt = await _context.TrangThaiLamViecs.FindAsync(id);
            if (tt == null) return NotFound();

            _context.TrangThaiLamViecs.Remove(tt);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
