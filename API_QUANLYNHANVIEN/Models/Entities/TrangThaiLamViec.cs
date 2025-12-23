using System.ComponentModel.DataAnnotations;

public class TrangThaiLamViec
{
    [Key]
    public int MaTrangThai { get; set; }
    public string TenTrangThai { get; set; } = null!;
}