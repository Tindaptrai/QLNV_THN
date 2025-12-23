using API_QUANLYNHANVIEN.Models.Entities;

namespace API_QUANLYNHANVIEN.Repositories
{
    public interface IBangLuongRepository
    {
        Task<List<BangLuong>> GetAsync(int? maNhanVien, int? nam, int? thang);
        Task<BangLuong?> GetByIdAsync(int id);
        Task<BangLuong> UpsertAsync(BangLuong bangLuong);
        Task DeleteAsync(int id);
    }
}
