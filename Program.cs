using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using ChronoWatch.Data;
using ChronoWatch.Repositories;
using Microsoft.EntityFrameworkCore;

// Dùng culture invariant để số thập phân (40.5) từ <input type="number"> luôn đọc đúng
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(o =>
    o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);

// Entity Framework Core: ChronoDbContext ánh xạ các bảng; các Repository truy vấn bằng LINQ
builder.Services.AddDbContext<ChronoDbContext>(o => o.UseSqlServer(
    builder.Configuration.GetConnectionString("ChronoDb")
        ?? throw new InvalidOperationException("Thiếu ConnectionStrings:ChronoDb trong appsettings.json")));
builder.Services.AddScoped<IDongHoRepository, DongHoRepository>();
builder.Services.AddScoped<IDanhMucRepository, DanhMucRepository>();
builder.Services.AddScoped<IThongKeRepository, ThongKeRepository>();
builder.Services.AddScoped<ITaiKhoanRepository, TaiKhoanRepository>();
builder.Services.AddScoped<IDonHangRepository, DonHangRepository>();
builder.Services.AddScoped<IDanhGiaRepository, DanhGiaRepository>();
builder.Services.AddScoped<IYeuThichRepository, YeuThichRepository>();
builder.Services.AddScoped<IMaGiamGiaRepository, MaGiamGiaRepository>();

// Giỏ hàng lưu trong Session (bộ nhớ máy chủ: khởi động lại web thì giỏ mất)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o => { o.IdleTimeout = TimeSpan.FromHours(2); o.Cookie.Name = "Chrono.Cart"; o.Cookie.HttpOnly = true; o.Cookie.IsEssential = true; });

// Đăng nhập bằng cookie (có sẵn trong ASP.NET Core). Phân quyền theo Role: "Admin" / "KhachHang"
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Account/Login";                 // chưa đăng nhập  -> chuyển tới đây
        o.AccessDeniedPath = "/Account/AccessDenied";   // sai quyền (vd khách vào /Admin) -> chuyển tới đây
        o.Cookie.Name = "Chrono.Auth";
        o.Cookie.HttpOnly = true;                       // JavaScript không đọc được cookie
        o.Cookie.SameSite = SameSiteMode.Lax;
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
        o.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Home/Error");

// Trang lỗi đẹp cho đường dẫn trang (bỏ qua file ảnh/js/css thiếu để khỏi dựng cả trang cho mỗi ảnh lỗi)
app.UseWhen(c => !Path.HasExtension(c.Request.Path), b => b.UseStatusCodePagesWithReExecute("/Home/Loi", "?code={0}"));

app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// Thứ tự bắt buộc: Authentication -> Authorization, sau UseRouting và trước MapControllerRoute
app.UseAuthentication();
app.UseAuthorization();

// Route cho Area phải khai báo TRƯỚC route mặc định
app.MapControllerRoute(name: "areas", pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
