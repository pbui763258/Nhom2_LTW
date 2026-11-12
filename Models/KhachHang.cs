using System;
using System.Collections.Generic;

namespace ChronoWatch.Models;

public partial class KhachHang
{
    public int MaKh { get; set; }

    public string HoTen { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string MatKhauHash { get; set; } = null!;

    public string? DienThoai { get; set; }

    public string? DiaChi { get; set; }

    public DateTime NgayDangKy { get; set; }

    public int TrangThai { get; set; }
}
