using ChronoWatch.Models;
namespace ChronoWatch.ViewModels
{
    public class HomeViewModel
    {
        public List<DongHo> Moi { get; set; } = new();
        public List<DongHo> KhuyenMai { get; set; } = new();
        public List<DongHo> BanChay { get; set; } = new();
        public List<ThuongHieu> ThuongHieus { get; set; } = new();
        public List<LoaiMay> LoaiMays { get; set; } = new();
        public List<DongHo> DaXem { get; set; } = new();
    }
    public class ShopViewModel
    {
        public List<DongHo> Items { get; set; } = new();
        public List<ThuongHieu> ThuongHieus { get; set; } = new();
        public List<LoaiMay> LoaiMays { get; set; } = new();
        public List<string> ChatLieuDays { get; set; } = new();
        public ShopFilter Filter { get; set; } = new();
        public int Total { get; set; }
        public int TotalPages { get; set; }
    }
    public record DanhGiaItem(string HoTen, int SoSao, string? NoiDung, DateTime NgayTao);
}