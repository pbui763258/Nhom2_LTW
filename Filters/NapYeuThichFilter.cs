using System.Security.Claims;
using ChronoWatch.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace ChronoWatch.Filters;

/// <summary>Nạp sẵn danh sách yêu thích của người dùng vào HttpContext.Items["yt"] để PartialView không phải truy vấn DB.</summary>
public class NapYeuThichFilter : IActionFilter
{
    private readonly IYeuThichRepository _yt;
    public NapYeuThichFilter(IYeuThichRepository yt) => _yt = yt;

    public void OnActionExecuting(ActionExecutingContext ctx)
    {
        var u = ctx.HttpContext.User;
        ctx.HttpContext.Items["yt"] = u.Identity?.IsAuthenticated == true && int.TryParse(u.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            ? _yt.GetIds(id) : new HashSet<int>();
    }

    public void OnActionExecuted(ActionExecutedContext ctx) { }
}

public class NapYeuThichAttribute : TypeFilterAttribute
{
    public NapYeuThichAttribute() : base(typeof(NapYeuThichFilter)) { }
}
