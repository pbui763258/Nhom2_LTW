using System.Security.Claims;
using ChronoWatch.Models;
using ChronoWatch.Repositories;
using ChronoWatch.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.Controllers;

public class CartController : Controller
{
    private const string KeyMa = "ma";   // mã giảm giá đang áp dụng (lưu trong Session)
    private readonly IDongHoRepository _dongHo;
    private readonly IDonHangRepository _donHang;
    private readonly IMaGiamGiaRepository _giamGia;
    public CartController(IDongHoRepository dongHo, IDonHangRepository donHang, IMaGiamGiaRepository giamGia)
    { _dongHo = dongHo; _donHang = donHang; _giamGia = giamGia; }

    // Đọc giỏ: bỏ mẫu đã ngừng bán / hết hàng, hạ số lượng nếu vượt tồn kho
    private List<CartLine> Lines()
    {
        var gio = GioHang.Get(HttpContext.Session);
        var lines = new List<CartLine>();
        foreach (var (id, sl) in gio.ToList())
        {
            var d = _dongHo.GetById(id, onlyActive: true);
            if (d == null || d.SoLuongTon <= 0) { gio.Remove(id); continue; }
            var q = Math.Min(sl, d.SoLuongTon);
            gio[id] = q;
            lines.Add(new CartLine(d, q));
        }
        GioHang.Save(HttpContext.Session, gio);
        return lines;
    }

    // Kiểm tra lại mã giảm giá mỗi lần xem (mã có thể hết hạn/hết lượt, hoặc giỏ đổi làm đơn không đủ mức tối thiểu)
    private (MaGiamGia? G, decimal Giam) GiamHienTai(decimal tamTinh)
    {
        var ma = HttpContext.Session.GetString(KeyMa);
        if (string.IsNullOrEmpty(ma)) return (null, 0);
        var g = _giamGia.GetByMa(ma);
        var (tien, loi) = GiamGia.Tinh(g, tamTinh, DateTime.Now);
        if (loi != null) { HttpContext.Session.Remove(KeyMa); TempData["Err"] = loi; return (null, 0); }
        return (g, tien);
    }

    public IActionResult Index()
    {
        var lines = Lines();
        var (g, giam) = GiamHienTai(lines.Sum(l => l.Tien));
        ViewBag.Ma = g?.Ma; ViewBag.Giam = giam;
        return View(lines);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Add(int id, int sl = 1)
    {
        var d = _dongHo.GetById(id, onlyActive: true);
        if (d == null || d.SoLuongTon <= 0) { TempData["Err"] = "Sản phẩm đã hết hàng."; return this.QuayLai(); }
        var gio = GioHang.Get(HttpContext.Session);
        gio[id] = Math.Min(gio.GetValueOrDefault(id) + Math.Clamp(sl, 1, 99), d.SoLuongTon);
        GioHang.Save(HttpContext.Session, gio);
        TempData["Msg"] = $"Đã thêm “{d.TenDH}” vào giỏ hàng.";
        return this.QuayLai();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Update(int id, int sl)
    {
        var gio = GioHang.Get(HttpContext.Session);
        if (gio.ContainsKey(id)) { if (sl <= 0) gio.Remove(id); else gio[id] = Math.Min(sl, 99); }
        GioHang.Save(HttpContext.Session, gio);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Remove(int id) => Update(id, 0);

    // ---------- Mã giảm giá ----------
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ApDungMa(string? ma)
    {
        var g = string.IsNullOrWhiteSpace(ma) ? null : _giamGia.GetByMa(ma);
        var (_, loi) = GiamGia.Tinh(g, Lines().Sum(l => l.Tien), DateTime.Now);
        if (loi != null) TempData["Err"] = loi;
        else { HttpContext.Session.SetString(KeyMa, g!.Ma); TempData["Msg"] = $"Đã áp dụng mã {g.Ma}: {g.MoTaGiam}."; }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult BoMa() { HttpContext.Session.Remove(KeyMa); return RedirectToAction(nameof(Index)); }

    // ---------- Thanh toán (phải đăng nhập) ----------
    private CheckoutViewModel Fill(CheckoutViewModel m, List<CartLine> lines)
    {
        m.Lines = lines;
        m.TamTinh = lines.Sum(l => l.Tien);
        var (g, giam) = GiamHienTai(m.TamTinh);
        m.Ma = g?.Ma; m.Giam = giam;
        m.Tong = m.TamTinh - giam;
        return m;
    }

    private int MaTK => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [Authorize]
    public IActionResult Checkout()
    {
        var lines = Lines();
        if (lines.Count == 0) return RedirectToAction(nameof(Index));
        var truoc = _donHang.GanNhat(MaTK);   // điền sẵn từ đơn gần nhất
        return View(Fill(new CheckoutViewModel
        {
            HoTenNhan = truoc?.HoTenNhan ?? User.FindFirstValue("HoTen") ?? "",
            SoDienThoai = truoc?.SoDienThoai ?? "",
            DiaChi = truoc?.DiaChi ?? ""
        }, lines));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public IActionResult Checkout(CheckoutViewModel m)
    {
        var lines = Lines();
        if (lines.Count == 0) return RedirectToAction(nameof(Index));
        if (ModelState.IsValid)
        {
            var ghiChu = string.IsNullOrWhiteSpace(m.GhiChu) ? null : m.GhiChu.Trim();
            var (maDon, loi) = _donHang.Create(MaTK, m.HoTenNhan.Trim(), m.SoDienThoai.Trim(), m.DiaChi.Trim(), ghiChu, m.PhuongThucTT,
                HttpContext.Session.GetString(KeyMa), lines.ToDictionary(l => l.D.MaDH, l => l.Sl));
            if (loi == null)
            {
                GioHang.Clear(HttpContext.Session);
                HttpContext.Session.Remove(KeyMa);
                TempData["Msg"] = "Đặt hàng thành công! Chrono sẽ liên hệ xác nhận sớm.";
                return RedirectToAction("Details", "DonHang", new { id = maDon });
            }
            ModelState.AddModelError("", loi);
        }
        return View(Fill(m, lines));
    }
}
