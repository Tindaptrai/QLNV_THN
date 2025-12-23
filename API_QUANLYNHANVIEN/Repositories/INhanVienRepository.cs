using API_QUANLYNHANVIEN.Models.Entities;

namespace API_QUANLYNHANVIEN.Repositories
{
    public interface INhanVienRepository
    {
        Task<List<NhanVien>> GetAllAsync(
            int? phongBanId = null,
            int? vaiTroId = null,
            bool? isActive = null);

        Task<NhanVien?> GetByIdAsync(int id);

        Task<NhanVien> AddAsync(NhanVien nv);

        Task UpdateAsync(NhanVien nv);

        Task SoftDeleteAsync(int id);
    }
}
