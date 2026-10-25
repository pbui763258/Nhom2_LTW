using ChronoWatch.Models;
using ChronoWatch.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace ChronoWatch.Areas.Admin.Controllers;

[Area("Admin")]
public class DongHoController : AdminBaseController
{
    private static readonly string[] AllowedExt = { ".jpg", ".jpeg", ".png", ".webp" };
    private static readonly string[] GioiTinhOk = { "Nam", "Nữ", "Unisex" };

    private readonly IDongHoRepository _repo;
    private readonly IDanhMucRepository _danhMuc;
    private readonly IWebHostEnvironment _env;

    public DongHoController(IDongHoRepository repo, IDanhMucRepository danhMuc, IWebHostEnvironment env)
    {
        _repo = repo; _danhMuc = danhMuc; _env = env;
    }

    public IActionResult Index(string? tuKhoa)
    {
        ViewBag.TuKhoa = tuKhoa;
        return View(_repo.Search(new ShopFilter { TuKhoa = tuKhoa, SoDong = 500 }, onlyActive: false).Items);
    }

    public IActionResult Create()
    {
        LoadLists();
        return View(new DongHo());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(DongHo d, IFormFile? anhBiaFile)
    {
        Validate(d);
        var newImg = ModelState.IsValid ? SaveImage(anhBiaFile) : null;
        if (!ModelState.IsValid) { LoadLists(); return View(d); }

        d.AnhBia = newImg;
        _repo.Insert(d);
        TempData["Msg"] = $"Đã thêm “{d.TenDH}”.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var d = _repo.GetById(id);
        if (d == null) return NotFound();
        LoadLists();
        return View(d);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(DongHo d, IFormFile? anhBiaFile)
    {
        var old = _repo.GetById(d.MaDH);
        if (old == null) return NotFound();

        Validate(d);
        var newImg = ModelState.IsValid ? SaveImage(anhBiaFile) : null;
        if (!ModelState.IsValid) { d.AnhBia = old.AnhBia; LoadLists(); return View(d); }

        d.AnhBia = newImg ?? old.AnhBia;              // tên ảnh cũ lấy từ DB, không tin dữ liệu form
        _repo.Update(d);
        if (newImg != null) DeleteImageFile(old.AnhBia);
        TempData["Msg"] = $"Đã lưu “{d.TenDH}”.";
        return RedirectToAction(nameof(Index));
    }

    // Xóa mềm: ngừng bán / bán lại
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Toggle(int id)
    {
        var d = _repo.GetById(id);
        if (d == null) return NotFound();
        _repo.SetTrangThai(id, d.TrangThai == 1 ? 0 : 1);
        TempData["Msg"] = d.TrangThai == 1 ? $"Đã ngừng bán “{d.TenDH}”." : $"Đã bán lại “{d.TenDH}”.";
        return RedirectToAction(nameof(Index));
    }

    // Xóa cứng: chỉ khi chưa từng có trong đơn hàng nào
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var d = _repo.GetById(id);
        if (d == null) return NotFound();
        var phu = _repo.GetHinhAnh(id);
        if (_repo.DeleteIfNeverSold(id))
        {
            DeleteImageFile(d.AnhBia);
            foreach (var f in phu) DeleteImageFile(f);
            TempData["Msg"] = $"Đã xóa “{d.TenDH}”.";
        }
        else
        {
            TempData["Msg"] = $"“{d.TenDH}” đã từng được bán nên không thể xóa, chỉ có thể ngừng bán.";
        }
        return RedirectToAction(nameof(Index));
    }

    private void Validate(DongHo d)
    {
        if (d.GiaKhuyenMai.HasValue && (d.GiaKhuyenMai <= 0 || d.GiaKhuyenMai > d.GiaBan))
            ModelState.AddModelError(nameof(DongHo.GiaKhuyenMai), "Giá khuyến mãi phải lớn hơn 0 và không vượt quá giá bán");
        if (d.GioiTinh != null && !GioiTinhOk.Contains(d.GioiTinh))
            ModelState.AddModelError(nameof(DongHo.GioiTinh), "Giới tính không hợp lệ");
        if (d.TrangThai is not (0 or 1))
            ModelState.AddModelError(nameof(DongHo.TrangThai), "Trạng thái không hợp lệ");
    }

    private string? SaveImage(IFormFile? file)
    {
        if (file == null || file.Length == 0) return null;
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExt.Contains(ext) || !file.ContentType.StartsWith("image/") || file.Length > 2 * 1024 * 1024)
        {
            ModelState.AddModelError("", "Ảnh phải là .jpg, .png hoặc .webp và không quá 2MB");
            return null;
        }
        var dir = Path.Combine(_env.WebRootPath, "images", "products");
        Directory.CreateDirectory(dir);
        var name = Guid.NewGuid().ToString("N") + ext;       // đổi tên ngẫu nhiên
        using var fs = System.IO.File.Create(Path.Combine(dir, name));
        file.CopyTo(fs);
        return name;
    }

    private void DeleteImageFile(string? name)
    {
        if (string.IsNullOrEmpty(name)) return;
        var path = Path.Combine(_env.WebRootPath, "images", "products", Path.GetFileName(name));
        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
    }

    private void LoadLists()
    {
        ViewBag.ThuongHieus = new SelectList(_danhMuc.GetAll("thuonghieu"), "Ma", "Ten");
        ViewBag.LoaiMays = new SelectList(_danhMuc.GetAll("loaimay"), "Ma", "Ten");
    }
}
