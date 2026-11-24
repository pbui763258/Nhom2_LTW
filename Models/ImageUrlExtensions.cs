using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.Models;

public static class ImageUrlExtensions
{
    /// <summary>Đường dẫn ảnh sản phẩm. Cột AnhBia/HinhAnh có thể là tên file trong wwwroot/images/products
    /// hoặc một link ảnh đầy đủ (http/https).</summary>
    public static string Product(this IUrlHelper url, string? file)
    {
        if (!string.IsNullOrWhiteSpace(file) &&
            (file.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
             file.StartsWith("https://", StringComparison.OrdinalIgnoreCase)))
            return file;
        return url.Content("~/images/products/" + Path.GetFileName(file ?? ""));
    }

    /// <summary>Logo thương hiệu: tự tìm file wwwroot/images/brands/{slug}.(svg|png|webp|jpg|jpeg), ưu tiên theo thứ tự này.
    /// Không có file nào thì trả về .svg (trang sẽ hiện tên chữ nhờ data-fb-text).</summary>
    public static string Brand(this IUrlHelper url, string slug)
    {
        var env = url.ActionContext.HttpContext.RequestServices.GetService<Microsoft.AspNetCore.Hosting.IWebHostEnvironment>();
        foreach (var ext in new[] { "svg", "png", "webp", "jpg", "jpeg" })
            if (env != null && File.Exists(Path.Combine(env.WebRootPath, "images", "brands", slug + "." + ext)))
                return url.Content($"~/images/brands/{slug}.{ext}");
        return url.Content($"~/images/brands/{slug}.svg");
    }
}
