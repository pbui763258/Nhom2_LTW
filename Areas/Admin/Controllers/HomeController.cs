using ChronoWatch.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ChronoWatch.Areas.Admin.Controllers
{
    public class HomeController : AdminBaseController
    {
        private readonly IThongKeRepository _thongKeRepo;
        public HomeController(IThongKeRepository thongKeRepo) => _thongKeRepo = thongKeRepo;

        public async Task<IActionResult> Index() => View(await _thongKeRepo.GetThongKeAsync());
    }
}