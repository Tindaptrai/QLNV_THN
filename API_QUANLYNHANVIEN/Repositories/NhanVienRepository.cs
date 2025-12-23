using API_QUANLYNHANVIEN.Data;
using API_QUANLYNHANVIEN.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace API_QUANLYNHANVIEN.Repositories
{
    public class NhanVienRepository : INhanVienRepository
    {
        private readonly ApplicationDbContext _context;

        public NhanVienRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<NhanVien>> GetAllAsync(
            int? phongBanId = null,
            int? vaiTroId = null,
            bool? isActive = null)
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

            return await query.ToListAsync();
        }

        public async Task<NhanVien?> GetByIdAsync(int id)
        {
            return await _context.NhanViens
                .Include(n => n.PhongBan)
                .Include(n => n.VaiTro)
                .FirstOrDefaultAsync(n => n.MaNhanVien == id);
        }

        public async Task<NhanVien> AddAsync(NhanVien nv)
        {
            _context.NhanViens.Add(nv);
            await _context.SaveChangesAsync();
            return nv;
        }

        public async Task UpdateAsync(NhanVien nv)
        {
            _context.Entry(nv).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(int id)
        {
            var nv = await _context.NhanViens.FindAsync(id);
            if (nv == null) return;

            nv.IsActive = false;
            await _context.SaveChangesAsync();
        }
    }
}
