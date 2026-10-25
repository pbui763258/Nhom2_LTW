using ChronoWatch.Models;
using ChronoWatch.Repositories;
using ChronoWatch.Services;
using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.Controllers;

public class TuVanController : Controller
{
    private readonly IDongHoRepository _dongHo;
    private readonly IDanhMucRepository _danhMuc;
    public TuVanController(IDongHoRepository dongHo, IDanhMucRepository danhMuc) { _dongHo = dongHo; _danhMuc = danhMuc; }

    // GET /TuVan?nganSach=2000000-5000000&phongCach=Công sở ...  (gửi bằng GET để kết quả chia sẻ được bằng link)
    public IActionResult Index(TuVanForm f)
    {
        ViewBag.ThuongHieus = _danhMuc.GetAll("thuonghieu", onlyActive: true);
        ViewBag.LoaiMays = _danhMuc.GetAll("loaimay", onlyActive: true);
        ViewBag.ChatLieuDays = _dongHo.GetChatLieuDay();
        if (!f.DaChon) return View((f, (List<GoiY>?)null));

        // Ngân sách và giới tính lọc ngay trong SQL; phần chấm điểm làm trong Services/TuVan.cs
        var (tu, den) = f.Khoang();
        var ds = _dongHo.Search(new ShopFilter { GiaTu = tu, GiaDen = den, GioiTinh = null, SoDong = 500 }).Items;
        return View((f, TuVan.Xep(ds, f)));
    }
}
