using ChronoWatch.Data;
using ChronoWatch.Models;
using Microsoft.EntityFrameworkCore;
namespace ChronoWatch.Repositories;

public interface ITaiKhoanRepository
{
    TaiKhoan? GetByTenDangNhap(string tenDangNhap);
    bool TenDangNhapDaTonTai(string tenDangNhap);
    void Insert(TaiKhoan tk);     // luôn tạo với vai trò KhachHang, xem Insert bên dưới
}

public class TaiKhoanRepository : ITaiKhoanRepository
{
    private readonly ChronoDbContext _ctx;
    public TaiKhoanRepository(ChronoDbContext ctx) => _ctx = ctx;

    public TaiKhoan? GetByTenDangNhap(string tenDangNhap) =>
        _ctx.TaiKhoans.AsNoTracking().FirstOrDefault(t => t.TenDangNhap == tenDangNhap);

    public bool TenDangNhapDaTonTai(string tenDangNhap) =>
        _ctx.TaiKhoans.Any(t => t.TenDangNhap == tenDangNhap);

    // Vai trò bị gán cứng là KhachHang: người dùng không thể tự đăng ký thành Admin dù có sửa form.
    public void Insert(TaiKhoan tk)
    {
        _ctx.TaiKhoans.Add(new TaiKhoan
        {
            TenDangNhap = tk.TenDangNhap, MatKhauHash = tk.MatKhauHash, HoTen = tk.HoTen,
            Email = string.IsNullOrWhiteSpace(tk.Email) ? null : tk.Email, VaiTro = AppRoles.KhachHang
        });
        _ctx.SaveChanges();
    }
}
