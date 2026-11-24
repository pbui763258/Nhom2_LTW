using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
namespace ChronoWatch.Models;

// Dùng chung cho ThuongHieu (MaTH/TenTH) và LoaiMay (MaLM/TenLM)
public class DanhMuc
{
    public int Ma { get; set; }
    [Required(ErrorMessage = "Nhập tên"), StringLength(50)]
    [Display(Name = "Tên")]
    public string Ten { get; set; } = "";
    [Display(Name = "Mô tả")] public string? MoTa { get; set; }
    [Display(Name = "Trạng thái")] public int TrangThai { get; set; } = 1;   // 1: hiện, 0: ẩn

    /// <summary>Tên không dấu, viết thường, nối bằng "-" (vd "Daniel Wellington" -> "daniel-wellington").
    /// Logo thương hiệu nằm ở wwwroot/images/brands/{Slug}.svg (hoặc .png/.webp/.jpg)</summary>
    public string Slug
    {
        get
        {
            var s = Ten.Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var ch in s)
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(ch);
            return Regex.Replace(sb.ToString().ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
        }
    }
}
