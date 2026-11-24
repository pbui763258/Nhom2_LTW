using ChronoWatch.Models;
using ChronoWatch.Repositories;
using ChronoWatch.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
namespace ChronoWatch.Areas.Admin.Controllers;

// CRUD dùng chung cho 2 bảng danh mục (ThuongHieu, LoaiMay). Mỗi bảng có controller riêng kế thừa lớp này
// (ThuongHieuController, LoaiMayController), chỉ khai báo bảng nào qua thuộc tính Loai -> địa chỉ /Admin/ThuongHieu, /Admin/LoaiMay.
public abstract class DanhMucBaseController : AdminBaseController
{
    private readonly IDanhMucRepository _repo;
    private readonly IMemoryCache _cache;
    private readonly ILogger _log;
    protected DanhMucBaseController(IDanhMucRepository repo, IMemoryCache cache, ILogger log) { _repo = repo; _cache = cache; _log = log; }

    protected abstract string Loai { get; }     // "thuonghieu", "loaimay" hoặc "loaikh"
    private string Ten => Loai switch { "loaimay" => "loại máy", "loaikh" => "loại khách hàng", _ => "thương hiệu" };
    private string TenAdmin => User.Identity?.Name ?? "?";

    // Menu và trang chủ cache 15 phút nên phải xóa cache khi admin thay đổi dữ liệu
    private void XoaCache()
    {
        if (Loai == "loaikh") return;
        if (Loai == "loaimay") { _cache.Remove("ActiveLoaiMay"); _cache.Remove("HomeLoaiMays"); }
        else { _cache.Remove("ActiveBrands"); _cache.Remove("HomeBrands"); }
    }

    private void Setup(string tieuDe)
    {
        ViewBag.Ten = Ten;
        ViewData["Title"] = tieuDe;
    }

    public IActionResult Index()
    {
        Setup(Loai switch { "loaimay" => "Loại máy", "loaikh" => "Loại khách hàng", _ => "Thương hiệu" });
        return View("DanhMucIndex", _repo.GetAll(Loai));
    }

    public IActionResult Create()
    {
        Setup("Thêm " + Ten);
        return View("DanhMucForm", new DanhMuc());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(DanhMuc m)
    {
        Setup("Thêm " + Ten);
        if (!ModelState.IsValid) return View("DanhMucForm", m);
        try { _repo.Insert(Loai, m); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2627 or 2601 })
        {
            ModelState.AddModelError(nameof(DanhMuc.Ten), "Tên này đã tồn tại");
            return View("DanhMucForm", m);
        }
        XoaCache();
        _log.LogInformation("Admin {Admin} đã thêm {Loai} “{Ten}”", TenAdmin, Ten, NhatKy.LamSach(m.Ten));
        TempData["Msg"] = $"Đã thêm {Ten} “{m.Ten}”.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var m = _repo.GetById(Loai, id);
        if (m == null) return NotFound();
        Setup("Sửa " + Ten);
        return View("DanhMucForm", m);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(DanhMuc m)
    {
        Setup("Sửa " + Ten);
        if (!ModelState.IsValid) return View("DanhMucForm", m);
        try { _repo.Update(Loai, m); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2627 or 2601 })
        {
            ModelState.AddModelError(nameof(DanhMuc.Ten), "Tên này đã tồn tại");
            return View("DanhMucForm", m);
        }
        XoaCache();
        _log.LogInformation("Admin {Admin} đã sửa {Loai} #{Ma} “{Ten}”", TenAdmin, Ten, m.Ma, NhatKy.LamSach(m.Ten));
        TempData["Msg"] = $"Đã lưu {Ten} “{m.Ten}”.";
        return RedirectToAction(nameof(Index));
    }

    // Xóa mềm: ẩn / hiện (đồng hồ đang tham chiếu tới mục này)
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Toggle(int id)
    {
        var m = _repo.GetById(Loai, id);
        if (m == null) return NotFound();
        _repo.SetTrangThai(Loai, id, m.TrangThai == 1 ? 0 : 1);
        XoaCache();
        _log.LogInformation("Admin {Admin} đã {HanhDong} {Loai} #{Ma} “{Ten}”", TenAdmin, m.TrangThai == 1 ? "ẩn" : "hiện lại", Ten, id, NhatKy.LamSach(m.Ten));
        TempData["Msg"] = m.TrangThai == 1 ? $"Đã ẩn “{m.Ten}”." : $"Đã hiện lại “{m.Ten}”.";
        return RedirectToAction(nameof(Index));
    }

    // Xóa hẳn: chỉ khi không còn đồng hồ nào thuộc mục này (còn thì dùng Ẩn)
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var m = _repo.GetById(Loai, id);
        if (m == null) return NotFound();
        string? loi;
        try { loi = _repo.Xoa(Loai, id); }
        catch (DbUpdateException) { loi = "Không thể xóa vì mục này đang được sử dụng. Hãy chọn Ẩn."; }
        if (loi == null)
        {
            XoaCache();
            _log.LogInformation("Admin {Admin} đã xóa {Loai} #{Ma} “{Ten}”", TenAdmin, Ten, id, NhatKy.LamSach(m.Ten));
            TempData["Msg"] = $"Đã xóa {Ten} “{m.Ten}”.";
        }
        else
        {
            _log.LogWarning("Admin {Admin} không xóa được {Loai} #{Ma}: {Loi}", TenAdmin, Ten, id, loi);
            TempData["Err"] = loi;
        }
        return RedirectToAction(nameof(Index));
    }
}
