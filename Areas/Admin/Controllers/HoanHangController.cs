using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Areas.Admin.Controllers
{
    /// <summary>Admin xem và duyệt / từ chối yêu cầu hoàn hàng của khách.</summary>
    public class HoanHangController : AdminBaseController
    {
        private readonly ChronoDbContext _db;
        private readonly ILogger<HoanHangController> _log;
        public HoanHangController(ChronoDbContext db, ILogger<HoanHangController> log) { _db = db; _log = log; }

        public async Task<IActionResult> Index(int? tt)
        {
            ViewBag.TT = tt;
            var ds = await _db.YeuCauHoans.AsNoTracking().Where(y => tt == null || y.TrangThai == tt)
                .OrderBy(y => y.TrangThai).ThenByDescending(y => y.NgayTao).Take(200).ToListAsync();

            // Đọc cả lô đơn trong 1 truy vấn (tránh gọi từng đơn một)
            var ids = ds.Select(y => y.MaDon).ToList();
            var don = await _db.DonHangs.AsNoTracking()
                .Include(o => o.ChiTietDonHangs).ThenInclude(c => c.MaDhNavigation)
                .Where(o => ids.Contains(o.MaDon)).ToDictionaryAsync(o => o.MaDon);
            foreach (var y in ds) y.Don = don.GetValueOrDefault(y.MaDon);
            return View(ds);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> XuLy(int id, bool chapNhan, string? phanHoi, int? loc)
        {
            phanHoi = phanHoi?.Trim();
            if (phanHoi?.Length > 500) TempData["Err"] = "Phản hồi tối đa 500 ký tự.";
            else if (!chapNhan && string.IsNullOrEmpty(phanHoi)) TempData["Err"] = "Vui lòng nhập lý do từ chối để khách biết.";
            else
            {
                var moi = chapNhan ? 1 : 2;
                var n = await _db.YeuCauHoans.Where(y => y.MaYc == id && y.TrangThai == 0)   // chỉ xử lý được 1 lần
                    .ExecuteUpdateAsync(s => s.SetProperty(y => y.TrangThai, moi)
                                              .SetProperty(y => y.NgayXuLy, DateTime.Now)
                                              .SetProperty(y => y.PhanHoi, phanHoi));
                if (n > 0)
                {
                    _log.LogInformation("Admin {Admin} đã {QuyetDinh} yêu cầu hoàn hàng #{MaYC}", User.Identity?.Name, chapNhan ? "chấp nhận" : "từ chối", id);
                    TempData["Msg"] = $"Đã {(chapNhan ? "chấp nhận" : "từ chối")} yêu cầu hoàn hàng #{id}.";
                }
                else TempData["Err"] = "Yêu cầu không tồn tại hoặc đã được xử lý.";
            }
            return RedirectToAction(nameof(Index), new { tt = loc });
        }
    }
}
