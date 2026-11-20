using ChronoWatch.Filters;
using ChronoWatch.Models;
using ChronoWatch.Services;
using ChronoWatch.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ChronoWatch.Controllers
{
    [NapYeuThich]
    public class TuVanController : Controller
    {
        private readonly ITuVanService _tuVan;
        public TuVanController(ITuVanService tuVan) => _tuVan = tuVan;

        public async Task<IActionResult> Index(TuVanViewModel vm)
        {
            // Giá trị lạ trên đường dẫn thì bỏ qua thay vì báo lỗi
            if (!TuVanService.NganSach.Any(x => x.Key == vm.NganSach)) vm.NganSach = null;
            if (!DongHo.DanhSachPhongCach.Contains(vm.PhongCach ?? "")) vm.PhongCach = null;
            if (!DongHo.DanhSachGioiTinh.Contains(vm.GioiTinh ?? "")) vm.GioiTinh = null;

            if (vm.NganSach != null) vm.KetQua = await _tuVan.GoiYAsync(vm.NganSach, vm.PhongCach, vm.GioiTinh);
            return View(vm);
        }
    }
}
