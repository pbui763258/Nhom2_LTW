using ChronoWatch.Data;
using ChronoWatch.Services;
using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.ViewComponents
{
    /// <summary>Mục "Đã xem gần đây" trên thanh điều hướng: tối đa 4 đồng hồ khách vừa xem (lưu trong Session).</summary>
    public class DaXemGanDayViewComponent : ViewComponent
    {
        private readonly ChronoDbContext _ctx;
        private readonly ILogger<DaXemGanDayViewComponent> _log;
        public DaXemGanDayViewComponent(ChronoDbContext ctx, ILogger<DaXemGanDayViewComponent> log) { _ctx = ctx; _log = log; }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try { return View(await DaXem.LayAsync(HttpContext.Session, _ctx)); }
            catch (Exception ex)
            {
                _log.LogWarning(ex, "Không nạp được danh sách đồng hồ đã xem.");
                return View(new List<ChronoWatch.Models.DongHo>());
            }
        }
    }
}
