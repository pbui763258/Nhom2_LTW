using System.Security.Claims;
using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Controllers
{
    /// <summary>Đơn hàng của chính khách đang đăng nhập (xem lịch sử, xem chi tiết).</summary>
    [Authorize]
    public class DonHangController : Controller
    {
        private readonly ChronoDbContext _db;
        private readonly ILogger<DonHangController> _log;
        public DonHangController(ChronoDbContext db, ILogger<DonHangController> log) { _db = db; _log = log; }

        private int MaTk => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public async Task<IActionResult> Index() =>
            View(await _db.DonHangs.AsNoTracking().Where(o => o.MaTk == MaTk).OrderByDescending(o => o.NgayDat).ToListAsync());

        public async Task<IActionResult> Details(int id)
        {
            var o = await _db.DonHangs.AsNoTracking()
                .Include(x => x.ChiTietDonHangs).ThenInclude(c => c.MaDhNavigation)
                .Include(x => x.LichSuDons)
                .FirstOrDefaultAsync(x => x.MaDon == id && x.MaTk == MaTk);   // chỉ xem được đơn của mình
            if (o == null) return NotFound();
            o.YeuCauHoan = await _db.YeuCauHoans.AsNoTracking().FirstOrDefaultAsync(y => y.MaDon == id);
            return View(o);
        }

        /// <summary>Khách xin hoàn hàng cho đơn đã giao (trong 7 ngày, mỗi đơn 1 yêu cầu).</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> XinHoan(int id, string? lyDo, string? moTa)
        {
            moTa = moTa?.Trim();
            string? loi = null;
            if (lyDo == null || !YeuCauHoan.LyDoHopLe.Contains(lyDo)) loi = "Vui lòng chọn lý do hoàn hàng.";
            else if (string.IsNullOrEmpty(moTa) || moTa.Length < 10) loi = "Vui lòng mô tả vấn đề (ít nhất 10 ký tự).";
            else if (moTa.Length > 1000) loi = "Mô tả tối đa 1000 ký tự.";

            if (loi == null)
            {
                var d = await _db.DonHangs.AsNoTracking().Where(o => o.MaDon == id && o.MaTk == MaTk)
                    .Select(o => new { o.TrangThai, o.NgayDat }).FirstOrDefaultAsync();
                if (d == null) loi = "Không tìm thấy đơn hàng.";
                else if (d.TrangThai != 2) loi = "Chỉ đơn đã giao mới xin hoàn hàng được.";
                else if (await _db.YeuCauHoans.AnyAsync(y => y.MaDon == id)) loi = "Đơn này đã có yêu cầu hoàn hàng.";
                else
                {
                    var ngayGiao = await _db.LichSuDons.Where(l => l.MaDon == id && l.TrangThai == 2).MaxAsync(l => (DateTime?)l.ThoiGian) ?? d.NgayDat;
                    if (DateTime.Now > ngayGiao.AddDays(YeuCauHoan.SoNgayToiDa))
                        loi = $"Đã quá {YeuCauHoan.SoNgayToiDa} ngày kể từ khi nhận hàng, không thể xin hoàn.";
                }
            }
            if (loi == null)
            {
                _db.YeuCauHoans.Add(new YeuCauHoan { MaDon = id, MaTk = MaTk, LyDo = lyDo!, MoTa = moTa!, TrangThai = 0, NgayTao = DateTime.Now });
                try { await _db.SaveChangesAsync(); }
                catch (DbUpdateException) { loi = "Đơn này đã có yêu cầu hoàn hàng."; }   // bấm gửi 2 lần cùng lúc: UNIQUE(MaDon) chặn
            }

            if (loi == null)
            {
                _log.LogInformation("Khách (tài khoản {MaTk}) gửi yêu cầu hoàn hàng cho đơn #{MaDon}, lý do: {LyDo}", MaTk, id, lyDo);
                TempData["Msg"] = "Đã gửi yêu cầu hoàn hàng. Shop sẽ xem xét và phản hồi bạn sớm.";
            }
            else
            {
                _log.LogWarning("Yêu cầu hoàn hàng cho đơn #{MaDon} của tài khoản {MaTk} không được nhận: {Loi}", id, MaTk, loi);
                TempData["Err"] = loi;
            }
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
