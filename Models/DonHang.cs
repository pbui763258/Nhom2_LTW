using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;
namespace ChronoWatch.Models;

public class DonHangItem
{
    public int MaDH { get; set; }
    public string TenDH { get; set; } = "";
    public string? AnhBia { get; set; }
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien => SoLuong * DonGia;
}

public class DonHang
{
    public int MaDon { get; set; }
    public DateTime NgayDat { get; set; }
    public decimal TongTien { get; set; }
    public int TrangThai { get; set; }
    public int? MaTK { get; set; }
    public string? HoTenNhan { get; set; }
    public string? SoDienThoai { get; set; }
    public string? DiaChi { get; set; }
    public string? GhiChu { get; set; }
    public string? PhuongThucTT { get; set; }   // COD | CK
    public string? MaGiamGia { get; set; }      // mã đã dùng (nếu có)
    public decimal? TienGiam { get; set; }      
    public int TrangThaiThanhToan { get; set; } = 0;
    public int? MaNVXuLy { get; set; }
    [NotMapped] public List<LichSuDon> LichSu { get; set; } = new();   // chỉ nạp khi xem chi tiết 1 đơn
    public List<ChiTietDonHang> ChiTiets { get; set; } = new();       // quan hệ EF
    [NotMapped] public List<DonHangItem> Items { get; set; } = new(); // dữ liệu hiển thị (kèm tên đồng hồ), repository điền vào

    // 0 Chờ xử lý -> 1 Đang giao -> 2 Đã giao; hủy được khi chưa giao xong (khớp ThongKeRepository)
    public static string Nhan(int tt) => tt switch { 0 => "Chờ xử lý", 1 => "Đang giao", 2 => "Đã giao", 3 => "Đã hủy", _ => "Khác" };
    public static string Mau(int tt) => tt switch { 0 => "warning", 1 => "info", 2 => "success", 3 => "secondary", _ => "light" };
    public static string NhanPT(string? pt) => pt == "CK" ? "Chuyển khoản ngân hàng" : "Thanh toán khi nhận hàng (COD)";
    public static string NhanLichSu(int tt) => tt == 0 ? "Đã đặt hàng" : Nhan(tt);
    public decimal TamTinh => TongTien + (TienGiam ?? 0);
    public string NhanTT => Nhan(TrangThai);
    public string MauTT => Mau(TrangThai);
    public int? TrangThaiTiep => TrangThai is 0 or 1 ? TrangThai + 1 : null;
    public bool HuyDuoc => TrangThai is 0 or 1;
}

public record DanhGiaItem(string HoTen, int SoSao, string? NoiDung, DateTime NgayTao);

public record CartLine(DongHo D, int Sl) { public decimal Tien => D.GiaHienTai * Sl; }

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Nhập họ tên người nhận"), StringLength(100)]
    [Display(Name = "Họ tên người nhận")] public string HoTenNhan { get; set; } = "";

    [Required(ErrorMessage = "Nhập số điện thoại"), RegularExpression(@"^(0|\+84)\d{9,10}$", ErrorMessage = "Số điện thoại không hợp lệ")]
    [Display(Name = "Số điện thoại")] public string SoDienThoai { get; set; } = "";

    [Required(ErrorMessage = "Nhập địa chỉ giao hàng"), StringLength(300)]
    [Display(Name = "Địa chỉ giao hàng")] public string DiaChi { get; set; } = "";

    [Required, RegularExpression("^(COD|CK)$", ErrorMessage = "Chọn phương thức thanh toán")]
    [Display(Name = "Phương thức thanh toán")] public string PhuongThucTT { get; set; } = "COD";

    [StringLength(500), Display(Name = "Ghi chú (không bắt buộc)")] public string? GhiChu { get; set; }

    [BindNever] public List<CartLine> Lines { get; set; } = new();
    [BindNever] public decimal TamTinh { get; set; }
    [BindNever] public decimal Giam { get; set; }
    [BindNever] public string? Ma { get; set; }
    [BindNever] public decimal Tong { get; set; }      // = TamTinh - Giam: số tiền khách phải trả
}
