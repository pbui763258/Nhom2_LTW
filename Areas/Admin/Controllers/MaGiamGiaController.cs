using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Areas.Admin.Controllers
{
    public class MaGiamGiaController : AdminBaseController
    {
        private readonly ChronoDbContext _context;
        public MaGiamGiaController(ChronoDbContext context) => _context = context;

        public async Task<IActionResult> Index() =>
            View(await _context.MaGiamGia.OrderByDescending(m => m.MaGg).ToListAsync());

        public IActionResult Create() => View("Form", new MaGiamGia { LoaiGiam = "PT", SoLuong = 1, TrangThai = 1 });

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Ma,LoaiGiam,GiaTri,DonToiThieu,SoLuong,HetHan,TrangThai")] MaGiamGia m)
        {
            if (!await Hop(m)) return View("Form", m);
            _context.Add(m);
            await _context.SaveChangesAsync();
            TempData["Msg"] = "Đã thêm mã giảm giá.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var m = await _context.MaGiamGia.FindAsync(id);
            return m == null ? NotFound() : View("Form", m);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaGg,Ma,LoaiGiam,GiaTri,DonToiThieu,SoLuong,HetHan,TrangThai")] MaGiamGia m)
        {
            if (id != m.MaGg) return NotFound();
            if (!await Hop(m)) return View("Form", m);
            _context.Update(m);
            await _context.SaveChangesAsync();
            TempData["Msg"] = "Đã cập nhật mã giảm giá.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var m = await _context.MaGiamGia.FindAsync(id);
            if (m != null) { _context.MaGiamGia.Remove(m); await _context.SaveChangesAsync(); }
            TempData["Msg"] = "Đã xóa mã giảm giá.";
            return RedirectToAction(nameof(Index));
        }

        // Kiểm tra dữ liệu admin nhập: mã trùng, % > 100, số âm
        private async Task<bool> Hop(MaGiamGia m)
        {
            m.Ma = (m.Ma ?? "").Trim().ToUpperInvariant();
            if (m.Ma.Length is 0 or > 30) ModelState.AddModelError(nameof(m.Ma), "Mã từ 1–30 ký tự.");
            else if (await _context.MaGiamGia.AnyAsync(x => x.Ma == m.Ma && x.MaGg != m.MaGg))
                ModelState.AddModelError(nameof(m.Ma), "Mã này đã tồn tại.");
            if (m.LoaiGiam != "PT" && m.LoaiGiam != "VND") ModelState.AddModelError(nameof(m.LoaiGiam), "Loại giảm không hợp lệ.");
            if (m.GiaTri <= 0 || (m.LoaiGiam == "PT" && m.GiaTri > 100)) ModelState.AddModelError(nameof(m.GiaTri), "Giá trị không hợp lệ (phần trăm tối đa 100).");
            if (m.DonToiThieu < 0) ModelState.AddModelError(nameof(m.DonToiThieu), "Không được âm.");
            if (m.SoLuong < 0) ModelState.AddModelError(nameof(m.SoLuong), "Không được âm.");
            return ModelState.IsValid;
        }
    }
}
