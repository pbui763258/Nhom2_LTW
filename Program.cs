using ChronoWatch.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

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
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseWhen(c => !Path.HasExtension(c.Request.Path),
    b => b.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}"));

app.UseHttpsRedirection();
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