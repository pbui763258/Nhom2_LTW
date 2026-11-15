using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
namespace ChronoWatch.ViewComponents
{
    public class BrandMenuViewComponent : ViewComponent
    {
        private readonly ChronoDbContext _ctx;
        private readonly IMemoryCache _cache;
        public BrandMenuViewComponent(ChronoDbContext ctx, IMemoryCache cache) { _ctx = ctx; _cache = cache; }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var brands = await _cache.GetOrCreateAsync("ActiveBrands", async e => {
                e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15);
                return await _ctx.ThuongHieus.AsNoTracking().Where(t => t.TrangThai == 1).OrderBy(t => t.TenTh).ToListAsync();
            });
            return View(brands);
        }
    }
}