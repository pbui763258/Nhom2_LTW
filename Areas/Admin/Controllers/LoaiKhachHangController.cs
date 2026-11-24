using ChronoWatch.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
namespace ChronoWatch.Areas.Admin.Controllers;

// CRUD bảng LoaiKhachHang (Thường / Thân thiết / VIP...): /Admin/LoaiKhachHang. Toàn bộ xử lý nằm ở DanhMucBaseController.
public class LoaiKhachHangController : DanhMucBaseController
{
    public LoaiKhachHangController(IDanhMucRepository repo, IMemoryCache cache, ILogger<LoaiKhachHangController> log) : base(repo, cache, log) { }
    protected override string Loai => "loaikh";
}
