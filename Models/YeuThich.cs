using System;
using System.Collections.Generic;

namespace ChronoWatch.Models;

public partial class YeuThich
{
    public int MaTk { get; set; }

    public int MaDh { get; set; }

    public DateTime NgayThem { get; set; }

    public virtual DongHo MaDhNavigation { get; set; } = null!;

    public virtual TaiKhoan MaTkNavigation { get; set; } = null!;
}
