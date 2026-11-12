using System;
using System.Collections.Generic;

namespace ChronoWatch.Models;

public partial class ChiTietDonHang
{
    public int MaDon { get; set; }

    public int MaDh { get; set; }

    public int SoLuong { get; set; }

    public decimal DonGia { get; set; }

    public virtual DongHo MaDhNavigation { get; set; } = null!;

    public virtual DonHang MaDonNavigation { get; set; } = null!;
}
