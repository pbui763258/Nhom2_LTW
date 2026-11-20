using System.ComponentModel.DataAnnotations;
using ChronoWatch.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace ChronoWatch.ViewModels
{
    public class CartLine
    {
        public DongHo Sp { get; set; } = null!;
        public int Sl { get; set; }
        public decimal ThanhTien => Sp.GiaHienTai * Sl;
    }

    public class CartViewModel
    {
        public List<CartLine> Lines { get; set; } = new();
        public decimal Tong => Lines.Sum(l => l.ThanhTien);
    }

    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Nhập họ tên người nhận."), StringLength(100, ErrorMessage = "Tối đa 100 ký tự.")]
        [Display(Name = "Họ tên người nhận")]
        public string HoTenNhan { get; set; } = "";

        [Required(ErrorMessage = "Nhập số điện thoại."), RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại gồm 10 chữ số, bắt đầu bằng 0.")]
        [Display(Name = "Số điện thoại")]
        public string SoDienThoai { get; set; } = "";

        [Required(ErrorMessage = "Nhập địa chỉ giao hàng."), StringLength(250, ErrorMessage = "Tối đa 250 ký tự.")]
        [Display(Name = "Địa chỉ giao hàng")]
        public string DiaChi { get; set; } = "";

        [StringLength(500, ErrorMessage = "Tối đa 500 ký tự.")]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        [Required(ErrorMessage = "Chọn phương thức thanh toán.")]
        public string PhuongThucTt { get; set; } = "COD";   // COD | CK

        [StringLength(30)]
        [Display(Name = "Mã giảm giá")]
        public string? MaGiamGia { get; set; }

        // Chỉ để hiển thị lại trên form, không nhận từ client
        [ValidateNever] public CartViewModel Cart { get; set; } = new();
        [ValidateNever] public decimal TienGiam { get; set; }
    }

    public class DongHoFormViewModel
    {
        public int MaDh { get; set; }

        [Required(ErrorMessage = "Nhập tên đồng hồ."), StringLength(200, ErrorMessage = "Tối đa 200 ký tự.")]
        [Display(Name = "Tên đồng hồ")]
        public string TenDh { get; set; } = "";

        [Range(1, int.MaxValue, ErrorMessage = "Chọn thương hiệu.")]
        [Display(Name = "Thương hiệu")]
        public int MaTh { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Chọn loại máy.")]
        [Display(Name = "Loại máy")]
        public int MaLm { get; set; }

        [Range(1000, 1_000_000_000, ErrorMessage = "Giá bán không hợp lệ.")]
        [Display(Name = "Giá bán (₫)")]
        public decimal GiaBan { get; set; }

        [Range(1000, 1_000_000_000, ErrorMessage = "Giá khuyến mãi không hợp lệ.")]
        [Display(Name = "Giá khuyến mãi (₫)")]
        public decimal? GiaKhuyenMai { get; set; }

        [Range(0, 100000, ErrorMessage = "Số lượng từ 0 đến 100000.")]
        [Display(Name = "Số lượng tồn")]
        public int SoLuongTon { get; set; }

        [Display(Name = "Giới tính")] public string? GioiTinh { get; set; }
        [Display(Name = "Phong cách")] public string? PhongCach { get; set; }
        [StringLength(50), Display(Name = "Chất liệu dây")] public string? ChatLieuDay { get; set; }
        [StringLength(50), Display(Name = "Kính")] public string? Kinh { get; set; }
        [Range(0, 99.9, ErrorMessage = "Đường kính từ 0 đến 99.9 mm.")]
        [Display(Name = "Đường kính (mm)")] public decimal? DuongKinh { get; set; }
        [Range(0, 1000, ErrorMessage = "Chống nước từ 0 đến 1000 ATM.")]
        [Display(Name = "Chống nước (ATM)")] public int? ChongNuoc { get; set; }
        [Range(0, 120, ErrorMessage = "Bảo hành từ 0 đến 120 tháng.")]
        [Display(Name = "Bảo hành (tháng)")] public int? BaoHanh { get; set; }
        [StringLength(4000), Display(Name = "Mô tả")] public string? MoTa { get; set; }
        [Display(Name = "Đang bán")] public bool DangBan { get; set; } = true;

        public string? AnhBia { get; set; }
        [Display(Name = "Ảnh bìa")] public IFormFile? AnhBiaFile { get; set; }
    }
}
namespace ChronoWatch.ViewModels
{
    /// <summary>Form tư vấn chọn đồng hồ (gửi bằng GET để kết quả chia sẻ được qua đường dẫn).</summary>
    public class TuVanViewModel
    {
        public string? NganSach { get; set; }
        public string? PhongCach { get; set; }
        public string? GioiTinh { get; set; }
        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever] public List<ChronoWatch.Models.DongHo>? KetQua { get; set; }   // null = chưa tìm
    }
}
