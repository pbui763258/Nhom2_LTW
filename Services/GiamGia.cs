using ChronoWatch.Models;
namespace ChronoWatch.Services;

public static class GiamGia
{
    /// <summary>Tính số tiền giảm cho đơn có tạm tính <paramref name="tong"/>. Loi != null thì mã không dùng được.</summary>
    public static (decimal Tien, string? Loi) Tinh(MaGiamGia? g, decimal tong, DateTime now)
    {
        if (g == null || g.TrangThai != 1) return (0, "Mã giảm giá không tồn tại hoặc đã ngừng.");
        if (g.SoLuong <= 0) return (0, "Mã giảm giá đã hết lượt dùng.");
        if (g.HetHan.HasValue && g.HetHan.Value < now) return (0, "Mã giảm giá đã hết hạn.");
        if (tong < g.DonToiThieu) return (0, $"Đơn tối thiểu {DongHo.Money(g.DonToiThieu)} mới dùng được mã này.");
        var giam = g.LoaiGiam == "PT" ? Math.Round(tong * Math.Min(g.GiaTri, 100m) / 100m) : g.GiaTri;
        return (Math.Min(giam, tong), null);   // không bao giờ giảm quá tổng đơn
    }
}
