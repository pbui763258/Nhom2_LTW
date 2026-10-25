using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ChronoWatch.Models;

public class YeuThich
{
    public int MaTK { get; set; }
    public int MaDH { get; set; }
    public DateTime NgayThem { get; set; }
    public DongHo DongHo { get; set; } = null!;
}

public class LichSuDon
{
    public int MaLS { get; set; }
    public int MaDon { get; set; }
    public int TrangThai { get; set; }
    public DateTime ThoiGian { get; set; }
}

public class MaGiamGia
{
    public int MaGG { get; set; }

    [Required(ErrorMessage = "Nhập mã"), StringLength(30), RegularExpression(@"^[A-Za-z0-9_-]+$", ErrorMessage = "Mã chỉ gồm chữ, số, - và _")]
    [Display(Name = "Mã giảm giá")] public string Ma { get; set; } = "";

    [Display(Name = "Loại giảm")] public string LoaiGiam { get; set; } = "PT";   // PT = %, VND = số tiền

    [Range(1, 2000000000, ErrorMessage = "Giá trị phải lớn hơn 0")]
    [Display(Name = "Giá trị (% hoặc ₫)")] public decimal GiaTri { get; set; }

    [Range(0, 2000000000)] [Display(Name = "Đơn tối thiểu (₫)")] public decimal DonToiThieu { get; set; }
    [Range(0, 1000000)] [Display(Name = "Số lượt còn lại")] public int SoLuong { get; set; }
    [Display(Name = "Hết hạn (bỏ trống = không giới hạn)")] public DateTime? HetHan { get; set; }
    [Display(Name = "Trạng thái")] public int TrangThai { get; set; } = 1;

    [NotMapped] public string MoTaGiam => LoaiGiam == "PT" ? $"Giảm {GiaTri:0.#}%" : $"Giảm {DongHo.Money(GiaTri)}";
}

/// <summary>Biểu mẫu trang Tư vấn chọn đồng hồ. Mục nào để trống là "không quan trọng".</summary>
public class TuVanForm
{
    public static readonly (string Gia, string Nhan)[] NganSachs =
    {
        ("0-2000000", "Dưới 2 triệu"), ("2000000-5000000", "2 – 5 triệu"), ("5000000-10000000", "5 – 10 triệu"),
        ("10000000-20000000", "10 – 20 triệu"), ("20000000-", "Trên 20 triệu")
    };
    public string? NganSach { get; set; }
    public string? PhongCach { get; set; }
    public string? GioiTinh { get; set; }
    public int? MaLM { get; set; }
    public int? MaTH { get; set; }
    public string? ChatLieuDay { get; set; }

    public bool DaChon => !string.IsNullOrEmpty(NganSach) || !string.IsNullOrEmpty(PhongCach) || !string.IsNullOrEmpty(GioiTinh)
                          || MaLM.HasValue || MaTH.HasValue || !string.IsNullOrEmpty(ChatLieuDay);

    /// <summary>"2000000-5000000" -> (2000000, 5000000); "20000000-" -> (20000000, null).</summary>
    public (decimal? Tu, decimal? Den) Khoang()
    {
        var p = (NganSach ?? "").Split('-');
        if (p.Length != 2) return (null, null);
        return (decimal.TryParse(p[0], out var a) ? a : null, decimal.TryParse(p[1], out var b) ? b : null);
    }
}

public record GoiY(DongHo D, int Diem, int PhanTram, List<string> LyDo);
