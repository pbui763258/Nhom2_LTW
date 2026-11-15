using ChronoWatch.Data;
using ChronoWatch.Models;
using ChronoWatch.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Controllers
{
    public class ShopController : Controller
    {
        private readonly ChronoDbContext _context;
        
        public ShopController(ChronoDbContext context) 
        {
            _context = context;
        }

        public async Task<IActionResult> Index(ShopFilter f)
        {
            f.Trang = Math.Max(1, f.Trang);
            int pageSize = 12;

            var query = _context.DongHos
                .AsNoTracking()
                .Include(d => d.MaThNavigation)
                .Include(d => d.MaLmNavigation)
                .Include(d => d.DanhGia)
                .Where(d => d.TrangThai == 1);

            if (f.MaTH.Any()) query = query.Where(d => f.MaTH.Contains(d.MaTh));
            if (f.MaLM.HasValue) query = query.Where(d => d.MaLm == f.MaLM.Value);
            
            if (f.GiaTu.HasValue) query = query.Where(d => (d.GiaKhuyenMai ?? d.GiaBan) >= f.GiaTu.Value);
            if (f.GiaDen.HasValue) query = query.Where(d => (d.GiaKhuyenMai ?? d.GiaBan) <= f.GiaDen.Value);
            
            if (!string.IsNullOrWhiteSpace(f.ChatLieuDay)) query = query.Where(d => d.ChatLieuDay == f.ChatLieuDay);
            if (!string.IsNullOrWhiteSpace(f.PhongCach)) query = query.Where(d => d.PhongCach == f.PhongCach);
            if (!string.IsNullOrWhiteSpace(f.GioiTinh)) query = query.Where(d => d.GioiTinh == f.GioiTinh);
            if (!string.IsNullOrWhiteSpace(f.TuKhoa)) query = query.Where(d => d.TenDh.Contains(f.TuKhoa.Trim()));

            query = f.SapXep switch {
                "giatang" => query.OrderBy(d => d.GiaKhuyenMai ?? d.GiaBan),
                "giagiam" => query.OrderByDescending(d => d.GiaKhuyenMai ?? d.GiaBan),
                _ => query.OrderByDescending(d => d.NgayTao)
            };

            var total = await query.CountAsync();
            
            var vm = new ShopViewModel
            {
                Items = await query.Skip((f.Trang - 1) * pageSize).Take(pageSize).ToListAsync(),
                Total = total, 
                TotalPages = (int)Math.Ceiling(total / (double)pageSize),
                Filter = f,
                ThuongHieus = await _context.ThuongHieus.AsNoTracking().Where(t => t.TrangThai == 1).ToListAsync(),
                LoaiMays = await _context.LoaiMays.AsNoTracking().Where(l => l.TrangThai == 1).ToListAsync(),
                ChatLieuDays = await _context.DongHos.AsNoTracking().Where(d => d.ChatLieuDay != null && d.TrangThai == 1).Select(d => d.ChatLieuDay!).Distinct().ToListAsync()
            };
            
            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var dongHo = await _context.DongHos
                .AsNoTracking()
                .Include(x => x.MaThNavigation)
                .Include(x => x.MaLmNavigation)
                .Include(x => x.HinhAnhs)
                .Include(x => x.DanhGia)
                .FirstOrDefaultAsync(x => x.MaDh == id && x.TrangThai == 1);
                
            if (dongHo == null) return NotFound();
            
            ViewBag.CungHang = await _context.DongHos
                .AsNoTracking()
                .Include(x => x.MaThNavigation)
                .Include(x => x.MaLmNavigation)
                .Where(x => x.MaTh == dongHo.MaTh && x.MaDh != id && x.TrangThai == 1)
                .Take(4).ToListAsync();
                
            return View(dongHo);
        }
    }
}