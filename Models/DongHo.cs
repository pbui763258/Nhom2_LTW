using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace ChronoWatch.Models;

public class DongHo
{
    public int MaDH { get; set; }

    [Required(ErrorMessage = "Nhập tên đồng hồ"), StringLength(200)]
    [Display(Name = "Tên đồng hồ")]
    public string TenDH { get; set; } = "";

    [Display(Name = "Thương hiệu")] public int MaTH { get; set; }
    [NotMapped] public string TenTH { get; set; } = "";             // lấy từ ThuongHieu khi truy vấn

    [Display(Name = "Loại máy")] public int MaLM { get; set; }
    [NotMapped] public string TenLM { get; set; } = "";

    [Range(0, 2000000000, ErrorMessage = "Giá bán không hợp lệ")]
    [Display(Name = "Giá bán (₫)")]
    public decimal GiaBan { get; set; }

    [Display(Name = "Giá khuyến mãi (₫, bỏ trống nếu không giảm)")]
    public decimal? GiaKhuyenMai { get; set; }

    [Range(0, 100000, ErrorMessage = "Tồn kho không hợp lệ")]
    [Display(Name = "Số lượng tồn")]
    public int SoLuongTon { get; set; }

    public string? AnhBia { get; set; }

    [StringLength(50), Display(Name = "Chất liệu dây")] public string? ChatLieuDay { get; set; }
    [StringLength(50), Display(Name = "Loại kính")] public string? Kinh { get; set; }
    [Display(Name = "Giới tính")] public string? GioiTinh { get; set; }
    [StringLength(20), Display(Name = "Phong cách")] public string? PhongCach { get; set; }
    public static readonly string[] DanhSachPhongCach = { "Công sở", "Thể thao", "Thời trang", "Sang trọng" };
    public static readonly string[] DanhSachGioiTinh = { "Nam", "Nữ", "Unisex" };

    [Range(20, 60, ErrorMessage = "Đường kính từ 20 đến 60 mm")]
    [Display(Name = "Đường kính mặt (mm)")]
    public decimal? DuongKinh { get; set; }

    [Range(0, 30, ErrorMessage = "Chống nước từ 0 đến 30 ATM")]
    [Display(Name = "Chống nước (ATM)")]
    public int? ChongNuoc { get; set; }

    [Range(0, 120, ErrorMessage = "Bảo hành từ 0 đến 120 tháng")]
    [Display(Name = "Bảo hành (tháng)")]
    public int? BaoHanh { get; set; }

    [Display(Name = "Mô tả")] public string? MoTa { get; set; }

    [Display(Name = "Trạng thái")] public int TrangThai { get; set; } = 1;   // 1: đang bán, 0: ngừng kinh doanh
    public DateTime NgayTao { get; set; }
    [NotMapped] public double? DiemTB { get; set; }                                       // điểm sao trung bình (null nếu chưa có đánh giá)
    [NotMapped] public int SoDanhGia { get; set; }
    [NotMapped] public decimal GiaHienTai { get; set; }                       // = GiaKhuyenMai ?? GiaBan, tính khi truy vấn

    // Quan hệ (navigation). Form admin không được gán các thuộc tính này.
    [BindNever, ValidateNever] public ThuongHieu ThuongHieu { get; set; } = null!;
    [BindNever, ValidateNever] public LoaiMay LoaiMay { get; set; } = null!;
    [BindNever, ValidateNever] public List<DanhGia> DanhGias { get; set; } = new();

    public int PhanTramGiam => GiaKhuyenMai.HasValue && GiaBan > 0
        ? (int)Math.Round((1 - GiaKhuyenMai.Value / GiaBan) * 100) : 0;
    public string GiaHienTaiText => Money(GiaHienTai);
    public string GiaBanText => Money(GiaBan);
    public static string Money(decimal v) => v.ToString("N0", new CultureInfo("vi-VN")) + "₫";
}
