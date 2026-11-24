using ChronoWatch.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
namespace ChronoWatch.Areas.Admin.Controllers;

// CRUD bảng ThuongHieu: /Admin/ThuongHieu. Toàn bộ xử lý nằm ở DanhMucBaseController.
public class ThuongHieuController : DanhMucBaseController
{
    public ThuongHieuController(IDanhMucRepository repo, IMemoryCache cache, ILogger<ThuongHieuController> log) : base(repo, cache, log) { }
    protected override string Loai => "thuonghieu";
}
