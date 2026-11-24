using ChronoWatch.Data;
using ChronoWatch.Models;
using ChronoWatch.Services;
using ChronoWatch.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Areas.Admin.Controllers
{
    /// <summary>Admin xem danh sách khách hàng (lọc, phân trang), gán loại (Thường / Thân thiết / VIP) và khóa / mở tài khoản.</summary>
    public class KhachHangController : AdminBaseController
    {
        private readonly ChronoDbContext _db;
        private readonly ILogger<KhachHangController> _log;
        public KhachHangController(ChronoDbContext db, ILogger<KhachHangController> log) { _db = db; _log = log; }

        public async Task<IActionResult> Index([FromQuery] KhachHangFilter f)
        {
            f.Ten = f.Ten?.Trim(); f.Email = f.Email?.Trim();
            var loais = await _db.LoaiKhachHangs.AsNoTracking().OrderBy(l => l.MaLoaiKh).ToListAsync();
            var thuongId = loais.FirstOrDefault(l => l.TenLoai == LoaiKhachHang.MacDinh)?.MaLoaiKh ?? 0;

            var q = _db.TaiKhoans.AsNoTracking().Where(t => t.VaiTro == AppRoles.KhachHang);   // không liệt kê tài khoản admin
            if (!string.IsNullOrEmpty(f.Ten)) q = q.Where(t => t.HoTen.Contains(f.Ten) || t.TenDangNhap.Contains(f.Ten));
            if (!string.IsNullOrEmpty(f.Email)) q = q.Where(t => t.Email != null && t.Email.Contains(f.Email));
            if (f.Tt is 0 or 1) { var tt = f.Tt.Value; q = q.Where(t => t.TrangThai == tt); }
            if (f.TuNgay != null) { var tu = f.TuNgay.Value.Date; q = q.Where(t => t.NgayTao >= tu); }
            if (f.DenNgay != null) { var den = f.DenNgay.Value.Date.AddDays(1); q = q.Where(t => t.NgayTao < den); }
            if (f.MaLoai != null)
            {
                var id = f.MaLoai.Value;
                // "Thường" gồm cả khách chưa được gán loại nào
                q = id == thuongId
                    ? q.Where(t => !_db.PhanLoaiKhachHangs.Any(p => p.MaTk == t.MaTk && p.MaLoaiKh != thuongId))
                    : q.Where(t => _db.PhanLoaiKhachHangs.Any(p => p.MaTk == t.MaTk && p.MaLoaiKh == id));
            }

            var vm = new KhachHangListViewModel { Filter = f, Loais = loais, Tong = await q.CountAsync() };
            f.Trang = Math.Clamp(f.Trang, 1, vm.TongTrang);
            vm.Rows = await q.OrderBy(t => t.HoTen).ThenBy(t => t.MaTk)
                .Skip((f.Trang - 1) * KhachHangListViewModel.CoTrang).Take(KhachHangListViewModel.CoTrang)
                .Select(t => new KhachHangRow
                {
                    MaTk = t.MaTk, HoTen = t.HoTen, TenDangNhap = t.TenDangNhap, Email = t.Email, TrangThai = t.TrangThai, NgayTao = t.NgayTao,
                    MaLoaiKh = _db.PhanLoaiKhachHangs.Where(p => p.MaTk == t.MaTk).Select(p => (int?)p.MaLoaiKh).FirstOrDefault(),
                    SoDon = _db.DonHangs.Count(d => d.MaTk == t.MaTk)
                }).ToListAsync();
            var ten = loais.ToDictionary(l => l.MaLoaiKh, l => l.TenLoai);
            foreach (var r in vm.Rows) r.TenLoai = r.MaLoaiKh != null && ten.TryGetValue(r.MaLoaiKh.Value, out var tl) ? tl : LoaiKhachHang.MacDinh;

            ViewData["Title"] = "Khách hàng";
            return View(vm);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var vm = await NapForm(id);
            return vm == null ? NotFound() : View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, int maLoaiKh, int trangThai)
        {
            var tk = await _db.TaiKhoans.FirstOrDefaultAsync(t => t.MaTk == id && t.VaiTro == AppRoles.KhachHang);
            if (tk == null) return NotFound();

            var loai = await _db.LoaiKhachHangs.AsNoTracking().FirstOrDefaultAsync(l => l.MaLoaiKh == maLoaiKh);
            if (loai == null || trangThai is not (0 or 1))
            {
                TempData["Err"] = "Dữ liệu không hợp lệ.";
                return RedirectToAction(nameof(Edit), new { id });
            }

            var pl = await _db.PhanLoaiKhachHangs.FirstOrDefaultAsync(p => p.MaTk == id);
            if (pl == null) _db.PhanLoaiKhachHangs.Add(new PhanLoaiKhachHang { MaTk = id, MaLoaiKh = maLoaiKh });
            else pl.MaLoaiKh = maLoaiKh;
            var doiTt = tk.TrangThai != trangThai;
            tk.TrangThai = trangThai;     // khóa tài khoản: phiên đăng nhập đang mở của khách bị hủy ở request kế tiếp (xem Program.cs)
            await _db.SaveChangesAsync();

            _log.LogInformation("Admin {Admin} cập nhật khách hàng #{MaTK} {Ten}: loại “{Loai}”{Khoa}", User.Identity?.Name, id,
                NhatKy.LamSach(tk.HoTen), loai.TenLoai, doiTt ? (trangThai == 1 ? ", mở khóa" : ", khóa tài khoản") : "");
            TempData["Msg"] = $"Đã cập nhật khách hàng “{tk.HoTen}”.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<KhachHangEditViewModel?> NapForm(int id)
        {
            var tk = await _db.TaiKhoans.AsNoTracking().FirstOrDefaultAsync(t => t.MaTk == id && t.VaiTro == AppRoles.KhachHang);
            if (tk == null) return null;
            var loais = await _db.LoaiKhachHangs.AsNoTracking().OrderBy(l => l.MaLoaiKh).ToListAsync();
            var hienTai = await _db.PhanLoaiKhachHangs.AsNoTracking().Where(p => p.MaTk == id).Select(p => (int?)p.MaLoaiKh).FirstOrDefaultAsync()
                          ?? loais.FirstOrDefault(l => l.TenLoai == LoaiKhachHang.MacDinh)?.MaLoaiKh ?? 0;
            // Chỉ cho chọn loại đang hiện (giữ lại loại hiện tại của khách dù đã bị ẩn)
            loais = loais.Where(l => l.TrangThai == 1 || l.MaLoaiKh == hienTai).ToList();
            var donHop = _db.DonHangs.AsNoTracking().Where(d => d.MaTk == id && d.TrangThai != 3);   // không tính đơn đã hủy
            ViewData["Title"] = "Sửa khách hàng";
            return new KhachHangEditViewModel
            {
                MaTk = tk.MaTk, HoTen = tk.HoTen, TenDangNhap = tk.TenDangNhap, Email = tk.Email, NgayTao = tk.NgayTao,
                SoDon = await donHop.CountAsync(),
                TongChi = await donHop.SumAsync(d => (decimal?)d.TongTien) ?? 0,
                MaLoaiKh = hienTai, TrangThai = tk.TrangThai, Loais = loais
            };
        }
    }
}
