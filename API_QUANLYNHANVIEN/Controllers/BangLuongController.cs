using API_QUANLYNHANVIEN.Data;
using API_QUANLYNHANVIEN.Models.DTOs;
using API_QUANLYNHANVIEN.Models.Entities;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace API_QUANLYNHANVIEN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.HrManager)]
    public class BangLuongController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BangLuongController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================================================
        // GET: api/BangLuong?maNhanVien=1&nam=2025&thang=11
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] int? maNhanVien,
            [FromQuery] int? nam,
            [FromQuery] int? thang)
        {
            var query = _context.BangLuongs
                .Include(b => b.NhanVien)
                .AsQueryable();

            if (maNhanVien.HasValue) query = query.Where(b => b.MaNhanVien == maNhanVien.Value);
            if (nam.HasValue) query = query.Where(b => b.Nam == nam.Value);
            if (thang.HasValue) query = query.Where(b => b.Thang == thang.Value);

            var list = await query.ToListAsync();
            return Ok(list);
        }

        // =========================================================
        // GET: api/BangLuong/5
        // =========================================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var bl = await _context.BangLuongs
                .Include(b => b.NhanVien)
                .FirstOrDefaultAsync(b => b.MaBangLuong == id);

            if (bl == null) return NotFound();
            return Ok(bl);
        }

        // =========================================================
        // GET: api/BangLuong/export?nam=2025&thang=11&maNhanVien=1
        // - Có thang: xuất Excel lương THEO THÁNG
        // - Không có thang: xuất Excel tổng hợp THEO NĂM (12 tháng + tổng)
        // - Không có maNhanVien: xuất ALL nhân viên
        // =========================================================
        [HttpGet("export")]
        public async Task<IActionResult> ExportExcel(
            [FromQuery] int nam,
            [FromQuery] int? thang,
            [FromQuery] int? maNhanVien)
        {
            if (nam < 2000 || nam > 2100)
                return BadRequest("Năm không hợp lệ.");

            if (thang.HasValue && (thang.Value < 1 || thang.Value > 12))
                return BadRequest("Tháng không hợp lệ (1-12).");

            var query = _context.BangLuongs
                .Include(b => b.NhanVien)
                .AsNoTracking()
                .Where(b => b.Nam == nam)
                .AsQueryable();

            if (thang.HasValue) query = query.Where(b => b.Thang == thang.Value);
            if (maNhanVien.HasValue) query = query.Where(b => b.MaNhanVien == maNhanVien.Value);

            var data = await query
                .OrderBy(b => b.MaNhanVien)
                .ThenBy(b => b.Thang)
                .ToListAsync();

            if (data.Count == 0)
                return NotFound("Không có dữ liệu lương để xuất Excel.");

            using var wb = new XLWorkbook();

            if (thang.HasValue)
            {
                var ws = wb.Worksheets.Add($"Luong_{nam}_{thang.Value:00}");

                ws.Cell(1, 1).Value = "Mã NV";
                ws.Cell(1, 2).Value = "Họ tên";
                ws.Cell(1, 3).Value = "Năm";
                ws.Cell(1, 4).Value = "Tháng";
                ws.Cell(1, 5).Value = "Số ngày làm";
                ws.Cell(1, 6).Value = "Lương/ngày";
                ws.Cell(1, 7).Value = "Tổng lương";

                ws.Range(1, 1, 1, 7).Style.Font.Bold = true;
                ws.Range(1, 1, 1, 7).Style.Fill.BackgroundColor = XLColor.LightGray;

                int row = 2;
                foreach (var x in data)
                {
                    ws.Cell(row, 1).Value = x.MaNhanVien;
                    ws.Cell(row, 2).Value = x.NhanVien?.HoTen ?? "";
                    ws.Cell(row, 3).Value = x.Nam;
                    ws.Cell(row, 4).Value = x.Thang;
                    ws.Cell(row, 5).Value = x.SoNgayLamViec;
                    ws.Cell(row, 6).Value = x.MucLuongTheoNgay;
                    ws.Cell(row, 7).Value = x.TongLuong;
                    row++;
                }

                ws.Column(6).Style.NumberFormat.Format = "#,##0";
                ws.Column(7).Style.NumberFormat.Format = "#,##0";
                ws.Columns().AdjustToContents();
            }
            else
            {
                var ws = wb.Worksheets.Add($"Luong_{nam}");

                ws.Cell(1, 1).Value = "Mã NV";
                ws.Cell(1, 2).Value = "Họ tên";
                for (int m = 1; m <= 12; m++)
                    ws.Cell(1, 2 + m).Value = $"Tháng {m}";
                ws.Cell(1, 15).Value = "Tổng năm";

                ws.Range(1, 1, 1, 15).Style.Font.Bold = true;
                ws.Range(1, 1, 1, 15).Style.Fill.BackgroundColor = XLColor.LightGray;

                var groups = data
                    .GroupBy(x => new { x.MaNhanVien, HoTen = x.NhanVien?.HoTen ?? "" })
                    .OrderBy(g => g.Key.MaNhanVien)
                    .ToList();

                int row = 2;
                foreach (var g in groups)
                {
                    ws.Cell(row, 1).Value = g.Key.MaNhanVien;
                    ws.Cell(row, 2).Value = g.Key.HoTen;

                    decimal totalYear = 0m;

                    for (int m = 1; m <= 12; m++)
                    {
                        var tongThang = g.Where(x => x.Thang == m).Sum(x => x.TongLuong);
                        ws.Cell(row, 2 + m).Value = tongThang;
                        totalYear += tongThang;
                    }

                    ws.Cell(row, 15).Value = totalYear;
                    row++;
                }

                ws.Range(2, 3, row - 1, 15).Style.NumberFormat.Format = "#,##0";
                ws.Columns().AdjustToContents();
            }

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            var bytes = ms.ToArray();

            var fileName = thang.HasValue
                ? (maNhanVien.HasValue ? $"Luong_{nam}_{thang.Value:00}_NV{maNhanVien.Value}.xlsx" : $"Luong_{nam}_{thang.Value:00}_ALL.xlsx")
                : (maNhanVien.HasValue ? $"Luong_{nam}_NV{maNhanVien.Value}.xlsx" : $"Luong_{nam}_ALL.xlsx");

            return File(bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }

        // =========================================================
        // POST: api/BangLuong/tinh-range (1 nhân viên)
        // =========================================================
        [HttpPost("tinh-range")]
        public async Task<IActionResult> TinhLuongRange([FromBody] BangLuongTinhLuongRangeRequest req)
        {
            if (req == null) return BadRequest("Body rỗng.");

            if (req.TuThang < 1 || req.TuThang > 12 ||
                req.DenThang < 1 || req.DenThang > 12 ||
                req.TuThang > req.DenThang)
                return BadRequest("Khoảng tháng không hợp lệ.");

            var results = new List<BangLuong>();

            for (int th = req.TuThang; th <= req.DenThang; th++)
            {
                var bl = await TinhLuongCoreAsync(req.MaNhanVien, req.Nam, th);
                results.Add(bl);
            }

            return Ok(results);
        }

        // =========================================================
        // POST: api/BangLuong/tinh-range-all (TẤT CẢ nhân viên)
        // =========================================================
        [HttpPost("tinh-range-all")]
        public async Task<IActionResult> TinhLuongRangeAll([FromBody] BangLuongTinhLuongRangeAllRequest req)
        {
            if (req == null) return BadRequest("Body rỗng.");

            if (req.TuThang < 1 || req.TuThang > 12 ||
                req.DenThang < 1 || req.DenThang > 12 ||
                req.TuThang > req.DenThang)
                return BadRequest("Khoảng tháng không hợp lệ.");

            var dsNhanVien = await _context.NhanViens
                .Select(n => n.MaNhanVien)
                .ToListAsync();

            int totalPayrollRecords = 0;

            foreach (var maNv in dsNhanVien)
            {
                for (int th = req.TuThang; th <= req.DenThang; th++)
                {
                    await TinhLuongCoreAsync(maNv, req.Nam, th);
                    totalPayrollRecords++;
                }
            }

            return Ok(new
            {
                TotalEmployees = dsNhanVien.Count,
                TotalPayrollRecordsCalculated = totalPayrollRecords
            });
        }

        // =========================================================
        // POST: api/BangLuong/tinh (1 tháng, 1 nhân viên)
        // =========================================================
        [HttpPost("tinh")]
        public async Task<IActionResult> TinhLuong([FromBody] BangLuongTinhLuongRequest req)
        {
            if (req == null) return BadRequest("Body rỗng.");
            if (req.Thang < 1 || req.Thang > 12) return BadRequest("Tháng không hợp lệ (1-12).");

            var bl = await TinhLuongCoreAsync(req.MaNhanVien, req.Nam, req.Thang);
            return Ok(bl);
        }

        // =========================================================
        // DELETE: api/BangLuong/5
        // =========================================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var bl = await _context.BangLuongs.FindAsync(id);
            if (bl == null) return NotFound();

            _context.BangLuongs.Remove(bl);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // =========================================================
        // CORE: tính lương tháng
        // =========================================================
        private async Task<BangLuong> TinhLuongCoreAsync(int maNhanVien, int nam, int thang)
        {
            var nv = await _context.NhanViens.FindAsync(maNhanVien);
            if (nv == null)
                throw new Exception("Không tìm thấy nhân viên");

            // Khung tháng
            var monthStart = new DateTime(nam, thang, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);

            // Cắt theo ngày tuyển dụng/nghỉ việc
            var from = monthStart;
            var to = monthEnd;

            if (nv.NgayTuyenDung.Date > from.Date)
                from = nv.NgayTuyenDung.Date;

            if (nv.NgayNghiViec.HasValue && nv.NgayNghiViec.Value.Date < to.Date)
                to = nv.NgayNghiViec.Value.Date;

            // Nếu không còn khoảng hợp lệ => tạo/giữ bảng lương rỗng
            if (from.Date > to.Date)
            {
                var empty = await _context.BangLuongs
                    .FirstOrDefaultAsync(b => b.MaNhanVien == maNhanVien && b.Nam == nam && b.Thang == thang);

                if (empty == null)
                {
                    empty = new BangLuong
                    {
                        MaNhanVien = maNhanVien,
                        Nam = nam,
                        Thang = thang,
                        SoNgayLamViec = 0,
                        MucLuongTheoNgay = nv.LuongCoBan,
                        TongLuong = 0
                    };
                    _context.BangLuongs.Add(empty);
                    await _context.SaveChangesAsync();
                }

                return empty;
            }

            // ====== FIX QUAN TRỌNG ======
            // So sánh ngày theo dạng [startDate, endExclusive) để không bị miss nếu NgayLamViec có time
            var startDate = from.Date;
            var endExclusive = to.Date.AddDays(1);

            // Lấy lịch + join ca làm
            var lich = await _context.LichLamViecs
                .AsNoTracking()
                .Where(l => l.MaNhanVien == maNhanVien)
                .Where(l => l.NgayLamViec >= startDate && l.NgayLamViec < endExclusive)
                .Join(
                    _context.CaLamViecs.AsNoTracking(),
                    l => l.MaCa,
                    c => c.MaCa,
                    (l, c) => new
                    {
                        l.NgayLamViec,
                        c.GioBatDau,
                        c.GioKetThuc
                    })
                .ToListAsync();

            double tongGioBinhThuong = 0;
            double tongGioTangCa = 0;

            foreach (var item in lich)
            {
                // gioBatDau / gioKetThuc thường là TimeSpan
                var gioLam = (item.GioKetThuc - item.GioBatDau).TotalHours;

                // Ca qua đêm (ví dụ 22:00 -> 06:00)
                if (gioLam < 0) gioLam += 24;

                if (gioLam <= 0) continue;

                var gioTangCa = Math.Max(0, gioLam - 8.0);
                var gioBinhThuong = gioLam - gioTangCa;

                tongGioBinhThuong += gioBinhThuong;
                tongGioTangCa += gioTangCa;
            }

            // Lương
            decimal luongNgay = nv.LuongCoBan;   // bạn đang dùng như "lương/ngày" theo thiết kế hiện tại
            decimal luongGio = luongNgay / 8m;
            const decimal heSoTangCa = 1.5m;

            decimal luongBinhThuong = (decimal)tongGioBinhThuong * luongGio;
            decimal luongTangCa = (decimal)tongGioTangCa * luongGio * heSoTangCa;
            decimal tongLuong = luongBinhThuong + luongTangCa;

            // Số ngày làm = số ngày distinct trong lịch
            int soNgayLamViec = lich.Select(x => x.NgayLamViec.Date).Distinct().Count();

            // Upsert bảng lương
            var bangLuong = await _context.BangLuongs
                .FirstOrDefaultAsync(b => b.MaNhanVien == maNhanVien && b.Nam == nam && b.Thang == thang);

            if (bangLuong == null)
            {
                bangLuong = new BangLuong
                {
                    MaNhanVien = maNhanVien,
                    Nam = nam,
                    Thang = thang
                };
                _context.BangLuongs.Add(bangLuong);
            }

            bangLuong.SoNgayLamViec = soNgayLamViec;
            bangLuong.MucLuongTheoNgay = luongNgay;
            bangLuong.TongLuong = tongLuong;

            await _context.SaveChangesAsync();
            return bangLuong;
        }
    }

    // =========================================================
    // DTOs (nếu bạn đã có ở nơi khác thì bỏ phần này)
    // =========================================================
    public class BangLuongTinhLuongRangeRequest
    {
        public int MaNhanVien { get; set; }
        public int Nam { get; set; }
        public int TuThang { get; set; }
        public int DenThang { get; set; }
    }

    public class BangLuongTinhLuongRangeAllRequest
    {
        public int Nam { get; set; }
        public int TuThang { get; set; }
        public int DenThang { get; set; }
    }

    public class BangLuongTinhLuongRequest
    {
        public int MaNhanVien { get; set; }
        public int Nam { get; set; }
        public int Thang { get; set; }
    }
}
