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
    public class PhongBanController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PhongBanController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous] // cho phép client lấy danh mục không cần login
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.PhongBans.ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var pb = await _context.PhongBans.FindAsync(id);
            if (pb == null) return NotFound();
            return Ok(pb);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PhongBan pb)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.PhongBans.Add(pb);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = pb.MaPhongBan }, pb);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PhongBan pb)
        {
            if (id != pb.MaPhongBan) return BadRequest();

            _context.Entry(pb).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var pb = await _context.PhongBans.FindAsync(id);
            if (pb == null) return NotFound();

            _context.PhongBans.Remove(pb);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
