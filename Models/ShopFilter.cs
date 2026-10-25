using System.Globalization;
namespace ChronoWatch.Models;

// Tham số lọc lấy từ query string: /Shop?maTH=1&maTH=3&giaDen=6000000&trang=2
public class ShopFilter
{
    public List<int> MaTH { get; set; } = new();
    public int? MaLM { get; set; }
    public decimal? GiaTu { get; set; }
    public decimal? GiaDen { get; set; }
    public string? ChatLieuDay { get; set; }
    public string? GioiTinh { get; set; }
    public string? PhongCach { get; set; }
    public string? TuKhoa { get; set; }
    public string SapXep { get; set; } = "moinhat";   // moinhat | giatang | giagiam
    public int Trang { get; set; } = 1;
    public int SoDong { get; set; } = 12;

    /// <summary>Chuỗi query giữ nguyên bộ lọc khi chuyển trang.</summary>
    public string ToQuery(int trang)
    {
        var p = new List<string>();
        foreach (var t in MaTH) p.Add($"maTH={t}");
        if (MaLM.HasValue) p.Add($"maLM={MaLM}");
        if (GiaTu.HasValue) p.Add($"giaTu={GiaTu.Value.ToString(CultureInfo.InvariantCulture)}");
        if (GiaDen.HasValue) p.Add($"giaDen={GiaDen.Value.ToString(CultureInfo.InvariantCulture)}");
        if (!string.IsNullOrWhiteSpace(ChatLieuDay)) p.Add("chatLieuDay=" + Uri.EscapeDataString(ChatLieuDay));
        if (!string.IsNullOrWhiteSpace(GioiTinh)) p.Add("gioiTinh=" + Uri.EscapeDataString(GioiTinh));
        if (!string.IsNullOrWhiteSpace(PhongCach)) p.Add("phongCach=" + Uri.EscapeDataString(PhongCach));
        if (!string.IsNullOrWhiteSpace(TuKhoa)) p.Add("tuKhoa=" + Uri.EscapeDataString(TuKhoa));
        p.Add("sapXep=" + SapXep);
        p.Add($"trang={trang}");
        return string.Join("&", p);
    }
}
