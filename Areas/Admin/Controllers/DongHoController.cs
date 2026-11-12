using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ChronoWatch.Data;
using ChronoWatch.Models;
using ChronoWatch.Areas.Admin.Controllers;

namespace ChronoWatch.Areas_Admin_Controllers
{
    public class DongHoController : AdminBaseController
    {
        private readonly ChronoDbContext _context;

        public DongHoController(ChronoDbContext context)
        {
            _context = context;
        }

        // GET: DongHo
        public async Task<IActionResult> Index()
        {
            var chronoDbContext = _context.DongHos.Include(d => d.MaLmNavigation).Include(d => d.MaThNavigation);
            return View(await chronoDbContext.ToListAsync());
        }

        // GET: DongHo/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dongHo = await _context.DongHos
                .Include(d => d.MaLmNavigation)
                .Include(d => d.MaThNavigation)
                .FirstOrDefaultAsync(m => m.MaDh == id);
            if (dongHo == null)
            {
                return NotFound();
            }

            return View(dongHo);
        }

        // GET: DongHo/Create
        public IActionResult Create()
        {
            ViewData["MaLm"] = new SelectList(_context.LoaiMays, "MaLm", "MaLm");
            ViewData["MaTh"] = new SelectList(_context.ThuongHieus, "MaTh", "MaTh");
            return View();
        }

        // POST: DongHo/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaDh,TenDh,MaTh,MaLm,GiaBan,GiaKhuyenMai,SoLuongTon,AnhBia,ChatLieuDay,Kinh,GioiTinh,DuongKinh,ChongNuoc,BaoHanh,MoTa,PhongCach,TrangThai,NgayTao")] DongHo dongHo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(dongHo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaLm"] = new SelectList(_context.LoaiMays, "MaLm", "MaLm", dongHo.MaLm);
            ViewData["MaTh"] = new SelectList(_context.ThuongHieus, "MaTh", "MaTh", dongHo.MaTh);
            return View(dongHo);
        }

        // GET: DongHo/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dongHo = await _context.DongHos.FindAsync(id);
            if (dongHo == null)
            {
                return NotFound();
            }
            ViewData["MaLm"] = new SelectList(_context.LoaiMays, "MaLm", "MaLm", dongHo.MaLm);
            ViewData["MaTh"] = new SelectList(_context.ThuongHieus, "MaTh", "MaTh", dongHo.MaTh);
            return View(dongHo);
        }

        // POST: DongHo/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaDh,TenDh,MaTh,MaLm,GiaBan,GiaKhuyenMai,SoLuongTon,AnhBia,ChatLieuDay,Kinh,GioiTinh,DuongKinh,ChongNuoc,BaoHanh,MoTa,PhongCach,TrangThai,NgayTao")] DongHo dongHo)
        {
            if (id != dongHo.MaDh)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(dongHo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DongHoExists(dongHo.MaDh))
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
            ViewData["MaLm"] = new SelectList(_context.LoaiMays, "MaLm", "MaLm", dongHo.MaLm);
            ViewData["MaTh"] = new SelectList(_context.ThuongHieus, "MaTh", "MaTh", dongHo.MaTh);
            return View(dongHo);
        }

        // GET: DongHo/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dongHo = await _context.DongHos
                .Include(d => d.MaLmNavigation)
                .Include(d => d.MaThNavigation)
                .FirstOrDefaultAsync(m => m.MaDh == id);
            if (dongHo == null)
            {
                return NotFound();
            }

            return View(dongHo);
        }

        // POST: DongHo/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dongHo = await _context.DongHos.FindAsync(id);
            if (dongHo != null)
            {
                _context.DongHos.Remove(dongHo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DongHoExists(int id)
        {
            return _context.DongHos.Any(e => e.MaDh == id);
        }
    }
}
