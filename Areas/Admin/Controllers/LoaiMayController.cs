using ChronoWatch.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
namespace ChronoWatch.Areas.Admin.Controllers;

// CRUD bảng LoaiMay: /Admin/LoaiMay. Toàn bộ xử lý nằm ở DanhMucBaseController.
public class LoaiMayController : DanhMucBaseController
{
    public LoaiMayController(IDanhMucRepository repo, IMemoryCache cache, ILogger<LoaiMayController> log) : base(repo, cache, log) { }
    protected override string Loai => "loaimay";
}
