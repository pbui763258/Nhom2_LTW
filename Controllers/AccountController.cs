using System.Security.Claims;
using ChronoWatch.Data;
using ChronoWatch.Models;
using ChronoWatch.Services;
using ChronoWatch.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChronoWatch.Controllers
{
    public class AccountController : Controller
    {
        private readonly ChronoDbContext _context;
        private readonly ILogger<AccountController> _logger;
        private readonly GioiHanDangNhap _gioiHan;
        private const string Scheme = CookieAuthenticationDefaults.AuthenticationScheme;
        // Dùng khi không tìm thấy tài khoản: vẫn băm 1 lần để thời gian phản hồi không lộ "tên này có tồn tại không".
        private static readonly string DummyHash = PasswordHasher.Hash("khong-co-tai-khoan-nay");

        public AccountController(ChronoDbContext context, ILogger<AccountController> logger, GioiHanDangNhap gioiHan)
        {
            _context = context;
            _logger = logger;
            _gioiHan = gioiHan;
        }

        private int MaTk => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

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

            var ten = model.TenDangNhap.Trim();
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "?";

            // Đang bị khóa thì từ chối NGAY, không kiểm tra mật khẩu (kể cả nhập đúng cũng không cho) và không đếm thêm
            var conKhoa = _gioiHan.DangKhoa(ip, ten);
            if (conKhoa != null)
            {
                var phut = (int)Math.Ceiling(conKhoa.Value.TotalMinutes);
                _logger.LogWarning("Đăng nhập bị chặn tạm thời (sai quá nhiều lần): {Username} từ {Ip}, còn khoảng {Phut} phút", NhatKy.LamSach(ten), ip, phut);
                ModelState.AddModelError("", $"Bạn đã nhập sai quá nhiều lần. Vui lòng thử lại sau khoảng {phut} phút.");
                model.MatKhau = "";
                Response.StatusCode = StatusCodes.Status429TooManyRequests;
                return View(model);
            }

            var user = await _context.TaiKhoans.FirstOrDefaultAsync(u => u.TenDangNhap == ten);
            var matKhauDung = PasswordHasher.Verify(model.MatKhau, user?.MatKhauHash ?? DummyHash);

            // Một thông báo chung cho cả "sai tên" và "sai mật khẩu" (không cho kẻ tấn công dò tên đăng nhập)
            if (user == null || !matKhauDung)
            {
                _gioiHan.GhiNhanSai(ip, ten);   // tên không tồn tại cũng đếm, để không lộ "tên này có thật không"
                _logger.LogWarning("Đăng nhập thất bại cho tài khoản: {Username} từ {Ip}", NhatKy.LamSach(ten), ip);
                ModelState.AddModelError("", "Sai tên đăng nhập hoặc mật khẩu.");
                model.MatKhau = "";
                return View(model);
            }

            if (user.TrangThai != 1)
            {
                _logger.LogWarning("Đăng nhập bị từ chối vì tài khoản đã bị khóa: {Username} từ {Ip}", user.TenDangNhap, ip);
                ModelState.AddModelError("", "Tài khoản này đã bị khóa. Vui lòng liên hệ cửa hàng.");
                model.MatKhau = "";
                return View(model);
            }

            _gioiHan.XoaSauKhiThanhCong(ip, ten);
            await DangNhap(user, model.GhiNho);
            _logger.LogInformation("Người dùng {Username} (Role: {Role}) đã đăng nhập từ {Ip}.", user.TenDangNhap, user.VaiTro, ip);

            // Ghi đè TempData để không bị lặp thông báo "Đăng ký thành công" từ trang Register
            TempData["Msg"] = $"Xin chào, {user.HoTen}!";

            // Nếu là Admin đăng nhập thì xóa giỏ hàng tạm (nếu có) trên trình duyệt
            if (user.VaiTro == AppRoles.Admin)
            {
                GioHang.Clear(HttpContext.Session);
                return RedirectToAction("Index", "Home", new { area = "Admin" });
            }

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return LocalRedirect(model.ReturnUrl);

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
            // if (User.IsInRole(AppRoles.Admin))
            GioHang.Clear(HttpContext.Session);
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(Scheme);
            TempData["Msg"] = "Đã đăng xuất tài khoản.";
            return RedirectToAction("Index", "Home");
        }

        // ---------- Hồ sơ cá nhân (phải đăng nhập) ----------
        [Authorize, HttpGet]
        public async Task<IActionResult> HoSo()
        {
            var tk = await _context.TaiKhoans.AsNoTracking().FirstOrDefaultAsync(t => t.MaTk == MaTk);
            if (tk == null || tk.TrangThai != 1) return await TaiKhoanKhongConHopLe();
            return View(new HoSoViewModel { TenDangNhap = tk.TenDangNhap, HoTen = tk.HoTen, Email = tk.Email });
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> HoSo(HoSoViewModel m)
        {
            // Luôn lấy tài khoản theo MaTk trong cookie đăng nhập, KHÔNG theo dữ liệu form: không sửa hộ người khác được
            var tk = await _context.TaiKhoans.FirstOrDefaultAsync(t => t.MaTk == MaTk);
            if (tk == null || tk.TrangThai != 1) return await TaiKhoanKhongConHopLe();

            m.TenDangNhap = tk.TenDangNhap;
            if (!ModelState.IsValid) return View(m);

            tk.HoTen = m.HoTen.Trim();
            tk.Email = string.IsNullOrWhiteSpace(m.Email) ? null : m.Email.Trim();
            await _context.SaveChangesAsync();

            await DangNhap(tk, await DangGhiNho());      // ký lại cookie để tên "Xin chào, ..." trên thanh menu đổi ngay
            TempData["Msg"] = "Đã cập nhật hồ sơ.";
            return RedirectToAction(nameof(HoSo));
        }

        // ---------- Đổi mật khẩu (phải đăng nhập) ----------
        [Authorize, HttpGet]
        public IActionResult DoiMatKhau() => View(new DoiMatKhauViewModel());

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhau(DoiMatKhauViewModel m)
        {
            var tk = await _context.TaiKhoans.FirstOrDefaultAsync(t => t.MaTk == MaTk);
            if (tk == null || tk.TrangThai != 1) return await TaiKhoanKhongConHopLe();

            // Dùng chung bộ đếm với đăng nhập: nếu không, ai cầm được phiên đăng nhập của bạn
            // (máy dùng chung, quên đăng xuất) có thể ngồi đoán mật khẩu hiện tại không giới hạn.
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "?";
            var conKhoa = _gioiHan.DangKhoa(ip, tk.TenDangNhap);
            if (conKhoa != null)
            {
                var phut = (int)Math.Ceiling(conKhoa.Value.TotalMinutes);
                _logger.LogWarning("Đổi mật khẩu bị chặn tạm thời (sai quá nhiều lần): {Username} từ {Ip}, còn khoảng {Phut} phút", tk.TenDangNhap, ip, phut);
                ModelState.AddModelError("", $"Bạn đã nhập sai quá nhiều lần. Vui lòng thử lại sau khoảng {phut} phút.");
                Response.StatusCode = StatusCodes.Status429TooManyRequests;
                return View(XoaMatKhau(m));
            }

            // Form chưa hợp lệ (thiếu ô, mật khẩu mới quá ngắn, nhập lại không khớp...): chưa tính là "đoán sai"
            if (!ModelState.IsValid) return View(XoaMatKhau(m));

            if (!PasswordHasher.Verify(m.MatKhauCu, tk.MatKhauHash))
            {
                _gioiHan.GhiNhanSai(ip, tk.TenDangNhap);
                _logger.LogWarning("Đổi mật khẩu thất bại (sai mật khẩu hiện tại): {Username} từ {Ip}", tk.TenDangNhap, ip);
                ModelState.AddModelError(nameof(m.MatKhauCu), "Mật khẩu hiện tại không đúng");
                return View(XoaMatKhau(m));
            }
            if (m.MatKhauMoi == m.MatKhauCu)
            {
                ModelState.AddModelError(nameof(m.MatKhauMoi), "Mật khẩu mới phải khác mật khẩu hiện tại");
                return View(XoaMatKhau(m));
            }

            tk.MatKhauHash = PasswordHasher.Hash(m.MatKhauMoi);   // cookie mới mang dấu vân tay của mật khẩu MỚI
            await _context.SaveChangesAsync();
            _gioiHan.XoaSauKhiThanhCong(ip, tk.TenDangNhap);
            _logger.LogInformation("Đã đổi mật khẩu: {Username} từ {Ip} (các phiên đăng nhập khác bị hủy)", tk.TenDangNhap, ip);
            await DangNhap(tk, await DangGhiNho());      // phiên này giữ nguyên; các phiên khác (máy khác) bị đăng xuất
            TempData["Msg"] = "Đã đổi mật khẩu thành công.";
            return RedirectToAction(nameof(DoiMatKhau));
        }

        // GET: /Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // ---------- Hàm phụ ----------
        private async Task DangNhap(TaiKhoan tk, bool persistent)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, tk.MaTk.ToString()),
                new(ClaimTypes.Name, tk.TenDangNhap),
                new("HoTen", tk.HoTen),
                new(ClaimTypes.Role, tk.VaiTro),
                new("Stamp", PasswordHasher.Stamp(tk.MatKhauHash))   // đổi mật khẩu -> cookie cũ mất hiệu lực (xem Program.cs)
            };
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme));
            var props = new AuthenticationProperties
            {
                IsPersistent = persistent,                                        // tick "Ghi nhớ" -> cookie sống 14 ngày
                ExpiresUtc = persistent ? DateTimeOffset.UtcNow.AddDays(14) : null
            };
            await HttpContext.SignInAsync(Scheme, principal, props);
        }

        // Giữ nguyên lựa chọn "Ghi nhớ đăng nhập" của phiên hiện tại khi ký lại cookie
        private async Task<bool> DangGhiNho() =>
            (await HttpContext.AuthenticateAsync(Scheme)).Properties?.IsPersistent ?? false;

        // Cookie còn nhưng tài khoản đã bị xóa/khóa trong DB: đăng xuất luôn rồi về trang đăng nhập
        private async Task<IActionResult> TaiKhoanKhongConHopLe()
        {
            _logger.LogWarning("Hủy phiên đăng nhập vì tài khoản không còn hợp lệ (đã bị xóa hoặc khóa): MaTK {MaTK}", User.FindFirstValue(ClaimTypes.NameIdentifier));
            await HttpContext.SignOutAsync(Scheme);
            return RedirectToAction(nameof(Login));
        }

        // Không bao giờ gửi mật khẩu ngược lại trình duyệt
        private static DoiMatKhauViewModel XoaMatKhau(DoiMatKhauViewModel m)
        {
            m.MatKhauCu = m.MatKhauMoi = m.NhapLaiMatKhauMoi = "";
            return m;
        }
    }
}