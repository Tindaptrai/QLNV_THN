using System.ComponentModel.DataAnnotations;

public class EmailEntity
{
    [Key]
    public int MaEmail { get; set; }

    public int? MaNhanVien { get; set; }
    public NhanVien? NhanVien { get; set; }

    public string EmailNhan { get; set; } = null!;
    public string TieuDe { get; set; } = null!;
    public string NoiDung { get; set; } = null!;
    public DateTime ThoiDiemGui { get; set; } = DateTime.Now;
}