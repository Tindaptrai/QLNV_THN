using API_QUANLYNHANVIEN.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class NhanVien
{
    [Key]
    public int MaNhanVien { get; set; }
    public string HoTen { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string SoDienThoai { get; set; } = null!;

    // --- Phòng ban
    public int MaPhongBan { get; set; }
    [JsonIgnore]
    public PhongBan? PhongBan { get; set; }

    // --- Vai trò
    public int MaVaiTro { get; set; }
    [JsonIgnore]
    public VaiTro? VaiTro { get; set; }

    // --- Trạng thái làm việc (ĐỀ XUẤT THÊM)
    public int? MaTrangThai { get; set; }
    [JsonIgnore]
    public TrangThaiLamViec? TrangThaiLamViec { get; set; }

    public DateTime NgayTuyenDung { get; set; }
    public DateTime? NgayNghiViec { get; set; }
    public decimal LuongCoBan { get; set; }
    public bool IsActive { get; set; }

    [JsonIgnore]
    public ICollection<BangLuong> BangLuongs { get; set; } = new List<BangLuong>();

    [JsonIgnore]
    public ICollection<EmailEntity> Emails { get; set; } = new List<EmailEntity>();
    [JsonIgnore]
    public ICollection<LichLamViec> LichLamViecs { get; set; } = new List<LichLamViec>();
}