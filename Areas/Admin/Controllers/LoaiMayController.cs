using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ChronoWatch.Data;
using ChronoWatch.Models;

namespace ChronoWatch.Areas.Admin.Controllers
{
    public class LoaiMayController : AdminBaseController
    {
        private readonly ChronoDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly ILogger<LoaiMayController> _log;

        public LoaiMayController(ChronoDbContext context, IMemoryCache cache, ILogger<LoaiMayController> log)
        {
            _context = context;
            _cache = cache;
            _log = log;
        }

        // Menu/trang chủ cache 15 phút nên phải xóa cache khi admin thay đổi dữ liệu
        private void XoaCache() { _cache.Remove("HomeLoaiMays"); }

        // GET: LoaiMay
        public async Task<IActionResult> Index()
        {
            return View(await _context.LoaiMays.ToListAsync());
        }

        // GET: LoaiMay/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiMay = await _context.LoaiMays
                .FirstOrDefaultAsync(m => m.MaLm == id);
            if (loaiMay == null)
            {
                return NotFound();
            }

            return View(loaiMay);
        }

        // GET: LoaiMay/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: LoaiMay/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaLm,TenLm,MoTa,TrangThai")] LoaiMay loaiMay)
        {
            if (ModelState.IsValid)
            {
                _context.Add(loaiMay);
                await _context.SaveChangesAsync();
                XoaCache();
                _log.LogInformation("Admin {User} thay đổi LoaiMay", User.Identity?.Name);
                return RedirectToAction(nameof(Index));
            }
            return View(loaiMay);
        }

        // GET: LoaiMay/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiMay = await _context.LoaiMays.FindAsync(id);
            if (loaiMay == null)
            {
                return NotFound();
            }
            return View(loaiMay);
        }

        // POST: LoaiMay/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaLm,TenLm,MoTa,TrangThai")] LoaiMay loaiMay)
        {
            if (id != loaiMay.MaLm)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(loaiMay);
                    await _context.SaveChangesAsync();
                    XoaCache();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LoaiMayExists(loaiMay.MaLm))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(loaiMay);
        }

        // GET: LoaiMay/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiMay = await _context.LoaiMays
                .FirstOrDefaultAsync(m => m.MaLm == id);
            if (loaiMay == null)
            {
                return NotFound();
            }

            return View(loaiMay);
        }

        // POST: LoaiMay/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var loaiMay = await _context.LoaiMays.FindAsync(id);
            if (loaiMay != null)
            {
                _context.LoaiMays.Remove(loaiMay);
            }

            try
            {
                await _context.SaveChangesAsync();
                XoaCache();
                _log.LogInformation("Admin {User} xóa LoaiMay #{Id}", User.Identity?.Name, id);
            }
            catch (DbUpdateException ex)
            {
                _log.LogWarning(ex, "Không xóa được LoaiMay #{Id}", id);
                TempData["Err"] = "Không xóa được vì vẫn còn đồng hồ thuộc mục này. Hãy chuyển trạng thái sang ngừng sử dụng.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool LoaiMayExists(int id)
        {
            return _context.LoaiMays.Any(e => e.MaLm == id);
        }
    }
}
