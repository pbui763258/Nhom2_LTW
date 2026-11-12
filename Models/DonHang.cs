using System;
using System.Collections.Generic;

namespace ChronoWatch.Models;

public partial class DonHang
{
    public int MaDon { get; set; }

    public int? MaTk { get; set; }

    public DateTime NgayDat { get; set; }

    public string? HoTenNhan { get; set; }

    public string? SoDienThoai { get; set; }

    public string? DiaChi { get; set; }

    public string? GhiChu { get; set; }

    public string? PhuongThucTt { get; set; }

    public decimal TongTien { get; set; }

    public string? MaGiamGia { get; set; }

    public decimal? TienGiam { get; set; }

    public int TrangThaiThanhToan { get; set; }

    public int TrangThai { get; set; }

    public int? MaNvxuLy { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<LichSuDon> LichSuDons { get; set; } = new List<LichSuDon>();

    public virtual NhanVien? MaNvxuLyNavigation { get; set; }

    public virtual TaiKhoan? MaTkNavigation { get; set; }
}
