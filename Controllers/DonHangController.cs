using System.Security.Claims;
using ChronoWatch.Repositories;
using ChronoWatch.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.Controllers;

// Đơn hàng của chính khách đang đăng nhập
[Authorize]
public class DonHangController : Controller
{
    private readonly IDonHangRepository _repo;
    public DonHangController(IDonHangRepository repo) => _repo = repo;
    private int MaTK => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public IActionResult Index() => View(_repo.GetByTaiKhoan(MaTK));

    public IActionResult Details(int id)
    {
        var d = _repo.GetById(id);
        if (d == null || d.MaTK != MaTK) return NotFound();   // không xem được đơn của người khác
        return View(d);
    }

    // Trang hóa đơn để in: chủ đơn hoặc admin mới xem được
    public IActionResult HoaDon(int id)
    {
        var d = _repo.GetById(id);
        if (d == null || (d.MaTK != MaTK && !User.IsInRole(AppRoles.Admin))) return NotFound();
        return View(d);
    }
}
