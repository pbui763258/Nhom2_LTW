using ChronoWatch.Models;
using ChronoWatch.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
namespace ChronoWatch.Areas.Admin.Controllers;

// Quản lý Thương hiệu và Loại máy: /Admin/DanhMuc?loai=thuonghieu | loai=loaimay
[Area("Admin")]
public class DanhMucController : AdminBaseController
{
    private readonly IDanhMucRepository _repo;
    public DanhMucController(IDanhMucRepository repo) => _repo = repo;

    private static string Norm(string? loai) => loai == "loaimay" ? "loaimay" : "thuonghieu";
    private static string Ten(string loai) => loai == "loaimay" ? "loại máy" : "thương hiệu";

    private void Setup(string loai, string tieuDe)
    {
        ViewBag.Loai = loai;
        ViewBag.Ten = Ten(loai);
        ViewData["Title"] = tieuDe;
    }

    public IActionResult Index(string? loai)
    {
        loai = Norm(loai);
        Setup(loai, loai == "loaimay" ? "Loại máy" : "Thương hiệu");
        return View(_repo.GetAll(loai));
    }

    public IActionResult Create(string? loai)
    {
        loai = Norm(loai);
        Setup(loai, "Thêm " + Ten(loai));
        return View("Form", new DanhMuc());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(string? loai, DanhMuc m)
    {
        loai = Norm(loai);
        Setup(loai, "Thêm " + Ten(loai));
        if (!ModelState.IsValid) return View("Form", m);
        try { _repo.Insert(loai, m); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2627 or 2601 })
        {
            ModelState.AddModelError(nameof(DanhMuc.Ten), "Tên này đã tồn tại");
            return View("Form", m);
        }
        TempData["Msg"] = $"Đã thêm {Ten(loai)} “{m.Ten}”.";
        return RedirectToAction(nameof(Index), new { loai });
    }

    public IActionResult Edit(string? loai, int id)
    {
        loai = Norm(loai);
        var m = _repo.GetById(loai, id);
        if (m == null) return NotFound();
        Setup(loai, "Sửa " + Ten(loai));
        return View("Form", m);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(string? loai, DanhMuc m)
    {
        loai = Norm(loai);
        Setup(loai, "Sửa " + Ten(loai));
        if (!ModelState.IsValid) return View("Form", m);
        try { _repo.Update(loai, m); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2627 or 2601 })
        {
            ModelState.AddModelError(nameof(DanhMuc.Ten), "Tên này đã tồn tại");
            return View("Form", m);
        }
        TempData["Msg"] = $"Đã lưu {Ten(loai)} “{m.Ten}”.";
        return RedirectToAction(nameof(Index), new { loai });
    }

    // Xóa mềm: ẩn / hiện (không xóa cứng vì đồng hồ đang tham chiếu)
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Toggle(string? loai, int id)
    {
        loai = Norm(loai);
        var m = _repo.GetById(loai, id);
        if (m == null) return NotFound();
        _repo.SetTrangThai(loai, id, m.TrangThai == 1 ? 0 : 1);
        TempData["Msg"] = m.TrangThai == 1 ? $"Đã ẩn “{m.Ten}”." : $"Đã hiện lại “{m.Ten}”.";
        return RedirectToAction(nameof(Index), new { loai });
    }
}
