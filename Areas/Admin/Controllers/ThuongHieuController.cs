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
    public class ThuongHieuController : AdminBaseController
    {
        private readonly ChronoDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly ILogger<ThuongHieuController> _log;

        public ThuongHieuController(ChronoDbContext context, IMemoryCache cache, ILogger<ThuongHieuController> log)
        {
            _context = context;
            _cache = cache;
            _log = log;
        }

        // Menu/trang chủ cache 15 phút nên phải xóa cache khi admin thay đổi dữ liệu
        private void XoaCache() { _cache.Remove("ActiveBrands"); _cache.Remove("HomeBrands"); }

        // GET: ThuongHieu
        public async Task<IActionResult> Index()
        {
            return View(await _context.ThuongHieus.ToListAsync());
        }

        // GET: ThuongHieu/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thuongHieu = await _context.ThuongHieus
                .FirstOrDefaultAsync(m => m.MaTh == id);
            if (thuongHieu == null)
            {
                return NotFound();
            }

            return View(thuongHieu);
        }

        // GET: ThuongHieu/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ThuongHieu/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaTh,TenTh,MoTa,TrangThai")] ThuongHieu thuongHieu)
        {
            if (ModelState.IsValid)
            {
                _context.Add(thuongHieu);
                await _context.SaveChangesAsync();
                XoaCache();
                _log.LogInformation("Admin {User} thay đổi ThuongHieu", User.Identity?.Name);
                return RedirectToAction(nameof(Index));
            }
            return View(thuongHieu);
        }

        // GET: ThuongHieu/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thuongHieu = await _context.ThuongHieus.FindAsync(id);
            if (thuongHieu == null)
            {
                return NotFound();
            }
            return View(thuongHieu);
        }

        // POST: ThuongHieu/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaTh,TenTh,MoTa,TrangThai")] ThuongHieu thuongHieu)
        {
            if (id != thuongHieu.MaTh)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(thuongHieu);
                    await _context.SaveChangesAsync();
                    XoaCache();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ThuongHieuExists(thuongHieu.MaTh))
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
            return View(thuongHieu);
        }

        // GET: ThuongHieu/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thuongHieu = await _context.ThuongHieus
                .FirstOrDefaultAsync(m => m.MaTh == id);
            if (thuongHieu == null)
            {
                return NotFound();
            }

            return View(thuongHieu);
        }

        // POST: ThuongHieu/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var thuongHieu = await _context.ThuongHieus.FindAsync(id);
            if (thuongHieu != null)
            {
                _context.ThuongHieus.Remove(thuongHieu);
            }

            try
            {
                await _context.SaveChangesAsync();
                XoaCache();
                _log.LogInformation("Admin {User} xóa ThuongHieu #{Id}", User.Identity?.Name, id);
            }
            catch (DbUpdateException ex)
            {
                _log.LogWarning(ex, "Không xóa được ThuongHieu #{Id}", id);
                TempData["Err"] = "Không xóa được vì vẫn còn đồng hồ thuộc mục này. Hãy chuyển trạng thái sang ngừng sử dụng.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ThuongHieuExists(int id)
        {
            return _context.ThuongHieus.Any(e => e.MaTh == id);
        }
    }
}
