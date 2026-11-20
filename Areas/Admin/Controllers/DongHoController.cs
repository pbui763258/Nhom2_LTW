using ChronoWatch.Data;
using ChronoWatch.Models;
using ChronoWatch.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Areas.Admin.Controllers
{
    public class DongHoController : AdminBaseController
    {
        private static readonly string[] AnhHopLe = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long AnhToiDa = 2 * 1024 * 1024;

        private readonly ChronoDbContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<DongHoController> _log;
        public DongHoController(ChronoDbContext db, IWebHostEnvironment env, ILogger<DongHoController> log) { _db = db; _env = env; _log = log; }

        public async Task<IActionResult> Index(string? q)
        {
            var ds = _db.DongHos.AsNoTracking().Include(d => d.MaThNavigation).Include(d => d.MaLmNavigation).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q)) ds = ds.Where(d => d.TenDh.Contains(q.Trim()));
            ViewBag.Q = q;
            return View(await ds.OrderByDescending(d => d.MaDh).ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            await NapDanhMuc();
            return View("Form", new DongHoFormViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DongHoFormViewModel vm)
        {
            if (!await HopLe(vm)) { await NapDanhMuc(); return View("Form", vm); }
            var d = new DongHo { NgayTao = DateTime.Now };
            Ghep(d, vm);
            d.AnhBia = await LuuAnh(vm.AnhBiaFile);
            _db.DongHos.Add(d);
            await _db.SaveChangesAsync();
            _log.LogInformation("Admin {User} thêm đồng hồ #{Id} {Ten}", User.Identity?.Name, d.MaDh, d.TenDh);
            TempData["Msg"] = "Đã thêm đồng hồ.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var d = await _db.DongHos.AsNoTracking().FirstOrDefaultAsync(x => x.MaDh == id);
            if (d == null) return NotFound();
            await NapDanhMuc();
            return View("Form", new DongHoFormViewModel
            {
                MaDh = d.MaDh, TenDh = d.TenDh, MaTh = d.MaTh, MaLm = d.MaLm, GiaBan = d.GiaBan, GiaKhuyenMai = d.GiaKhuyenMai,
                SoLuongTon = d.SoLuongTon, GioiTinh = d.GioiTinh, PhongCach = d.PhongCach, ChatLieuDay = d.ChatLieuDay, Kinh = d.Kinh,
                DuongKinh = d.DuongKinh, ChongNuoc = d.ChongNuoc, BaoHanh = d.BaoHanh, MoTa = d.MoTa, DangBan = d.TrangThai == 1, AnhBia = d.AnhBia
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DongHoFormViewModel vm)
        {
            if (id != vm.MaDh) return NotFound();
            var d = await _db.DongHos.FirstOrDefaultAsync(x => x.MaDh == id);
            if (d == null) return NotFound();
            if (!await HopLe(vm)) { vm.AnhBia = d.AnhBia; await NapDanhMuc(); return View("Form", vm); }
            Ghep(d, vm);
            var anhMoi = await LuuAnh(vm.AnhBiaFile);
            if (anhMoi != null) d.AnhBia = anhMoi;   // không chọn ảnh mới thì giữ ảnh cũ
            await _db.SaveChangesAsync();
            _log.LogInformation("Admin {User} sửa đồng hồ #{Id} {Ten}", User.Identity?.Name, d.MaDh, d.TenDh);
            TempData["Msg"] = "Đã cập nhật đồng hồ.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var d = await _db.DongHos.FirstOrDefaultAsync(x => x.MaDh == id);
            if (d == null) return NotFound();

            // Đã từng bán thì không xóa để giữ lịch sử đơn hàng/thống kê: chuyển sang ngừng bán.
            if (await _db.ChiTietDonHangs.AnyAsync(c => c.MaDh == id)) return NgungBan(d, "đã có đơn hàng");
            try
            {
                _db.DongHos.Remove(d);
                await _db.SaveChangesAsync();
                _log.LogInformation("Admin {User} xóa đồng hồ #{Id} {Ten}", User.Identity?.Name, id, d.TenDh);
                TempData["Msg"] = "Đã xóa đồng hồ.";
            }
            catch (DbUpdateException ex)
            {
                _log.LogWarning(ex, "Không xóa được đồng hồ #{Id}", id);
                _db.ChangeTracker.Clear();
                var d2 = await _db.DongHos.FirstAsync(x => x.MaDh == id);
                return NgungBan(d2, "còn dữ liệu liên quan");
            }
            return RedirectToAction(nameof(Index));
        }

        private IActionResult NgungBan(DongHo d, string lyDo)
        {
            d.TrangThai = 0;
            _db.SaveChanges();
            _log.LogInformation("Admin {User} ngừng bán đồng hồ #{Id} ({LyDo})", User.Identity?.Name, d.MaDh, lyDo);
            TempData["Err"] = $"Đồng hồ {lyDo} nên được chuyển sang “ngừng bán” thay vì xóa.";
            return RedirectToAction(nameof(Index));
        }

        private async Task NapDanhMuc()
        {
            ViewBag.ThuongHieus = new SelectList(await _db.ThuongHieus.AsNoTracking().OrderBy(t => t.TenTh).ToListAsync(), "MaTh", "TenTh");
            ViewBag.LoaiMays = new SelectList(await _db.LoaiMays.AsNoTracking().OrderBy(l => l.TenLm).ToListAsync(), "MaLm", "TenLm");
        }

        // Kiểm tra thêm các luật mà Data Annotation không diễn đạt được
        private async Task<bool> HopLe(DongHoFormViewModel vm)
        {
            if (vm.GiaKhuyenMai.HasValue && vm.GiaKhuyenMai >= vm.GiaBan)
                ModelState.AddModelError(nameof(vm.GiaKhuyenMai), "Giá khuyến mãi phải nhỏ hơn giá bán.");
            if (!string.IsNullOrEmpty(vm.GioiTinh) && !DongHo.DanhSachGioiTinh.Contains(vm.GioiTinh))
                ModelState.AddModelError(nameof(vm.GioiTinh), "Giới tính không hợp lệ.");
            if (!string.IsNullOrEmpty(vm.PhongCach) && !DongHo.DanhSachPhongCach.Contains(vm.PhongCach))
                ModelState.AddModelError(nameof(vm.PhongCach), "Phong cách không hợp lệ.");
            if (!await _db.ThuongHieus.AnyAsync(t => t.MaTh == vm.MaTh)) ModelState.AddModelError(nameof(vm.MaTh), "Thương hiệu không tồn tại.");
            if (!await _db.LoaiMays.AnyAsync(l => l.MaLm == vm.MaLm)) ModelState.AddModelError(nameof(vm.MaLm), "Loại máy không tồn tại.");
            var f = vm.AnhBiaFile;
            if (f != null && f.Length > 0)
            {
                if (!AnhHopLe.Contains(Path.GetExtension(f.FileName).ToLowerInvariant())) ModelState.AddModelError(nameof(vm.AnhBiaFile), "Chỉ nhận ảnh .jpg, .png, .webp.");
                else if (f.Length > AnhToiDa) ModelState.AddModelError(nameof(vm.AnhBiaFile), "Ảnh tối đa 2 MB.");
            }
            return ModelState.IsValid;
        }

        private static void Ghep(DongHo d, DongHoFormViewModel vm)
        {
            d.TenDh = vm.TenDh.Trim(); d.MaTh = vm.MaTh; d.MaLm = vm.MaLm;
            d.GiaBan = vm.GiaBan; d.GiaKhuyenMai = vm.GiaKhuyenMai; d.SoLuongTon = vm.SoLuongTon;
            d.GioiTinh = vm.GioiTinh; d.PhongCach = vm.PhongCach;
            d.ChatLieuDay = vm.ChatLieuDay?.Trim(); d.Kinh = vm.Kinh?.Trim();
            d.DuongKinh = vm.DuongKinh; d.ChongNuoc = vm.ChongNuoc; d.BaoHanh = vm.BaoHanh;
            d.MoTa = vm.MoTa?.Trim(); d.TrangThai = vm.DangBan ? 1 : 0;
        }

        // shortcut: chỉ kiểm tra đuôi file + dung lượng, chưa kiểm tra nội dung ảnh; nâng cấp nếu cho người ngoài tải ảnh.
        private async Task<string?> LuuAnh(IFormFile? f)
        {
            if (f == null || f.Length == 0) return null;
            var ten = Guid.NewGuid().ToString("N") + Path.GetExtension(f.FileName).ToLowerInvariant();
            var dir = Path.Combine(_env.WebRootPath, "images", "products");
            Directory.CreateDirectory(dir);
            await using var fs = System.IO.File.Create(Path.Combine(dir, ten));
            await f.CopyToAsync(fs);
            return ten;
        }
    }
}
