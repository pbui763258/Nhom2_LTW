using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.ViewComponents
{
    public class CartSummaryViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var json = HttpContext.Session.GetString("gio") ?? "{}";
            var cart = JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new();
            return View(cart.Values.Sum());
        }
    }
}