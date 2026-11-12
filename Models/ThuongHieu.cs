using System;
using System.Collections.Generic;

namespace ChronoWatch.Models;

public partial class ThuongHieu
{
    public int MaTh { get; set; }

    public string TenTh { get; set; } = null!;

    public string? MoTa { get; set; }

    public int TrangThai { get; set; }

    public virtual ICollection<DongHo> DongHos { get; set; } = new List<DongHo>();
}
