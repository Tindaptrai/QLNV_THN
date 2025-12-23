using System.ComponentModel.DataAnnotations;

public class BangLuong
{
    [Key]
    public int MaBangLuong { get; set; }

    public int MaNhanVien { get; set; }
    public NhanVien? NhanVien { get; set; }

    public int Nam { get; set; }
    public int Thang { get; set; }

    public int SoNgayLamViec { get; set; }
    public decimal MucLuongTheoNgay { get; set; }
    public decimal TongLuong { get; set; }
}