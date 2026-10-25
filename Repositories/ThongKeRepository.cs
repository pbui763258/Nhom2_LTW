using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.EntityFrameworkCore;
namespace ChronoWatch.Repositories;

public class ThongKeRepository : IThongKeRepository
{
    private readonly ChronoDbContext _ctx;
    public ThongKeRepository(ChronoDbContext ctx) => _ctx = ctx;

    // Nhãn hiển thị cho DonHang.TrangThai. Nếu script SQL của nhóm đặt ý nghĩa khác thì sửa tại đây.
    private static string NhanTrangThai(int tt) => DonHang.Nhan(tt);

    public ThongKeViewModel Get()
    {
        var donHang = _ctx.DonHangs.AsNoTracking();
        var chiTiet = _ctx.ChiTietDonHangs.AsNoTracking().Where(c => c.DonHang.TrangThai != 3);   // không tính đơn hủy

        // 6 tháng gần nhất có đơn đã giao -> đảo lại thành cũ -> mới để vẽ biểu đồ từ trái sang phải
        var thang = donHang.Where(o => o.TrangThai == 2)
            .GroupBy(o => new { o.NgayDat.Year, o.NgayDat.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Tong = g.Sum(o => o.TongTien), Don = g.Count() })
            .OrderByDescending(x => x.Year).ThenByDescending(x => x.Month)
            .Take(6).ToList();

        return new ThongKeViewModel
        {
            // Quy ước: doanh thu chỉ tính đơn "Đã giao" (TrangThai = 2)
            TongDoanhThu = donHang.Where(o => o.TrangThai == 2).Sum(o => (decimal?)o.TongTien) ?? 0,
            TongDon = donHang.Count(),
            DonChoXuLy = donHang.Count(o => o.TrangThai == 0),
            // Bảng KhachHang của nhóm không có entity riêng (chỉ cần đếm) nên dùng SQL thuần
            SoKhachHang = _ctx.Database.SqlQuery<int>($"SELECT COUNT(*) AS Value FROM KhachHang").AsEnumerable().FirstOrDefault(),
            SoDongHoDangBan = _ctx.DongHos.Count(d => d.TrangThai == 1),

            BanChay = chiTiet.GroupBy(c => new { c.MaDH, c.DongHo.TenDH })
                .Select(g => new { g.Key.TenDH, DaBan = g.Sum(c => c.SoLuong) })
                .OrderByDescending(x => x.DaBan).Take(5).ToList()
                .Select(x => new ThongKeItem(x.TenDH, x.DaBan)).ToList(),

            DoanhThuThang = thang.Select(x => new ThongKeThang(x.Year, x.Month, x.Tong, x.Don)).AsEnumerable().Reverse().ToList(),

            TrangThaiDon = donHang.GroupBy(o => o.TrangThai)
                .Select(g => new { TT = g.Key, N = g.Count() }).OrderBy(x => x.TT).ToList()
                .Select(x => new ThongKeItem(NhanTrangThai(x.TT), x.N)).ToList(),

            // Đã bán (không tính đơn hủy) và tồn kho (đồng hồ đang bán) theo thương hiệu
            TheoThuongHieu = _ctx.ThuongHieus.AsNoTracking()
                .Select(th => new
                {
                    th.TenTH,
                    DaBan = _ctx.ChiTietDonHangs.Where(c => c.DonHang.TrangThai != 3 && c.DongHo.MaTH == th.MaTH).Sum(c => (int?)c.SoLuong) ?? 0,
                    Ton = th.DongHos.Where(d => d.TrangThai == 1).Sum(d => (int?)d.SoLuongTon) ?? 0
                })
                .OrderByDescending(x => x.DaBan).ThenByDescending(x => x.Ton).Take(8).ToList()
                .Select(x => new ThuongHieuStat(x.TenTH, x.DaBan, x.Ton)).ToList(),

            SapHet = _ctx.DongHos.AsNoTracking().Where(d => d.TrangThai == 1 && d.SoLuongTon <= 5)
                .OrderBy(d => d.SoLuongTon).ThenBy(d => d.TenDH).Take(5)
                .Select(d => new { d.TenDH, d.SoLuongTon }).ToList()
                .Select(x => new ThongKeItem(x.TenDH, x.SoLuongTon)).ToList()
        };
    }
}
