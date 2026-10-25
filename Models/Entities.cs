using Microsoft.AspNetCore.Mvc.ModelBinding;
namespace ChronoWatch.Models;

// Các entity ánh xạ sang bảng có sẵn trong SQL Server (Database First): cấu hình ở Data/ChronoDbContext.cs

public class ThuongHieu
{
    public int MaTH { get; set; }
    public string TenTH { get; set; } = "";
    public string? MoTa { get; set; }
    public int TrangThai { get; set; } = 1;
    public List<DongHo> DongHos { get; set; } = new();
}

public class LoaiMay
{
    public int MaLM { get; set; }
    public string TenLM { get; set; } = "";
    public string? MoTa { get; set; }
    public int TrangThai { get; set; } = 1;
    public List<DongHo> DongHos { get; set; } = new();
}

/// <summary>Ảnh phụ của đồng hồ. Bảng không có khóa chính ta biết trước nên map dạng chỉ đọc (keyless).</summary>
public class HinhAnh
{
    public int MaDH { get; set; }
    public string DuongDan { get; set; } = "";
    public int ThuTu { get; set; }
}

public class ChiTietDonHang
{
    public int MaDon { get; set; }
    public int MaDH { get; set; }
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    [BindNever] public DonHang DonHang { get; set; } = null!;
    [BindNever] public DongHo DongHo { get; set; } = null!;
}

public class DanhGia
{
    public int MaDG { get; set; }
    public int MaDH { get; set; }
    public int MaTK { get; set; }
    public int SoSao { get; set; }
    public string? NoiDung { get; set; }
    public DateTime NgayTao { get; set; }
    public TaiKhoan TaiKhoan { get; set; } = null!;
}
