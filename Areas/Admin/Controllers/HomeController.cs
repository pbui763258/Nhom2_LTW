using ChronoWatch.Repositories;
using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.Areas.Admin.Controllers;

// Trang quản trị -> _LayoutAdmin (khai báo trong Areas/Admin/Views/_ViewStart.cshtml)
[Area("Admin")]
public class HomeController : AdminBaseController
{
    private readonly IThongKeRepository _thongKe;
    public HomeController(IThongKeRepository thongKe) => _thongKe = thongKe;

    public IActionResult Index() => View(_thongKe.Get());
}
