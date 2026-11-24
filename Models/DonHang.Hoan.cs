using System.ComponentModel.DataAnnotations.Schema;
namespace ChronoWatch.Models;

// Phần hoàn hàng của đơn (tách file để file scaffold DonHang.cs không bị ghi đè khi scaffold lại)
public partial class DonHang
{
    [NotMapped] public YeuCauHoan? YeuCauHoan { get; set; }   // chỉ nạp khi xem chi tiết 1 đơn

    /// <summary>Hạn chót xin hoàn: 7 ngày kể từ lúc đơn chuyển sang "Đã giao" (cần nạp LichSuDons).</summary>
    public DateTime HanHoan => (LichSuDons.Where(l => l.TrangThai == 2).Max(l => (DateTime?)l.ThoiGian) ?? NgayDat)
                               .AddDays(ChronoWatch.Models.YeuCauHoan.SoNgayToiDa);
    public bool XinHoanDuoc => TrangThai == 2 && YeuCauHoan == null && DateTime.Now <= HanHoan;
}
