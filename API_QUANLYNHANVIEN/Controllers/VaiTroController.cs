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
    public class VaiTroController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VaiTroController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.VaiTros.ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var vt = await _context.VaiTros.FindAsync(id);
            if (vt == null) return NotFound();
            return Ok(vt);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VaiTro vt)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.VaiTros.Add(vt);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = vt.MaVaiTro }, vt);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] VaiTro vt)
        {
            if (id != vt.MaVaiTro) return BadRequest();

            _context.Entry(vt).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var vt = await _context.VaiTros.FindAsync(id);
            if (vt == null) return NotFound();

            _context.VaiTros.Remove(vt);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
