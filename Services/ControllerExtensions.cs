using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.Services;

public static class ControllerExtensions
{
    /// <summary>Quay về trang trước (Referer) nếu cùng website, nếu không thì về action mặc định.</summary>
    public static IActionResult QuayLai(this Controller c, string action = "Index", string? controller = null)
    {
        if (Uri.TryCreate(c.Request.Headers.Referer.ToString(), UriKind.Absolute, out var u) && u.Host == c.Request.Host.Host)
            return c.Redirect(u.PathAndQuery);
        return c.RedirectToAction(action, controller);
    }
}
