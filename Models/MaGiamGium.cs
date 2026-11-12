using System;
using System.Collections.Generic;

namespace ChronoWatch.Models;

public partial class MaGiamGium
{
    public int MaGg { get; set; }

    public string Ma { get; set; } = null!;

    public string LoaiGiam { get; set; } = null!;

    public decimal GiaTri { get; set; }

    public decimal DonToiThieu { get; set; }

    public int SoLuong { get; set; }

    public DateTime? HetHan { get; set; }

    public int TrangThai { get; set; }
}
