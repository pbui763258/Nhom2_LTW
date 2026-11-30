using System.Security.Claims;
using ChronoWatch.Data;
using ChronoWatch.Models;
using ChronoWatch.Services;
using ChronoWatch.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Controllers
{
    public class CartController : Controller
    {
        private readonly ChronoDbContext _db;
        private readonly ILogger<CartController> _log;

        public CartController(ChronoDbContext db, ILogger<CartController> log)
        {
            _db = db;
            _log = log;
        }

        private bool LaAdmin => User.IsInRole(AppRoles.Admin);

        public async Task<IActionResult> Index()
        {
            if (LaAdmin)
            {
                TempData["Err"] = "Tài khoản quản trị viên không sử dụng chức năng giỏ hàng.";
                return RedirectToAction("Index", "Home", new { area = "Admin" });
            }
            return View(await LayGio());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int id, int sl = 1)
        {
            if (LaAdmin)
            {
                const string errAdmin = "Tài khoản Admin không thể thêm sản phẩm vào giỏ hàng.";
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { ok = false, count = 0, err = errAdmin });
                TempData["Err"] = errAdmin;
                return this.QuayLai("Index", "Home");
            }

            var d = await _db.DongHos.AsNoTracking().FirstOrDefaultAsync(x => x.MaDh == id && x.TrangThai == 1);
            if (d == null) return NotFound();

            var gio = GioHang.Get(HttpContext.Session);
            var moi = gio.GetValueOrDefault(id) + Math.Max(1, sl);
            string? msg = null, err = null;

            if (moi > d.SoLuongTon)
            {
                moi = d.SoLuongTon;
                err = d.SoLuongTon == 0 ? "Sản phẩm đã hết hàng." : $"Chỉ còn {d.SoLuongTon} sản phẩm “{d.TenDh}”.";
            }
            else
            {
                msg = $"Đã thêm “{d.TenDh}” vào giỏ hàng.";
            }

            if (moi > 0) { gio[id] = moi; GioHang.Save(HttpContext.Session, gio); }

            // Nếu gọi từ JS (AJAX) -> trả JSON, không reload trang
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return Json(new { ok = err == null, count = gio.Values.Sum(), msg, err });

            if (err != null) TempData["Err"] = err; else TempData["Msg"] = msg;
            return this.QuayLai(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Update(int id, int sl)
        {
            if (LaAdmin) return RedirectToAction("Index", "Home", new { area = "Admin" });

            var gio = GioHang.Get(HttpContext.Session);
            if (gio.ContainsKey(id))
            {
                if (sl <= 0) gio.Remove(id); else gio[id] = sl;   // LayGio() sẽ chặn vượt tồn kho
                GioHang.Save(HttpContext.Session, gio);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            if (LaAdmin) return RedirectToAction("Index", "Home", new { area = "Admin" });

            var gio = GioHang.Get(HttpContext.Session);
            if (gio.Remove(id)) GioHang.Save(HttpContext.Session, gio);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = AppRoles.KhachHang)]
        public async Task<IActionResult> Checkout()
        {
            var gio = await LayGio();
            if (!gio.Lines.Any()) return RedirectToAction(nameof(Index));
            return View(new CheckoutViewModel { HoTenNhan = User.FindFirst("HoTen")?.Value ?? "", Cart = gio });
        }

        [Authorize(Roles = AppRoles.KhachHang), HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel vm, string? nut)
        {
            var gio = await LayGio();
            if (!gio.Lines.Any()) return RedirectToAction(nameof(Index));
            vm.Cart = gio;
            vm.MaGiamGia = string.IsNullOrWhiteSpace(vm.MaGiamGia) ? null : vm.MaGiamGia.Trim().ToUpperInvariant();
            vm.TienGiam = 0;

            MaGiamGia? g = null;
            string? loiMa = null;
            if (vm.MaGiamGia != null)
            {
                g = await _db.MaGiamGia.AsNoTracking().FirstOrDefaultAsync(m => m.Ma == vm.MaGiamGia);
                var (tien, loi) = GiamGia.Tinh(g, gio.Tong, DateTime.Now);
                if (loi != null) loiMa = loi; else vm.TienGiam = tien;
            }

            if (nut == "apdung")
            {
                ModelState.Clear();
                if (loiMa != null) ModelState.AddModelError(nameof(vm.MaGiamGia), loiMa);
                else if (vm.MaGiamGia != null) TempData["Msg"] = $"Đã áp dụng mã {vm.MaGiamGia}.";
                return View(vm);
            }

            if (loiMa != null) ModelState.AddModelError(nameof(vm.MaGiamGia), loiMa);
            if (vm.PhuongThucTt != "COD" && vm.PhuongThucTt != "CK") ModelState.AddModelError(nameof(vm.PhuongThucTt), "Phương thức thanh toán không hợp lệ.");
            if (!ModelState.IsValid) return View(vm);

            var maTk = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await using var tx = await _db.Database.BeginTransactionAsync();   

            foreach (var l in gio.Lines)
            {
                var ma = l.Sp.MaDh; var sl = l.Sl;
                var n = await _db.DongHos.Where(d => d.MaDh == ma && d.TrangThai == 1 && d.SoLuongTon >= sl)
                    .ExecuteUpdateAsync(s => s.SetProperty(d => d.SoLuongTon, d => d.SoLuongTon - sl));
                if (n == 0)
                {
                    ModelState.AddModelError("", $"“{l.Sp.TenDh}” không còn đủ hàng. Vui lòng kiểm tra lại giỏ hàng.");
                    return View(vm);
                }
            }
            if (g != null)
            {
                var maGg = g.MaGg;
                var n = await _db.MaGiamGia.Where(m => m.MaGg == maGg && m.SoLuong > 0)
                    .ExecuteUpdateAsync(s => s.SetProperty(m => m.SoLuong, m => m.SoLuong - 1));
                if (n == 0) { ModelState.AddModelError(nameof(vm.MaGiamGia), "Mã giảm giá đã hết lượt dùng."); return View(vm); }
            }

            var don = new DonHang
            {
                MaTk = maTk,
                NgayDat = DateTime.Now,
                HoTenNhan = vm.HoTenNhan.Trim(),
                SoDienThoai = vm.SoDienThoai.Trim(),
                DiaChi = vm.DiaChi.Trim(),
                GhiChu = vm.GhiChu?.Trim(),
                PhuongThucTt = vm.PhuongThucTt,
                MaGiamGia = g?.Ma,
                TienGiam = vm.TienGiam,
                TongTien = gio.Tong - vm.TienGiam,   
                TrangThaiThanhToan = 0,
                TrangThai = 0
            };
            foreach (var l in gio.Lines)
                don.ChiTietDonHangs.Add(new ChiTietDonHang { MaDh = l.Sp.MaDh, SoLuong = l.Sl, DonGia = l.Sp.GiaHienTai });
            don.LichSuDons.Add(new LichSuDon { TrangThai = 0, ThoiGian = DateTime.Now });

            try
            {
                _db.DonHangs.Add(don);
                await _db.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch (DbUpdateException ex)
            {
                _log.LogError(ex, "Lưu đơn hàng thất bại cho tài khoản {MaTk}", maTk);
                ModelState.AddModelError("", "Không lưu được đơn hàng, vui lòng thử lại.");
                return View(vm);
            }

            GioHang.Clear(HttpContext.Session);
            _log.LogInformation("Tài khoản {MaTk} đặt đơn #{MaDon}, tổng {Tong}", maTk, don.MaDon, don.TongTien);
            TempData["Msg"] = $"Đặt hàng thành công! Mã đơn của bạn là #{don.MaDon}.";
            return RedirectToAction("Details", "DonHang", new { id = don.MaDon });
        }

        private async Task<CartViewModel> LayGio()
        {
            var gio = GioHang.Get(HttpContext.Session);
            var ids = gio.Keys.ToList();
            var sp = await _db.DongHos.AsNoTracking().Where(d => ids.Contains(d.MaDh) && d.TrangThai == 1).ToListAsync();
            var vm = new CartViewModel();
            foreach (var d in sp.OrderBy(d => ids.IndexOf(d.MaDh)))
            {
                var sl = Math.Min(gio[d.MaDh], d.SoLuongTon);
                if (sl > 0) vm.Lines.Add(new CartLine { Sp = d, Sl = sl });
            }
            GioHang.Save(HttpContext.Session, vm.Lines.ToDictionary(l => l.Sp.MaDh, l => l.Sl));
            return vm;
        }
    }
}