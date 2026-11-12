using System;
using System.Collections.Generic;

namespace ChronoWatch.Models;

public partial class DanhGium
{
    public int MaDg { get; set; }

    public int MaDh { get; set; }

    public int MaTk { get; set; }

    public int SoSao { get; set; }

    public string? NoiDung { get; set; }

    public DateTime NgayTao { get; set; }

    public virtual DongHo MaDhNavigation { get; set; } = null!;

    public virtual TaiKhoan MaTkNavigation { get; set; } = null!;
}
