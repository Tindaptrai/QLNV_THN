using API_QUANLYNHANVIEN.Data;
using API_QUANLYNHANVIEN.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace API_QUANLYNHANVIEN.Services
{
    public class PayrollService
    {
        private readonly ApplicationDbContext _context;

        public PayrollService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Tính lương tháng cho 1 nhân viên và lưu/cập nhật vào bảng BangLuong.
        /// Quy ước: LuongCoBan = lương 1 ngày chuẩn (8 giờ).
        /// Tăng ca: giờ > 8h trong ngày, hưởng 150% lương giờ.
        /// </summary>
        public async Task<BangLuong> TinhLuongThangAsync(int maNhanVien, int nam, int thang)
        {
            var nv = await _context.NhanViens.FindAsync(maNhanVien);
            if (nv == null) throw new Exception("Không tìm thấy nhân viên");

            // Ngày đầu/cuối tháng
            var from = new DateTime(nam, thang, 1);
            var to = from.AddMonths(1).AddDays(-1);

            // Điều chỉnh theo ngày tuyển dụng / ngày nghỉ (so sánh theo Date cho chắc)
            if (nv.NgayTuyenDung.Date > from)
                from = nv.NgayTuyenDung.Date;

            if (nv.NgayNghiViec.HasValue && nv.NgayNghiViec.Value.Date < to)
                to = nv.NgayNghiViec.Value.Date;

            // Nếu tháng đó NV chưa làm ngày nào
            if (from > to)
            {
                var bangLuongEmpty = await _context.BangLuongs
                    .FirstOrDefaultAsync(b => b.MaNhanVien == maNhanVien
                                           && b.Nam == nam
                                           && b.Thang == thang);

                if (bangLuongEmpty == null)
                {
                    bangLuongEmpty = new BangLuong
                    {
                        MaNhanVien = maNhanVien,
                        Nam = nam,
                        Thang = thang,
                        SoNgayLamViec = 0,
                        MucLuongTheoNgay = nv.LuongCoBan,
                        TongLuong = 0
                    };
                    _context.BangLuongs.Add(bangLuongEmpty);
                    await _context.SaveChangesAsync();
                }

                return bangLuongEmpty;
            }

            // CHỈ lấy lịch của nhân viên này trong khoảng [from, to]
            var lich = await _context.LichLamViecs
                .Where(l => l.MaNhanVien == maNhanVien
                         && l.NgayLamViec >= from
                         && l.NgayLamViec <= to)
                .Join(_context.CaLamViecs,
                      l => l.MaCa,
                      c => c.MaCa,
                      (l, c) => new { l.NgayLamViec, c.GioBatDau, c.GioKetThuc })
                .ToListAsync();

            double tongGioBinhThuong = 0;
            double tongGioTangCa = 0;

            foreach (var item in lich)
            {
                var gioLam = (item.GioKetThuc - item.GioBatDau).TotalHours;
                if (gioLam <= 0) continue; // ca lỗi thì bỏ qua

                // 1 ngày chuẩn = 8 giờ
                var gioTangCa = Math.Max(0, gioLam - 8.0);
                var gioBinhThuong = gioLam - gioTangCa;

                tongGioBinhThuong += gioBinhThuong;
                tongGioTangCa += gioTangCa;
            }

            // LuongCoBan = lương ngày chuẩn (8h)
            decimal luongNgay = nv.LuongCoBan;
            decimal luongGio = luongNgay / 8m;

            const decimal heSoTangCa = 1.5m; // 150%

            var luongBinhThuong = (decimal)tongGioBinhThuong * luongGio;
            var luongTangCa = (decimal)tongGioTangCa * luongGio * heSoTangCa;
            var tongLuong = luongBinhThuong + luongTangCa;

            var bangLuong = await _context.BangLuongs
                .FirstOrDefaultAsync(b => b.MaNhanVien == maNhanVien
                                       && b.Nam == nam
                                       && b.Thang == thang);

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

            // Số ngày làm việc = số ngày khác nhau có lịch
            bangLuong.SoNgayLamViec = lich
                .Select(x => x.NgayLamViec.Date)
                .Distinct()
                .Count();

            bangLuong.MucLuongTheoNgay = luongNgay;
            bangLuong.TongLuong = tongLuong;

            await _context.SaveChangesAsync();
            return bangLuong;
        }
    }
}
