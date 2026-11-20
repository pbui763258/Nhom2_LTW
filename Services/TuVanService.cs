using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.EntityFrameworkCore;
namespace ChronoWatch.Services;

public interface ITuVanService
{
    Task<List<DongHo>> GoiYAsync(string nganSach, string? phongCach, string? gioiTinh, int top = 6);
}

public class TuVanService : ITuVanService
{
    /// <summary>Các mức ngân sách khách có thể chọn (Tu/Den tính theo giá hiện tại, đã trừ khuyến mãi).</summary>
    public static readonly (string Key, string Nhan, decimal? Tu, decimal? Den)[] NganSach =
    {
        ("duoi3", "Dưới 3 triệu", null, 3_000_000m),
        ("3-6", "3 – 6 triệu", 3_000_000m, 6_000_000m),
        ("6-10", "6 – 10 triệu", 6_000_000m, 10_000_000m),
        ("tren10", "Trên 10 triệu", 10_000_000m, null)
    };

    private readonly ChronoDbContext _db;
    public TuVanService(ChronoDbContext db) => _db = db;

    public async Task<List<DongHo>> GoiYAsync(string nganSach, string? phongCach, string? gioiTinh, int top = 6)
    {
        var m = NganSach.FirstOrDefault(x => x.Key == nganSach);
        if (m.Key == null) return new();

        var q = _db.DongHos.AsNoTracking()
            .Include(d => d.MaThNavigation).Include(d => d.MaLmNavigation).Include(d => d.DanhGia)
            .Where(d => d.TrangThai == 1 && d.SoLuongTon > 0);
        if (m.Tu.HasValue) q = q.Where(d => (d.GiaKhuyenMai ?? d.GiaBan) >= m.Tu.Value);
        if (m.Den.HasValue) q = q.Where(d => (d.GiaKhuyenMai ?? d.GiaBan) < m.Den.Value);
        // Giới tính là điều kiện bắt buộc (mẫu Unisex hoặc chưa ghi giới tính vẫn phù hợp); phong cách chỉ để xếp hạng.
        if (!string.IsNullOrEmpty(gioiTinh)) q = q.Where(d => d.GioiTinh == gioiTinh || d.GioiTinh == "Unisex" || d.GioiTinh == null);

        return await q.OrderByDescending(d => phongCach != null && d.PhongCach == phongCach ? 1 : 0)
                      .ThenByDescending(d => d.NgayTao)
                      .Take(top).ToListAsync();
    }
}
