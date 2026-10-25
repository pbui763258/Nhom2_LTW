using ChronoWatch.Models;
using ChronoWatch.Repositories;
using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.Areas.Admin.Controllers;

[Area("Admin")]
public class DonHangController : AdminBaseController
{
    private readonly IDonHangRepository _repo;
    public DonHangController(IDonHangRepository repo) => _repo = repo;

    public IActionResult Index(int? tt)
    {
        ViewBag.TT = tt;
        return View(_repo.GetAll(tt));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult DoiTrangThai(int id, int tt, int? loc)
    {
        if (_repo.DoiTrangThai(id, tt)) TempData["Msg"] = $"Đơn #{id} chuyển sang “{DonHang.Nhan(tt)}”.";
        else TempData["Err"] = "Không đổi được trạng thái (đơn đã xong, đã hủy hoặc không tồn tại).";
        return RedirectToAction(nameof(Index), new { tt = loc });
    }
}
