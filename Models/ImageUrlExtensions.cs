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

    public static string Brand(this IUrlHelper url, string slug) => url.Content($"~/images/brands/{slug}.svg");
}
