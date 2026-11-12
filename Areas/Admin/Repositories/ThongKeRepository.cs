using ChronoWatch.Data;
using ChronoWatch.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Repositories
{
    public class ThongKeRepository : IThongKeRepository
    {
        private readonly ChronoDbContext _context;
        public ThongKeRepository(ChronoDbContext context) => _context = context;

        private static string NhanTrangThai(int tt) => tt switch
        {
            0 => "Chờ xử lý",
            1 => "Đang giao",
            2 => "Đã giao",
            3 => "Đã hủy",
            _ => "Khác"
        };

        public async Task<ThongKeViewModel> GetThongKeAsync()
        {
            var thangRaw = await _context.DonHangs.AsNoTracking()
                .Where(o => o.TrangThai == 2)
                .GroupBy(o => new { o.NgayDat.Year, o.NgayDat.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Tong = g.Sum(o => o.TongTien), Don = g.Count() })
                .OrderByDescending(x => x.Year).ThenByDescending(x => x.Month).Take(6).ToListAsync();

            var banChayRaw = await _context.ChiTietDonHangs.AsNoTracking()
                .Where(c => c.MaDonNavigation.TrangThai != 3)
                .GroupBy(c => new { c.MaDh, c.MaDhNavigation.TenDh })
                .Select(g => new { g.Key.TenDh, DaBan = g.Sum(c => c.SoLuong) })
                .OrderByDescending(x => x.DaBan).Take(5).ToListAsync();

            var trangThaiRaw = await _context.DonHangs.AsNoTracking()
                .GroupBy(o => o.TrangThai)
                .Select(g => new { TT = g.Key, N = g.Count() })
                .OrderBy(x => x.TT).ToListAsync();

            var thuongHieuRaw = await _context.ThuongHieus.AsNoTracking()
                .Select(th => new
                {
                    th.TenTh,
                    DaBan = _context.ChiTietDonHangs
                        .Where(c => c.MaDonNavigation.TrangThai != 3 && c.MaDhNavigation.MaTh == th.MaTh)
                        .Sum(c => (int?)c.SoLuong) ?? 0,
                    Ton = th.DongHos.Where(d => d.TrangThai == 1).Sum(d => (int?)d.SoLuongTon) ?? 0
                })
                .OrderByDescending(x => x.DaBan).ThenByDescending(x => x.Ton).Take(8).ToListAsync();

            var sapHetRaw = await _context.DongHos.AsNoTracking()
                .Where(d => d.TrangThai == 1 && d.SoLuongTon <= 5)
                .OrderBy(d => d.SoLuongTon).ThenBy(d => d.TenDh).Take(5)
                .Select(d => new { d.TenDh, d.SoLuongTon }).ToListAsync();

            return new ThongKeViewModel
            {
                TongDoanhThu = await _context.DonHangs.Where(o => o.TrangThai == 2).SumAsync(o => (decimal?)o.TongTien) ?? 0,
                TongDon = await _context.DonHangs.CountAsync(),
                DonChoXuLy = await _context.DonHangs.CountAsync(o => o.TrangThai == 0),
                SoKhachHang = await _context.TaiKhoans.CountAsync(t => t.VaiTro == "KhachHang"),
                SoDongHoDangBan = await _context.DongHos.CountAsync(d => d.TrangThai == 1),
                DoanhThuThang = thangRaw.Select(x => new ThongKeThang { Nam = x.Year, Thang = x.Month, DoanhThu = x.Tong, SoDon = x.Don }).Reverse().ToList(),
                BanChay = banChayRaw.Select(x => new ThongKeItem { Nhan = x.TenDh, GiaTri = x.DaBan }).ToList(),
                TrangThaiDon = trangThaiRaw.Select(x => new ThongKeItem { Nhan = NhanTrangThai(x.TT), GiaTri = x.N }).ToList(),
                TheoThuongHieu = thuongHieuRaw.Select(x => new ThuongHieuStat { Ten = x.TenTh, DaBan = x.DaBan, Ton = x.Ton }).ToList(),
                SapHet = sapHetRaw.Select(x => new ThongKeItem { Nhan = x.TenDh, GiaTri = x.SoLuongTon }).ToList()
            };
        }
    }
}