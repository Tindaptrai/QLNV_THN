using API_QUANLYNHANVIEN.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class PhongBan
{
    [Key]
    public int MaPhongBan { get; set; }
    public string TenPhongBan { get; set; } = null!;

    [JsonIgnore]
    public ICollection<NhanVien> NhanViens { get; set; } = new List<NhanVien>();
}