using ChronoWatch.Models;
using ChronoWatch.Repositories;
using ChronoWatch.Services;
using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.Controllers;

// Trang người dùng -> _LayoutUser (khai báo trong Views/_ViewStart.cshtml)
public class HomeController : Controller
{
    private readonly IDongHoRepository _dongHo;
    private readonly IDanhMucRepository _danhMuc;
    public HomeController(IDongHoRepository dongHo, IDanhMucRepository danhMuc)
    {
        _dongHo = dongHo; _danhMuc = danhMuc;
    }

    public IActionResult Index()
    {
        var vm = new HomeViewModel
        {
            Moi = _dongHo.Search(new ShopFilter { SoDong = 8 }).Items,
            KhuyenMai = _dongHo.GetKhuyenMai(4),
            BanChay = _dongHo.GetBanChay(4),
            DaXem = _dongHo.GetByIds(DaXem.Get(HttpContext.Session).Take(4)),
            ThuongHieus = _danhMuc.GetAll("thuonghieu", onlyActive: true),
            LoaiMays = _danhMuc.GetAll("loaimay", onlyActive: true)
        };
        return View(vm);
    }

    // Trang lỗi chung (404, 500...) - Program.cs chuyển mọi mã lỗi HTTP về đây
    public IActionResult Loi(int code = 500)
    {
        Response.StatusCode = code is >= 400 and < 600 ? code : 500;
        return View(code);
    }
    public IActionResult Error() => Loi(500);
}
