using System;
using System.Collections.Generic;

namespace ChronoWatch.Models;

public partial class DongHo
{
    public int MaDh { get; set; }

    public string TenDh { get; set; } = null!;

    public int MaTh { get; set; }

    public int MaLm { get; set; }

    public decimal GiaBan { get; set; }

    public decimal? GiaKhuyenMai { get; set; }

    public int SoLuongTon { get; set; }

    public string? AnhBia { get; set; }

    public string? ChatLieuDay { get; set; }

    public string? Kinh { get; set; }

    public string? GioiTinh { get; set; }

    public decimal? DuongKinh { get; set; }

    public int? ChongNuoc { get; set; }

    public int? BaoHanh { get; set; }

    public string? MoTa { get; set; }

    public string? PhongCach { get; set; }

    public int TrangThai { get; set; }

    public DateTime NgayTao { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<DanhGium> DanhGia { get; set; } = new List<DanhGium>();

    public virtual ICollection<HinhAnh> HinhAnhs { get; set; } = new List<HinhAnh>();

    public virtual LoaiMay MaLmNavigation { get; set; } = null!;

    public virtual ThuongHieu MaThNavigation { get; set; } = null!;

    public virtual ICollection<YeuThich> YeuThiches { get; set; } = new List<YeuThich>();
}
