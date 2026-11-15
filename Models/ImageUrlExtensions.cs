using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.Models
{
    public static class ImageUrlExtensions
    {
        public static string Product(this IUrlHelper url, string? file) => url.Content("~/images/products/" + Path.GetFileName(file ?? ""));
        public static string Brand(this IUrlHelper url, string slug) => url.Content($"~/images/brands/{slug}.svg");
    }
}