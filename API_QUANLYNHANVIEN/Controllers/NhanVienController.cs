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
    public class NhanVienController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public NhanVienController(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task GhiNhatKyAsync(string hanhDong)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null) return;

            var adminId = int.Parse(claim.Value);
            _context.NhatKyKiemTras.Add(new NhatKyKiemTra
            {
                AdminID = adminId,
                HanhDong = hanhDong,
                ThoiDiemTao = DateTime.Now
            });

            await _context.SaveChangesAsync();
        }

        // GET: api/NhanVien?phongBanId=1&vaiTroId=2&isActive=true
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int? phongBanId,
            [FromQuery] int? vaiTroId,
            [FromQuery] bool? isActive)
        {
            var query = _context.NhanViens
                .Include(n => n.PhongBan)
                .Include(n => n.VaiTro)
                .AsQueryable();

            if (phongBanId.HasValue)
                query = query.Where(n => n.MaPhongBan == phongBanId.Value);
            if (vaiTroId.HasValue)
                query = query.Where(n => n.MaVaiTro == vaiTroId.Value);
            if (isActive.HasValue)
                query = query.Where(n => n.IsActive == isActive.Value);

            var result = await query.ToListAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var nv = await _context.NhanViens
                .Include(n => n.PhongBan)
                .Include(n => n.VaiTro)
                .FirstOrDefaultAsync(n => n.MaNhanVien == id);

            if (nv == null) return NotFound();
            return Ok(nv);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] NhanVien nv)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 1. Kiểm tra trùng ID (cho chắc)
            bool exists = await _context.NhanViens
                .AnyAsync(x => x.MaNhanVien == nv.MaNhanVien);

            if (exists)
            {
                return BadRequest($"Mã nhân viên {nv.MaNhanVien} đã tồn tại.");
            }

            // 2. Mở transaction để SET IDENTITY_INSERT an toàn
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Cho phép chèn explicit value vào identity column
                await _context.Database.ExecuteSqlRawAsync(
                    "SET IDENTITY_INSERT [dbo].[NhanViens] ON;");

                _context.NhanViens.Add(nv);
                await _context.SaveChangesAsync();

                await _context.Database.ExecuteSqlRawAsync(
                    "SET IDENTITY_INSERT [dbo].[NhanViens] OFF;");

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                // Đảm bảo OFF trong trường hợp lỗi (best effort)
                await _context.Database.ExecuteSqlRawAsync(
                    "SET IDENTITY_INSERT [dbo].[NhanViens] OFF;");
                throw;
            }

            await GhiNhatKyAsync(
                $"Thêm nhân viên mới: {nv.HoTen} (ID={nv.MaNhanVien})");

            return CreatedAtAction(nameof(GetById), new { id = nv.MaNhanVien }, nv);
        }




        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] NhanVien nv)
        {
            if (id != nv.MaNhanVien) return BadRequest();

            _context.Entry(nv).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                await GhiNhatKyAsync($"Cập nhật nhân viên: {nv.HoTen} (ID={nv.MaNhanVien})");
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.NhanViens.Any(e => e.MaNhanVien == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // Soft delete: chỉ set IsActive = false
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var nv = await _context.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();

            nv.IsActive = false;
            await _context.SaveChangesAsync();

            await GhiNhatKyAsync($"Xoá (soft delete) nhân viên: {nv.HoTen} (ID={nv.MaNhanVien})");

            return NoContent();
        }
    }
}
