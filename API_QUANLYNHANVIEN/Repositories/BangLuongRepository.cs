using API_QUANLYNHANVIEN.Data;
using API_QUANLYNHANVIEN.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace API_QUANLYNHANVIEN.Repositories
{
    public class BangLuongRepository : IBangLuongRepository
    {
        private readonly ApplicationDbContext _context;

        public BangLuongRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<BangLuong>> GetAsync(int? maNhanVien, int? nam, int? thang)
        {
            var query = _context.BangLuongs
                .Include(b => b.NhanVien)
                .AsQueryable();

            if (maNhanVien.HasValue)
                query = query.Where(b => b.MaNhanVien == maNhanVien.Value);
            if (nam.HasValue)
                query = query.Where(b => b.Nam == nam.Value);
            if (thang.HasValue)
                query = query.Where(b => b.Thang == thang.Value);

            return await query.ToListAsync();
        }

        public async Task<BangLuong?> GetByIdAsync(int id)
        {
            return await _context.BangLuongs
                .Include(b => b.NhanVien)
                .FirstOrDefaultAsync(b => b.MaBangLuong == id);
        }

        public async Task<BangLuong> UpsertAsync(BangLuong bangLuong)
        {
            var existing = await _context.BangLuongs
                .FirstOrDefaultAsync(b => b.MaNhanVien == bangLuong.MaNhanVien
                                       && b.Nam == bangLuong.Nam
                                       && b.Thang == bangLuong.Thang);

            if (existing == null)
            {
                _context.BangLuongs.Add(bangLuong);
            }
            else
            {
                existing.SoNgayLamViec = bangLuong.SoNgayLamViec;
                existing.MucLuongTheoNgay = bangLuong.MucLuongTheoNgay;
                existing.TongLuong = bangLuong.TongLuong;
            }

            await _context.SaveChangesAsync();
            return existing ?? bangLuong;
        }

        public async Task DeleteAsync(int id)
        {
            var bl = await _context.BangLuongs.FindAsync(id);
            if (bl == null) return;

            _context.BangLuongs.Remove(bl);
            await _context.SaveChangesAsync();
        }
    }
}
