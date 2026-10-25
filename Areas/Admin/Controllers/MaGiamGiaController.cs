using ChronoWatch.Models;
using ChronoWatch.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
namespace ChronoWatch.Areas.Admin.Controllers;

[Area("Admin")]
public class MaGiamGiaController : AdminBaseController
{
    private readonly IMaGiamGiaRepository _repo;
    public MaGiamGiaController(IMaGiamGiaRepository repo) => _repo = repo;

    public IActionResult Index() => View(_repo.GetAll());

    public IActionResult Create() => View(new MaGiamGia { SoLuong = 100 });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(MaGiamGia g)
    {
        g.Ma = (g.Ma ?? "").Trim().ToUpperInvariant();
        if (g.LoaiGiam is not ("PT" or "VND")) ModelState.AddModelError(nameof(g.LoaiGiam), "Chọn loại giảm");
        if (g.LoaiGiam == "PT" && g.GiaTri > 100) ModelState.AddModelError(nameof(g.GiaTri), "Giảm theo % không quá 100");
        if (!ModelState.IsValid) return View(g);
        try { _repo.Insert(g); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2627 or 2601 })
        {
            ModelState.AddModelError(nameof(g.Ma), "Mã này đã tồn tại");
            return View(g);
        }
        TempData["Msg"] = $"Đã tạo mã {g.Ma}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Toggle(int id, int trangThai)
    {
        _repo.SetTrangThai(id, trangThai == 1 ? 1 : 0);
        return RedirectToAction(nameof(Index));
    }
}
