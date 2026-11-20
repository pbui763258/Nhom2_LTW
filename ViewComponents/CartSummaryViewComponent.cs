using ChronoWatch.Services;
using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.ViewComponents
{
    public class CartSummaryViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke() => View(GioHang.Count(HttpContext.Session));
    }
}
