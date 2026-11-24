using System.ComponentModel.DataAnnotations;
using ChronoWatch.Models;
namespace ChronoWatch.ViewModels;

/// <summary>Bộ lọc danh sách khách hàng (đọc từ query string ?Ten=...&amp;Email=...)</summary>
public class KhachHangFilter
{
    public string? Ten { get; set; }
    public string? Email { get; set; }
    public int? MaLoai { get; set; }
    public int? Tt { get; set; }                 // 1 hoạt động, 0 bị khóa
    public DateTime? TuNgay { get; set; }
    public DateTime? DenNgay { get; set; }
    public int Trang { get; set; } = 1;
}

public class KhachHangRow
{
    public int MaTk { get; set; }
    public string HoTen { get; set; } = "";
    public string TenDangNhap { get; set; } = "";
    public string? Email { get; set; }
    public int TrangThai { get; set; }
    public DateTime NgayTao { get; set; }
    public int? MaLoaiKh { get; set; }
    public string TenLoai { get; set; } = LoaiKhachHang.MacDinh;
    public int SoDon { get; set; }
}

public class KhachHangListViewModel
{
    public const int CoTrang = 10;
    public KhachHangFilter Filter { get; set; } = new();
    public List<KhachHangRow> Rows { get; set; } = new();
    public List<LoaiKhachHang> Loais { get; set; } = new();
    public int Tong { get; set; }
    public int TongTrang => Math.Max(1, (int)Math.Ceiling(Tong / (double)CoTrang));
}

public class KhachHangEditViewModel
{
    public int MaTk { get; set; }
    public string HoTen { get; set; } = "";
    public string TenDangNhap { get; set; } = "";
    public string? Email { get; set; }
    public DateTime NgayTao { get; set; }
    public int SoDon { get; set; }
    public decimal TongChi { get; set; }

    [Display(Name = "Loại khách hàng")]
    public int MaLoaiKh { get; set; }

    [Display(Name = "Trạng thái tài khoản")]
    public int TrangThai { get; set; } = 1;

    public List<LoaiKhachHang> Loais { get; set; } = new();
}
