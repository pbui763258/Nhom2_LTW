using System.Security.Claims;
using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Controllers
{
    /// <summary>Đơn hàng của chính khách đang đăng nhập (xem lịch sử, xem chi tiết).</summary>
    [Authorize]
    public class DonHangController : Controller
    {
        private readonly ChronoDbContext _db;
        public DonHangController(ChronoDbContext db) => _db = db;

        private int MaTk => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public async Task<IActionResult> Index() =>
            View(await _db.DonHangs.AsNoTracking().Where(o => o.MaTk == MaTk).OrderByDescending(o => o.NgayDat).ToListAsync());

        public async Task<IActionResult> Details(int id)
        {
            var o = await _db.DonHangs.AsNoTracking()
                .Include(x => x.ChiTietDonHangs).ThenInclude(c => c.MaDhNavigation)
                .Include(x => x.LichSuDons)
                .FirstOrDefaultAsync(x => x.MaDon == id && x.MaTk == MaTk);   // chỉ xem được đơn của mình
            return o == null ? NotFound() : View(o);
        }
    }
}
