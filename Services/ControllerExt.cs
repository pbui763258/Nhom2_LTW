using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.Services;

public static class ControllerExt
{
    /// <summary>Quay lại trang vừa bấm nút (chỉ chấp nhận cùng host, tránh open redirect).</summary>
    public static IActionResult QuayLai(this Controller c, string fallbackAction = "Index") =>
        Uri.TryCreate(c.Request.Headers.Referer.ToString(), UriKind.Absolute, out var u) && u.Host == c.Request.Host.Host
            ? c.Redirect(u.PathAndQuery) : c.RedirectToAction(fallbackAction);
}
