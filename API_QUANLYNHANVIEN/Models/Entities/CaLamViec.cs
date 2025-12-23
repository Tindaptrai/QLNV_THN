using API_QUANLYNHANVIEN.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class CaLamViec
{
    [Key]
    public int MaCa { get; set; }

    public string TenCa { get; set; } = null!;
    public TimeSpan GioBatDau { get; set; } = new TimeSpan(8, 30, 0);
    public TimeSpan GioKetThuc { get; set; } = new TimeSpan(16, 30, 0);

    [JsonIgnore]
    public ICollection<LichLamViec> LichLamViecs { get; set; } = new List<LichLamViec>();
}