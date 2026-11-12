using System;
using System.Collections.Generic;

namespace ChronoWatch.Models;

public partial class HinhAnh
{
    public int MaAnh { get; set; }

    public int MaDh { get; set; }

    public string DuongDan { get; set; } = null!;

    public int ThuTu { get; set; }

    public virtual DongHo MaDhNavigation { get; set; } = null!;
}
