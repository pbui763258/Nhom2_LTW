namespace ChronoWatch.Models;

public class HomeViewModel
{
    public List<DongHo> Moi { get; set; } = new();
    public List<DongHo> KhuyenMai { get; set; } = new();
    public List<DongHo> BanChay { get; set; } = new();
    public List<DongHo> DaXem { get; set; } = new();
    public List<DanhMuc> ThuongHieus { get; set; } = new();
    public List<DanhMuc> LoaiMays { get; set; } = new();
}

public class ShopViewModel
{
    public List<DongHo> Items { get; set; } = new();
    public List<DanhMuc> ThuongHieus { get; set; } = new();
    public List<DanhMuc> LoaiMays { get; set; } = new();
    public List<string> ChatLieuDays { get; set; } = new();
    public ShopFilter Filter { get; set; } = new();
    public int Total { get; set; }
    public int TotalPages { get; set; }
}

public record ThongKeItem(string Nhan, decimal GiaTri);

/// <summary>Doanh thu 1 tháng (chỉ đơn đã giao) + số đơn của tháng đó.</summary>
public record ThongKeThang(int Nam, int Thang, decimal DoanhThu, int SoDon)
{
    public string Nhan => $"{Thang:00}/{Nam}";
}

/// <summary>Số lượng đã bán và tồn kho theo từng thương hiệu.</summary>
public record ThuongHieuStat(string Ten, int DaBan, int Ton);

public class ThongKeViewModel
{
    public decimal TongDoanhThu { get; set; }      // chỉ tính đơn "Đã giao"
    public int TongDon { get; set; }
    public int DonChoXuLy { get; set; }
    public int SoKhachHang { get; set; }
    public int SoDongHoDangBan { get; set; }
    public List<ThongKeItem> BanChay { get; set; } = new();
    public List<ThongKeThang> DoanhThuThang { get; set; } = new();   // cũ -> mới
    public List<ThongKeItem> TrangThaiDon { get; set; } = new();     // số đơn theo trạng thái
    public List<ThuongHieuStat> TheoThuongHieu { get; set; } = new();
    public List<ThongKeItem> SapHet { get; set; } = new();
}
