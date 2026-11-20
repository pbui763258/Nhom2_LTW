using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.EntityFrameworkCore;
namespace ChronoWatch.Services;

/// <summary>Các đồng hồ khách vừa xem (mới nhất đầu tiên), lưu trong Session.</summary>
public static class DaXem
{
    private const string Key = "daxem";
    public static List<int> Get(ISession s) =>
        (s.GetString(Key) ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();

    public static void Add(ISession s, int id)
    {
        var ds = Get(s); ds.Remove(id); ds.Insert(0, id);
        s.SetString(Key, string.Join(",", ds.Take(8)));
    }

    /// <summary>Tải tối đa 4 đồng hồ đã xem (bỏ qua <paramref name="boQua"/>) theo thứ tự xem gần nhất.</summary>
    public static async Task<List<DongHo>> LayAsync(ISession s, ChronoDbContext db, int boQua = 0)
    {
        var ids = Get(s).Where(i => i != boQua).Take(4).ToList();
        if (ids.Count == 0) return new();
        var ds = await db.DongHos.AsNoTracking()
            .Include(d => d.MaThNavigation).Include(d => d.MaLmNavigation).Include(d => d.DanhGia)
            .Where(d => ids.Contains(d.MaDh) && d.TrangThai == 1).ToListAsync();
        return ds.OrderBy(d => ids.IndexOf(d.MaDh)).ToList();
    }
}
