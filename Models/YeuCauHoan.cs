using System.ComponentModel.DataAnnotations.Schema;
namespace ChronoWatch.Models;

/// <summary>Yêu cầu hoàn hàng của khách cho 1 đơn đã giao (mỗi đơn tối đa 1 yêu cầu).</summary>
public class YeuCauHoan
{
    public const int SoNgayToiDa = 7;   // được xin hoàn trong vòng 7 ngày kể từ lúc đơn chuyển sang "Đã giao"

    public static readonly string[] LyDoHopLe =
    {
        "Sản phẩm bị lỗi / hỏng", "Giao sai sản phẩm", "Sản phẩm không đúng mô tả", "Thiếu phụ kiện / quà tặng", "Lý do khác"
    };

    public int MaYc { get; set; }
    public int MaDon { get; set; }
    public int MaTk { get; set; }
    public string LyDo { get; set; } = "";
    public string MoTa { get; set; } = "";
    public int TrangThai { get; set; }          // 0 Chờ duyệt, 1 Đã chấp nhận, 2 Từ chối
    public DateTime NgayTao { get; set; }
    public DateTime? NgayXuLy { get; set; }
    public string? PhanHoi { get; set; }
    [NotMapped] public DonHang? Don { get; set; }   // chỉ nạp ở trang admin

    public static string Nhan(int tt) => tt switch { 0 => "Chờ duyệt", 1 => "Đã chấp nhận", 2 => "Từ chối", _ => "Khác" };
    public static string Mau(int tt) => tt switch { 0 => "warning", 1 => "success", 2 => "danger", _ => "light" };
    public string NhanTT => Nhan(TrangThai);
    public string MauTT => Mau(TrangThai);
}
