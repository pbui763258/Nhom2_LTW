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
    public class DonHangController : AdminBaseController
    {
        private readonly ChronoDbContext _context;

        public DonHangController(ChronoDbContext context)
        {
            _context = context;
        }

        // GET: DonHang
        public async Task<IActionResult> Index()
        {
            var chronoDbContext = _context.DonHangs.Include(d => d.MaNvxuLyNavigation).Include(d => d.MaTkNavigation);
            return View(await chronoDbContext.ToListAsync());
        }

        // GET: DonHang/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var donHang = await _context.DonHangs
                .Include(d => d.MaNvxuLyNavigation)
                .Include(d => d.MaTkNavigation)
                .FirstOrDefaultAsync(m => m.MaDon == id);
            if (donHang == null)
            {
                return NotFound();
            }

            return View(donHang);
        }

        // GET: DonHang/Create
        public IActionResult Create()
        {
            ViewData["MaNvxuLy"] = new SelectList(_context.NhanViens, "MaNv", "MaNv");
            ViewData["MaTk"] = new SelectList(_context.TaiKhoans, "MaTk", "MaTk");
            return View();
        }

        // POST: DonHang/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaDon,MaTk,NgayDat,HoTenNhan,SoDienThoai,DiaChi,GhiChu,PhuongThucTt,TongTien,MaGiamGia,TienGiam,TrangThaiThanhToan,TrangThai,MaNvxuLy")] DonHang donHang)
        {
            if (ModelState.IsValid)
            {
                _context.Add(donHang);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaNvxuLy"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", donHang.MaNvxuLy);
            ViewData["MaTk"] = new SelectList(_context.TaiKhoans, "MaTk", "MaTk", donHang.MaTk);
            return View(donHang);
        }

        // GET: DonHang/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang == null)
            {
                return NotFound();
            }
            ViewData["MaNvxuLy"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", donHang.MaNvxuLy);
            ViewData["MaTk"] = new SelectList(_context.TaiKhoans, "MaTk", "MaTk", donHang.MaTk);
            return View(donHang);
        }

        // POST: DonHang/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaDon,MaTk,NgayDat,HoTenNhan,SoDienThoai,DiaChi,GhiChu,PhuongThucTt,TongTien,MaGiamGia,TienGiam,TrangThaiThanhToan,TrangThai,MaNvxuLy")] DonHang donHang)
        {
            if (id != donHang.MaDon)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(donHang);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DonHangExists(donHang.MaDon))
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
            ViewData["MaNvxuLy"] = new SelectList(_context.NhanViens, "MaNv", "MaNv", donHang.MaNvxuLy);
            ViewData["MaTk"] = new SelectList(_context.TaiKhoans, "MaTk", "MaTk", donHang.MaTk);
            return View(donHang);
        }

        // GET: DonHang/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var donHang = await _context.DonHangs
                .Include(d => d.MaNvxuLyNavigation)
                .Include(d => d.MaTkNavigation)
                .FirstOrDefaultAsync(m => m.MaDon == id);
            if (donHang == null)
            {
                return NotFound();
            }

            return View(donHang);
        }

        // POST: DonHang/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang != null)
            {
                _context.DonHangs.Remove(donHang);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DonHangExists(int id)
        {
            return _context.DonHangs.Any(e => e.MaDon == id);
        }
    }
}
