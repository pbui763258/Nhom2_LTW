using System.Security.Claims;
using ChronoWatch.Repositories;
using ChronoWatch.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ChronoWatch.Controllers;

[Authorize]
public class YeuThichController : Controller
{
    private readonly IYeuThichRepository _yt;
    private readonly IDongHoRepository _dongHo;
    public YeuThichController(IYeuThichRepository yt, IDongHoRepository dongHo) { _yt = yt; _dongHo = dongHo; }
    private int MaTK => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public IActionResult Index() => View(_dongHo.GetByIds(_yt.GetIdsMoiNhat(MaTK)));

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Toggle(int id)
    {
        var d = _dongHo.GetById(id, onlyActive: true);
        if (d == null) return NotFound();
        TempData["Msg"] = _yt.Toggle(MaTK, id) ? $"Đã thêm “{d.TenDH}” vào danh sách yêu thích." : $"Đã bỏ “{d.TenDH}” khỏi danh sách yêu thích.";
        return this.QuayLai();
    }
}
