using System.Security.Claims;
using ChronoWatch.Data;
using ChronoWatch.Models;
using ChronoWatch.Services;
using ChronoWatch.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Controllers
{
    public class AccountController : Controller
    {
        private readonly ChronoDbContext _context;
        private readonly ILogger<AccountController> _logger;

        public AccountController(ChronoDbContext context, ILogger<AccountController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _context.TaiKhoans
                .FirstOrDefaultAsync(u => u.TenDangNhap == model.TenDangNhap.Trim());

            if (user == null || !PasswordHasher.Verify(model.MatKhau, user.MatKhauHash))
            {
                _logger.LogWarning("Đăng nhập thất bại cho tài khoản: {Username}", model.TenDangNhap);
                ModelState.AddModelError("", "Sai tên đăng nhập hoặc mật khẩu.");
                return View(model);
            }

            if (user.TrangThai != 1)
            {
                ModelState.AddModelError("", "Tài khoản này đã bị khóa.");
                return View(model);
            }

            // Tạo danh sách Claim lưu vào Cookie
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.MaTk.ToString()),
                new Claim(ClaimTypes.Name, user.TenDangNhap),
                new Claim("HoTen", user.HoTen),
                new Claim(ClaimTypes.Role, user.VaiTro)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            var authProps = new AuthenticationProperties { IsPersistent = model.GhiNho };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProps);
            _logger.LogInformation("Người dùng {Username} (Role: {Role}) đã đăng nhập.", user.TenDangNhap, user.VaiTro);

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return LocalRedirect(model.ReturnUrl);

            if (user.VaiTro == "Admin")
                return RedirectToAction("Index", "Home", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            bool exists = await _context.TaiKhoans.AnyAsync(u => u.TenDangNhap == model.TenDangNhap.Trim());
            if (exists)
            {
                ModelState.AddModelError(nameof(model.TenDangNhap), "Tên đăng nhập này đã tồn tại.");
                return View(model);
            }

            var newUser = new TaiKhoan
            {
                TenDangNhap = model.TenDangNhap.Trim(),
                HoTen = model.HoTen.Trim(),
                Email = model.Email?.Trim(),
                MatKhauHash = PasswordHasher.Hash(model.MatKhau),
                VaiTro = "KhachHang",
                TrangThai = 1,
                NgayTao = DateTime.Now
            };

            _context.TaiKhoans.Add(newUser);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Tài khoản mới được đăng ký: {Username}", newUser.TenDangNhap);
            TempData["Msg"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction(nameof(Login));
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}