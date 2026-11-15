using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;

namespace ChronoWatch.Models
{
    public class DanhMuc
    {
        public string Ten { get; set; } = "";
        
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
}