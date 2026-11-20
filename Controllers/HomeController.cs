using ChronoWatch.Data;
using ChronoWatch.Filters;
using ChronoWatch.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ChronoWatch.Controllers
{
    [NapYeuThich]
    public class HomeController : Controller
    {
        private readonly ChronoDbContext _context;
        private readonly IMemoryCache _cache;

        public HomeController(ChronoDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<IActionResult> Index()
        {
            var baseQuery = _context.DongHos
                .AsNoTracking()
                .Include(d => d.MaThNavigation)
                .Include(d => d.MaLmNavigation)
                .Include(d => d.DanhGia)
                .Where(d => d.TrangThai == 1);

            var vm = new HomeViewModel
            {
                Moi = await baseQuery.OrderByDescending(d => d.NgayTao).Take(8).ToListAsync(),
                KhuyenMai = await baseQuery.Where(d => d.GiaKhuyenMai != null).OrderByDescending(d => d.NgayTao).Take(4).ToListAsync(),
                BanChay = await baseQuery.OrderBy(d => d.SoLuongTon).Take(4).ToListAsync(),
                
                DaXem = await ChronoWatch.Services.DaXem.LayAsync(HttpContext.Session, _context),

                ThuongHieus = await _cache.GetOrCreateAsync("HomeBrands", async e => { 
                    e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15); 
                    return await _context.ThuongHieus.Where(t => t.TrangThai == 1).ToListAsync(); 
                }) ?? new(),
                
                LoaiMays = await _cache.GetOrCreateAsync("HomeLoaiMays", async e => { 
                    e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15); 
                    return await _context.LoaiMays.Where(l => l.TrangThai == 1).ToListAsync(); 
                }) ?? new()
            };
            
            return View(vm);
        }

        public IActionResult Error(int? statusCode = null)
        {
            return View(statusCode ?? 500);
        }
    }
}