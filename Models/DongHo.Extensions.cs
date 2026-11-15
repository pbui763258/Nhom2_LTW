using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Linq;

namespace ChronoWatch.Models
{
    public partial class DongHo
    {
        [NotMapped] public string TenTH => MaThNavigation?.TenTh ?? "";
        [NotMapped] public string TenLM => MaLmNavigation?.TenLm ?? "";
        [NotMapped] public decimal GiaHienTai => GiaKhuyenMai ?? GiaBan;
        [NotMapped] public double? DiemTB => DanhGia != null && DanhGia.Any() ? DanhGia.Average(x => x.SoSao) : null;
        [NotMapped] public int SoDanhGia => DanhGia?.Count ?? 0;

        public int PhanTramGiam => GiaKhuyenMai.HasValue && GiaBan > 0 ? (int)Math.Round((1 - GiaKhuyenMai.Value / GiaBan) * 100) : 0;
        public string GiaHienTaiText => Money(GiaHienTai);
        public string GiaBanText => Money(GiaBan);
        public static string Money(decimal v) => v.ToString("N0", new CultureInfo("vi-VN")) + "₫";

        public static readonly string[] DanhSachPhongCach = { "Công sở", "Thể thao", "Thời trang", "Sang trọng" };
        public static readonly string[] DanhSachGioiTinh = { "Nam", "Nữ", "Unisex" };
    }
}