using System.Security.Claims;
using ChronoWatch.Data;
using ChronoWatch.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<ChronoWatch.Repositories.IDanhMucRepository, ChronoWatch.Repositories.DanhMucRepository>();
builder.Services.AddScoped<ChronoWatch.Repositories.IYeuThichRepository, ChronoWatch.Repositories.YeuThichRepository>();

builder.Services.AddDbContext<ChronoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ChronoDb")));
builder.Services.AddScoped<ChronoWatch.Repositories.IThongKeRepository, ChronoWatch.Repositories.ThongKeRepository>();

builder.Services.AddMemoryCache();
builder.Services.AddScoped<ChronoWatch.Services.ITuVanService, ChronoWatch.Services.TuVanService>();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "Chrono.Auth";
        options.Cookie.HttpOnly = true;                 // JavaScript không đọc được cookie
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        // Mỗi request: đối chiếu cookie với DB. Tài khoản bị khóa / xóa / đổi vai trò / đổi mật khẩu thì cookie cũ bị hủy ngay,
        // không phải đợi 8 giờ hết hạn.
        options.Events.OnValidatePrincipal = async ctx =>
        {
            var ok = false;
            if (int.TryParse(ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var maTk))
            {
                var db = ctx.HttpContext.RequestServices.GetRequiredService<ChronoDbContext>();
                var tk = await db.TaiKhoans.AsNoTracking().FirstOrDefaultAsync(t => t.MaTk == maTk);
                ok = tk != null && tk.TrangThai == 1
                     && tk.VaiTro == ctx.Principal!.FindFirstValue(ClaimTypes.Role)
                     && PasswordHasher.Stamp(tk.MatKhauHash) == ctx.Principal.FindFirstValue("Stamp");   // đã đổi mật khẩu -> cookie cũ hết hiệu lực
            }
            if (!ok)
            {
                ctx.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("ChronoWatch.PhienDangNhap")
                    .LogInformation("Hủy phiên đăng nhập của tài khoản MaTK {MaTK} (đã bị khóa/xóa, đổi vai trò hoặc đổi mật khẩu)",
                        ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier));
                ctx.RejectPrincipal();
                await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

// Giới hạn đăng nhập sai: 1 đối tượng dùng chung cho cả web (giữ bộ đếm trong RAM)
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ChronoWatch.Services.GioiHanDangNhap>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseWhen(c => !Path.HasExtension(c.Request.Path),
    b => b.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}"));

// app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();


app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();