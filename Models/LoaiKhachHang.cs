namespace ChronoWatch.Models;

/// <summary>Loại (hạng) khách hàng: Thường, Thân thiết, VIP... Khách chưa được gán loại nào được coi là "Thường".</summary>
public class LoaiKhachHang
{
    public const string MacDinh = "Thường";

    public int MaLoaiKh { get; set; }
    public string TenLoai { get; set; } = "";
    public string? MoTa { get; set; }
    public int TrangThai { get; set; } = 1;     // 1 hiện, 0 ẩn
}

/// <summary>Gán loại khách hàng cho 1 tài khoản (mỗi khách tối đa 1 dòng). Bảng riêng nên không đụng tới bảng TaiKhoan.</summary>
public class PhanLoaiKhachHang
{
    public int MaTk { get; set; }
    public int MaLoaiKh { get; set; }
}
