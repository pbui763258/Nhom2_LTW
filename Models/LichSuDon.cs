using System;
using System.Collections.Generic;

namespace ChronoWatch.Models;

public partial class LichSuDon
{
    public int MaLs { get; set; }

    public int MaDon { get; set; }

    public int TrangThai { get; set; }

    public DateTime ThoiGian { get; set; }

    public virtual DonHang MaDonNavigation { get; set; } = null!;
}
