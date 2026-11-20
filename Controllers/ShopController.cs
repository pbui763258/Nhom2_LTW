using ChronoWatch.Data;
using ChronoWatch.Models;
using ChronoWatch.Filters;
using ChronoWatch.Services;
using ChronoWatch.ViewModels;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Controllers
{
    [NapYeuThich]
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

            ViewBag.HinhAnh = dongHo.HinhAnhs.OrderBy(h => h.ThuTu).Select(h => h.DuongDan).ToList();
            ViewBag.DanhGia = await _context.DanhGia.AsNoTracking().Where(d => d.MaDh == id).OrderByDescending(d => d.NgayTao)
                .Select(d => new DanhGiaItem(d.MaTkNavigation.HoTen, d.SoSao, d.NoiDung, d.NgayTao)).ToListAsync();
            ViewBag.DaXem = await Services.DaXem.LayAsync(HttpContext.Session, _context, id);
            Services.DaXem.Add(HttpContext.Session, id);
            return View(dongHo);
        }

        // Thanh trượt "Xem nhanh": trả về HTML rút gọn, không có layout
        public async Task<IActionResult> QuickView(int id)
        {
            var d = await _context.DongHos.AsNoTracking().Include(x => x.MaLmNavigation).Include(x => x.HinhAnhs)
                .FirstOrDefaultAsync(x => x.MaDh == id && x.TrangThai == 1);
            if (d == null) return NotFound();
            ViewBag.HinhAnh = d.HinhAnhs.OrderBy(h => h.ThuTu).Select(h => h.DuongDan).ToList();
            return PartialView("_QuickView", d);
        }

        // /Shop/SoSanh?id=1&id=2&id=3 (tối đa 3 mẫu)
        public async Task<IActionResult> SoSanh(List<int> id)
        {
            var ids = id.Distinct().Take(3).ToList();
            var ds = await _context.DongHos.AsNoTracking().Include(x => x.MaThNavigation).Include(x => x.MaLmNavigation)
                .Where(x => ids.Contains(x.MaDh) && x.TrangThai == 1).ToListAsync();
            return View(ds.OrderBy(x => ids.IndexOf(x.MaDh)).ToList());
        }

        // Gợi ý tìm kiếm khi gõ trên ô tìm kiếm (JSON)
        public async Task<IActionResult> Goiy(string? q)
        {
            q = q?.Trim();
            if (string.IsNullOrEmpty(q) || q.Length < 2) return Json(Array.Empty<object>());
            var ds = await _context.DongHos.AsNoTracking().Include(x => x.MaThNavigation)
                .Where(x => x.TrangThai == 1 && x.TenDh.Contains(q)).OrderBy(x => x.TenDh).Take(6).ToListAsync();
            return Json(ds.Select(x => new
            {
                url = Url.Action(nameof(Details), new { id = x.MaDh }),
                anh = Url.Product(x.AnhBia),
                ten = x.TenDh,
                hang = x.TenTH,
                gia = x.GiaHienTaiText
            }));
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DanhGia(int id, int soSao, string? noiDung)
        {
            if (soSao < 1 || soSao > 5) return BadRequest();
            if (!await _context.DongHos.AnyAsync(x => x.MaDh == id && x.TrangThai == 1)) return NotFound();
            noiDung = noiDung?.Trim();
            if (noiDung?.Length > 1000) noiDung = noiDung[..1000];

            var maTk = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var dg = await _context.DanhGia.FirstOrDefaultAsync(x => x.MaDh == id && x.MaTk == maTk);   // mỗi khách 1 đánh giá/sản phẩm, gửi lại thì cập nhật
            if (dg == null) _context.DanhGia.Add(new DanhGium { MaDh = id, MaTk = maTk, SoSao = soSao, NoiDung = noiDung, NgayTao = DateTime.Now });
            else { dg.SoSao = soSao; dg.NoiDung = noiDung; dg.NgayTao = DateTime.Now; }
            await _context.SaveChangesAsync();
            TempData["Msg"] = "Cảm ơn bạn đã đánh giá!";
            return Redirect(Url.Action(nameof(Details), new { id }) + "#danh-gia");
        }
    }
}