using System.Security.Claims;
using ChronoWatch.Filters;
using ChronoWatch.Repositories;
using ChronoWatch.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChronoWatch.Controllers
{
    [Authorize, NapYeuThich]
    public class YeuThichController : Controller
    {
        private readonly IYeuThichRepository _yt;
        public YeuThichController(IYeuThichRepository yt) => _yt = yt;

        private int MaTk => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public IActionResult Index() => View(_yt.GetDongHos(MaTk));

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Toggle(int id)
        {
            TempData["Msg"] = _yt.Toggle(MaTk, id) ? "Đã thêm vào yêu thích." : "Đã bỏ khỏi yêu thích.";
            return this.QuayLai(nameof(Index));
        }
    }
}
