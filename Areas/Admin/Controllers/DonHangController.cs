using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Areas.Admin.Controllers
{
    /// <summary>Admin xem và cập nhật trạng thái đơn. Đơn do khách tạo nên không có Create/Edit/Delete thủ công.</summary>
    public class DonHangController : AdminBaseController
    {
        private readonly ChronoDbContext _db;
        private readonly ILogger<DonHangController> _log;
        public DonHangController(ChronoDbContext db, ILogger<DonHangController> log) { _db = db; _log = log; }

        public async Task<IActionResult> Index(int? tt, string? q)
        {
            var ds = _db.DonHangs.AsNoTracking().AsQueryable();
            if (tt.HasValue) ds = ds.Where(o => o.TrangThai == tt.Value);
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                var ma = int.TryParse(q, out var m) ? m : -1;
                ds = ds.Where(o => o.MaDon == ma || (o.HoTenNhan ?? "").Contains(q) || (o.SoDienThoai ?? "").Contains(q));
            }
            ViewBag.Tt = tt; ViewBag.Q = q;
            ViewBag.Dem = await _db.DonHangs.AsNoTracking().GroupBy(o => o.TrangThai).Select(g => new { g.Key, N = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.N);
            return View(await ds.OrderByDescending(o => o.NgayDat).ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var o = await _db.DonHangs.AsNoTracking()
                .Include(x => x.ChiTietDonHangs).ThenInclude(c => c.MaDhNavigation)
                .Include(x => x.LichSuDons).Include(x => x.MaTkNavigation)
                .FirstOrDefaultAsync(x => x.MaDon == id);
            return o == null ? NotFound() : View(o);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhat(int id, int trangThai)
        {
            var o = await _db.DonHangs.Include(x => x.ChiTietDonHangs).FirstOrDefaultAsync(x => x.MaDon == id);
            if (o == null) return NotFound();
            if (!TrangThaiDon.ChoPhep(o.TrangThai, trangThai))
            {
                TempData["Err"] = $"Không thể chuyển đơn từ “{TrangThaiDon.Nhan(o.TrangThai)}” sang “{TrangThaiDon.Nhan(trangThai)}”.";
                return RedirectToAction(nameof(Details), new { id });
            }

            await using var tx = await _db.Database.BeginTransactionAsync();
            if (trangThai == 3)   // hủy đơn: trả hàng về kho
                foreach (var c in o.ChiTietDonHangs)
                {
                    var ma = c.MaDh; var sl = c.SoLuong;
                    await _db.DongHos.Where(d => d.MaDh == ma).ExecuteUpdateAsync(s => s.SetProperty(d => d.SoLuongTon, d => d.SoLuongTon + sl));
                }
            var cu = o.TrangThai;
            o.TrangThai = trangThai;
            if (trangThai == 2) o.TrangThaiThanhToan = 1;   // giao xong thì coi như đã thu tiền
            _db.LichSuDons.Add(new LichSuDon { MaDon = id, TrangThai = trangThai, ThoiGian = DateTime.Now });
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            _log.LogInformation("Admin {User} chuyển đơn #{Id} từ {Cu} sang {Moi}", User.Identity?.Name, id, cu, trangThai);
            TempData["Msg"] = $"Đơn #{id} đã chuyển sang “{TrangThaiDon.Nhan(trangThai)}”.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
