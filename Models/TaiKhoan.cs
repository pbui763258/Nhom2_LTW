using System.ComponentModel.DataAnnotations;
namespace ChronoWatch.Models;

/// <summary>Các vai trò trong hệ thống (khớp với cột TaiKhoan.VaiTro).</summary>
public static class AppRoles
{
    public const string Admin = "Admin";
    public const string KhachHang = "KhachHang";
}

public class TaiKhoan
{
    public int MaTK { get; set; }
    public string TenDangNhap { get; set; } = "";
    public string MatKhauHash { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string? Email { get; set; }
    public string VaiTro { get; set; } = AppRoles.KhachHang;
    public int TrangThai { get; set; } = 1;       // 1: hoạt động, 0: khóa
}

public class LoginViewModel
{
    [Required(ErrorMessage = "Nhập tên đăng nhập")]
    [Display(Name = "Tên đăng nhập")]
    public string TenDangNhap { get; set; } = "";

    [Required(ErrorMessage = "Nhập mật khẩu")]
    [DataType(DataType.Password), Display(Name = "Mật khẩu")]
    public string MatKhau { get; set; } = "";

    [Display(Name = "Ghi nhớ đăng nhập")]
    public bool GhiNho { get; set; }

    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Nhập họ tên"), StringLength(100)]
    [Display(Name = "Họ và tên")]
    public string HoTen { get; set; } = "";

    [Required(ErrorMessage = "Nhập tên đăng nhập")]
    [RegularExpression(@"^[a-zA-Z0-9_.]{4,30}$", ErrorMessage = "4–30 ký tự: chữ, số, dấu _ hoặc .")]
    [Display(Name = "Tên đăng nhập")]
    public string TenDangNhap { get; set; } = "";

    [EmailAddress(ErrorMessage = "Email không hợp lệ"), StringLength(100)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Nhập mật khẩu"), StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
    [DataType(DataType.Password), Display(Name = "Mật khẩu")]
    public string MatKhau { get; set; } = "";

    [Required(ErrorMessage = "Nhập lại mật khẩu")]
    [Compare(nameof(MatKhau), ErrorMessage = "Mật khẩu nhập lại không khớp")]
    [DataType(DataType.Password), Display(Name = "Nhập lại mật khẩu")]
    public string NhapLaiMatKhau { get; set; } = "";
}
