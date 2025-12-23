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
    public class CaLamViecController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public class CaLamViecCreateRequest
        {
            public string TenCa { get; set; } = null!;
            public bool TangCaToi21h { get; set; } = false;
        }
        public CaLamViecController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.CaLamViecs.ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ca = await _context.CaLamViecs.FindAsync(id);
            if (ca == null) return NotFound();
            return Ok(ca);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CaLamViecCreateRequest model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var ca = new CaLamViec
            {
                TenCa = model.TenCa,
                GioBatDau = new TimeSpan(8, 30, 0),
                GioKetThuc = model.TangCaToi21h
                    ? new TimeSpan(21, 0, 0)
                    : new TimeSpan(16, 30, 0)
            };

            _context.CaLamViecs.Add(ca);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = ca.MaCa }, ca);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CaLamViec ca)
        {
            if (id != ca.MaCa) return BadRequest();

            _context.Entry(ca).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ca = await _context.CaLamViecs.FindAsync(id);
            if (ca == null) return NotFound();

            _context.CaLamViecs.Remove(ca);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
