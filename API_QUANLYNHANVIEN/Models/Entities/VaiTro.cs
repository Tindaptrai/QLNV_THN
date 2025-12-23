using API_QUANLYNHANVIEN.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class VaiTro
{
    [Key]
    public int MaVaiTro { get; set; }
    public string TenVaiTro { get; set; } = null!;

    [JsonIgnore]
    public ICollection<NhanVien> NhanViens { get; set; } = new List<NhanVien>();
}