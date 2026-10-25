using ChronoWatch.Models;
using ChronoWatch.Repositories;
using System.Security.Claims;
using ChronoWatch.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.Controllers;

public class ShopController : Controller
{
    private readonly IDongHoRepository _dongHo;
    private readonly IDanhMucRepository _danhMuc;
    private readonly IDanhGiaRepository _danhGia;
    public ShopController(IDongHoRepository dongHo, IDanhMucRepository danhMuc, IDanhGiaRepository danhGia)
    {
        _dongHo = dongHo; _danhMuc = danhMuc; _danhGia = danhGia;
    }

    // /Shop?maTH=1&maTH=3&maLM=2&giaDen=6000000&tuKhoa=casio&sapXep=giatang&trang=2
    public IActionResult Index(ShopFilter f)
    {
        f.Trang = Math.Max(1, f.Trang);
        f.SoDong = 12;
        var (items, total) = _dongHo.Search(f, onlyActive: true);
        var vm = new ShopViewModel
        {
            Items = items,
            Filter = f,
            Total = total,
            TotalPages = (int)Math.Ceiling(total / (double)f.SoDong),
            ThuongHieus = _danhMuc.GetAll("thuonghieu", onlyActive: true),
            LoaiMays = _danhMuc.GetAll("loaimay", onlyActive: true),
            ChatLieuDays = _dongHo.GetChatLieuDay()
        };
        return View(vm);
    }

    // Nội dung thanh trượt "Xem nhanh" (gọi bằng fetch từ site.js)
    public IActionResult QuickView(int id)
    {
        var d = _dongHo.GetById(id, onlyActive: true);
        if (d == null) return NotFound();
        ViewBag.HinhAnh = _dongHo.GetHinhAnh(id);
        return PartialView("_QuickView", d);
    }

    public IActionResult Details(int id)
    {
        var d = _dongHo.GetById(id, onlyActive: true);
        if (d == null) return NotFound();
        ViewBag.HinhAnh = _dongHo.GetHinhAnh(id);
        ViewBag.DanhGia = _danhGia.GetByDongHo(id);
        ViewBag.DaXem = _dongHo.GetByIds(DaXem.Get(HttpContext.Session).Where(x => x != id).Take(4));   // xem trước khi ghi mẫu này vào danh sách
        DaXem.Add(HttpContext.Session, id);
        // Liên quan: cùng thương hiệu trước, chưa đủ 4 thì bổ sung cùng loại máy
        var lienQuan = _dongHo.Search(new ShopFilter { MaTH = new List<int> { d.MaTH }, SoDong = 8 }).Items
                              .Where(x => x.MaDH != d.MaDH).ToList();
        if (lienQuan.Count < 4)
            lienQuan.AddRange(_dongHo.Search(new ShopFilter { MaLM = d.MaLM, SoDong = 8 }).Items
                                     .Where(x => x.MaDH != d.MaDH && lienQuan.All(y => y.MaDH != x.MaDH)));
        ViewBag.CungHang = lienQuan.Take(4).ToList();
        return View(d);
    }

    // Gợi ý khi gõ ô tìm kiếm trên thanh menu (JSON, tối đa 6 mẫu)
    public IActionResult Goiy(string? q)
    {
        if (string.IsNullOrWhiteSpace(q) || q.Trim().Length < 2) return Json(Array.Empty<object>());
        var (items, _) = _dongHo.Search(new ShopFilter { TuKhoa = q, SoDong = 6 });
        return Json(items.Select(d => new
        {
            ten = d.TenDH, hang = d.TenTH, gia = d.GiaHienTaiText,
            anh = Url.Product(d.AnhBia), url = Url.Action("Details", "Shop", new { id = d.MaDH })
        }));
    }

    // /Shop/SoSanh?id=1&id=2&id=3
    public IActionResult SoSanh(int[] id) =>
        View(id.Distinct().Take(3).Select(i => _dongHo.GetById(i, onlyActive: true)).OfType<DongHo>().ToList());

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public IActionResult DanhGia(int id, int soSao, string? noiDung)
    {
        if (_dongHo.GetById(id, onlyActive: true) == null) return NotFound();
        if (soSao is < 1 or > 5) TempData["Err"] = "Hãy chọn số sao từ 1 đến 5.";
        else
        {
            noiDung = noiDung?.Trim();
            if (noiDung is { Length: > 1000 }) noiDung = noiDung[..1000];
            _danhGia.Save(id, int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), soSao,
                          string.IsNullOrEmpty(noiDung) ? null : noiDung);
            TempData["Msg"] = "Cảm ơn bạn đã đánh giá!";
        }
        return RedirectToAction(nameof(Details), null, new { id }, "danh-gia");   // quay về tab Đánh giá
    }
}
