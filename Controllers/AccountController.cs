using System.Security.Claims;
using ChronoWatch.Models;
using ChronoWatch.Repositories;
using ChronoWatch.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
namespace ChronoWatch.Controllers;

// Đăng nhập / đăng ký / đăng xuất (dùng chung cho cả khách hàng và admin).
// Đăng nhập xong: Admin -> /Admin, Khách hàng -> trang chủ (hoặc trang họ định vào trước đó).
public class AccountController : Controller
{
    private const string Scheme = CookieAuthenticationDefaults.AuthenticationScheme;
    // Dùng khi không tìm thấy tài khoản: vẫn băm 1 lần để thời gian phản hồi không lộ "tên này có tồn tại không".
    private static readonly string DummyHash = PasswordHasher.Hash("khong-co-tai-khoan-nay");

    private readonly ITaiKhoanRepository _repo;
    public AccountController(ITaiKhoanRepository repo) => _repo = repo;

    // ---------- Đăng nhập ----------
    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true) return VeTrangSauDangNhap(returnUrl, User.IsInRole(AppRoles.Admin));
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel m)
    {
        if (!ModelState.IsValid) return View(m);

        var tk = _repo.GetByTenDangNhap(m.TenDangNhap.Trim());
        var matKhauDung = PasswordHasher.Verify(m.MatKhau, tk?.MatKhauHash ?? DummyHash);

        // Một thông báo chung cho cả "sai tên" và "sai mật khẩu" (không cho kẻ tấn công dò tên đăng nhập)
        if (tk == null || !matKhauDung)
        {
            ModelState.AddModelError("", "Sai tên đăng nhập hoặc mật khẩu.");
            m.MatKhau = "";
            return View(m);
        }
        if (tk.TrangThai != 1)
        {
            ModelState.AddModelError("", "Tài khoản này đã bị khóa. Vui lòng liên hệ cửa hàng.");
            m.MatKhau = "";
            return View(m);
        }

        await DangNhap(tk, m.GhiNho);
        return VeTrangSauDangNhap(m.ReturnUrl, tk.VaiTro == AppRoles.Admin);
    }

    // ---------- Đăng ký (chỉ tạo tài khoản khách hàng) ----------
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home", new { area = "" });
        return View(new RegisterViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel m)
    {
        m.TenDangNhap = m.TenDangNhap?.Trim() ?? "";
        if (ModelState.IsValid && _repo.TenDangNhapDaTonTai(m.TenDangNhap))
            ModelState.AddModelError(nameof(m.TenDangNhap), "Tên đăng nhập này đã có người dùng");
        if (!ModelState.IsValid) { m.MatKhau = m.NhapLaiMatKhau = ""; return View(m); }

        var tk = new TaiKhoan
        {
            TenDangNhap = m.TenDangNhap, HoTen = m.HoTen.Trim(), Email = m.Email?.Trim(),
            MatKhauHash = PasswordHasher.Hash(m.MatKhau), VaiTro = AppRoles.KhachHang
        };
        try { _repo.Insert(tk); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2627 or 2601 })      // 2 người cùng đăng ký 1 tên cùng lúc
        {
            ModelState.AddModelError(nameof(m.TenDangNhap), "Tên đăng nhập này đã có người dùng");
            m.MatKhau = m.NhapLaiMatKhau = "";
            return View(m);
        }

        var moi = _repo.GetByTenDangNhap(tk.TenDangNhap)!;
        await DangNhap(moi, persistent: false);
        TempData["Msg"] = $"Chào mừng {moi.HoTen} đến với Chrono!";
        return RedirectToAction("Index", "Home", new { area = "" });
    }

    // ---------- Đăng xuất / Từ chối truy cập ----------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(Scheme);
        return RedirectToAction("Index", "Home", new { area = "" });
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    // ---------- Hàm phụ ----------
    private async Task DangNhap(TaiKhoan tk, bool persistent)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, tk.MaTK.ToString()),
            new(ClaimTypes.Name, tk.TenDangNhap),
            new("HoTen", tk.HoTen),
            new(ClaimTypes.Role, tk.VaiTro)               // [Authorize(Roles = "Admin")] đọc claim này
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme));
        var props = new AuthenticationProperties
        {
            IsPersistent = persistent,                                        // tick "Ghi nhớ" -> cookie sống 14 ngày
            ExpiresUtc = persistent ? DateTimeOffset.UtcNow.AddDays(14) : null
        };
        await HttpContext.SignInAsync(Scheme, principal, props);
    }

    // Chỉ chuyển về địa chỉ nội bộ (chặn tấn công open redirect: ?returnUrl=https://trang-doc-hai.com)
    private IActionResult VeTrangSauDangNhap(string? returnUrl, bool isAdmin)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return isAdmin
            ? RedirectToAction("Index", "Home", new { area = "Admin" })
            : RedirectToAction("Index", "Home", new { area = "" });
    }
}
