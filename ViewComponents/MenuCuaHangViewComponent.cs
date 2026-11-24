using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
namespace ChronoWatch.ViewComponents
{
    /// <summary>
    /// Menu "Cửa hàng" 2 cấp trên thanh điều hướng (theo thương hiệu / theo loại máy / giới tính / phong cách).
    /// Dùng ở layout: @await Component.InvokeAsync("MenuCuaHang"). Lỗi CSDL thì menu chỉ còn các mục chung.
    /// </summary>
    public class MenuCuaHangViewComponent : ViewComponent
    {
        private readonly ChronoDbContext _ctx;
        private readonly IMemoryCache _cache;
        private readonly ILogger<MenuCuaHangViewComponent> _log;
        public MenuCuaHangViewComponent(ChronoDbContext ctx, IMemoryCache cache, ILogger<MenuCuaHangViewComponent> log)
        { _ctx = ctx; _cache = cache; _log = log; }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                var thuongHieu = await _cache.GetOrCreateAsync("ActiveBrands", async e =>
                {
                    e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15);
                    return await _ctx.ThuongHieus.AsNoTracking().Where(t => t.TrangThai == 1).OrderBy(t => t.TenTh).ToListAsync();
                });
                var loaiMay = await _cache.GetOrCreateAsync("ActiveLoaiMay", async e =>
                {
                    e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15);
                    return await _ctx.LoaiMays.AsNoTracking().Where(l => l.TrangThai == 1).OrderBy(l => l.TenLm).ToListAsync();
                });
                return View(new MenuCuaHangViewModel { ThuongHieu = thuongHieu ?? new(), LoaiMay = loaiMay ?? new() });
            }
            catch (Exception ex)
            {
                _log.LogWarning(ex, "Không nạp được menu cửa hàng, hiển thị menu rút gọn.");
                return View(new MenuCuaHangViewModel());
            }
        }
    }

    public class MenuCuaHangViewModel
    {
        public List<ThuongHieu> ThuongHieu { get; set; } = new();
        public List<LoaiMay> LoaiMay { get; set; } = new();
    }
}
