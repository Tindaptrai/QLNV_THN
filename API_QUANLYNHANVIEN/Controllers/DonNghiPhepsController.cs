using API_QUANLYNHANVIEN.Data;
using API_QUANLYNHANVIEN.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_QUANLYNHANVIEN.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // yêu cầu có token cho tất cả action
    public class DonNghiPhepsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DonNghiPhepsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================== LẤY DANH SÁCH ĐƠN ==================
        // GET: api/DonNghiPheps?maNhanVien=1&trangThai=DaDuyet
        // - Nhân viên: chỉ truyền maNhanVien = chính mình (tuỳ frontend kiểm soát)
        // - Admin/HR: có thể xem tất cả hoặc lọc theo nhân viên / trạng thái
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] int? maNhanVien,
            [FromQuery] string? trangThai)
        {
            var query = _context.DonXinNghiPheps
                .Include(d => d.NhanVien)
                .Include(d => d.AdminDuyet)
                .AsQueryable();

            if (maNhanVien.HasValue)
                query = query.Where(d => d.MaNhanVien == maNhanVien.Value);

            if (!string.IsNullOrWhiteSpace(trangThai))
                query = query.Where(d => d.TrangThai == trangThai);

            var data = await query
                .OrderByDescending(d => d.NgayTao)
                .ToListAsync();

            return Ok(data);
        }

        // ================== LẤY 1 ĐƠN THEO ID ==================
        // GET: api/DonNghiPheps/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var don = await _context.DonXinNghiPheps
                .Include(d => d.NhanVien)
                .Include(d => d.AdminDuyet)
                .FirstOrDefaultAsync(d => d.MaDon == id);

            if (don == null) return NotFound();

            return Ok(don);
        }

        // ================== NHÂN VIÊN GỬI ĐƠN ==================
        // POST: api/DonNghiPheps
        // Cho phép: Nhân viên + HR/Manager + Admin
        [HttpPost]
        [Authorize(Roles = RoleNames.NhanVien + "," + RoleNames.HrManager + "," + RoleNames.Admin)]
        public async Task<IActionResult> Create([FromBody] DonXinNghiPhep request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (request.NgayKetThuc.Date < request.NgayBatDau.Date)
                return BadRequest("Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu.");

            var nv = await _context.NhanViens.FindAsync(request.MaNhanVien);
            if (nv == null)
                return NotFound("Không tìm thấy nhân viên.");

            var don = new DonXinNghiPhep
            {
                MaNhanVien = request.MaNhanVien,
                NgayBatDau = request.NgayBatDau.Date,
                NgayKetThuc = request.NgayKetThuc.Date,
                LyDo = request.LyDo?.Trim() ?? string.Empty,
                TrangThai = "ChoDuyet",
                NgayTao = DateTime.Now
            };

            _context.DonXinNghiPheps.Add(don);
            await _context.SaveChangesAsync();

            // trả về đơn vừa tạo
            return CreatedAtAction(nameof(GetById), new { id = don.MaDon }, don);
        }

        // ================== DUYỆT ĐƠN ==================
        // PUT: api/DonNghiPheps/5/approve?adminId=1
        // Chỉ Admin + HR/Manager được duyệt
        // RÀNG BUỘC: 1 NV / 1 THÁNG chỉ tối đa 3 đơn được DUYỆT
        [HttpPut("{id:int}/approve")]
        [Authorize(Roles = RoleNames.Admin + "," + RoleNames.HrManager)]
        public async Task<IActionResult> Approve(int id, [FromQuery] int adminId)
        {
            var don = await _context.DonXinNghiPheps.FindAsync(id);
            if (don == null) return NotFound();

            var year = don.NgayBatDau.Year;
            var month = don.NgayBatDau.Month;

            // Đếm số đơn đã DUYỆT trong tháng đó của nhân viên
            var soDonDaDuyetTrongThang = await _context.DonXinNghiPheps
                .Where(d =>
                    d.MaNhanVien == don.MaNhanVien &&
                    d.TrangThai == "DaDuyet" &&
                    d.NgayBatDau.Year == year &&
                    d.NgayBatDau.Month == month)
                .CountAsync();

            if (soDonDaDuyetTrongThang >= 3)
            {
                return BadRequest("Nhân viên này đã có 3 đơn nghỉ phép được duyệt trong tháng. Không thể duyệt thêm.");
            }

            don.TrangThai = "DaDuyet";
            don.AdminDuyetId = adminId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ================== TỪ CHỐI ĐƠN ==================
        // PUT: api/DonNghiPheps/5/reject?adminId=1
        [HttpPut("{id:int}/reject")]
        [Authorize(Roles = RoleNames.Admin + "," + RoleNames.HrManager)]
        public async Task<IActionResult> Reject(int id, [FromQuery] int adminId)
        {
            var don = await _context.DonXinNghiPheps.FindAsync(id);
            if (don == null) return NotFound();

            don.TrangThai = "TuChoi";
            don.AdminDuyetId = adminId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ================== XOÁ ĐƠN ==================
        // DELETE: api/DonNghiPheps/5
        // Thường chỉ Admin/HR được xoá
        [HttpDelete("{id:int}")]
        [Authorize(Roles = RoleNames.Admin + "," + RoleNames.HrManager)]
        public async Task<IActionResult> Delete(int id)
        {
            var don = await _context.DonXinNghiPheps.FindAsync(id);
            if (don == null) return NotFound();

            _context.DonXinNghiPheps.Remove(don);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
