using System.Globalization;

namespace ChronoWatch.Models
{
    public partial class DongHo
    {
        public static string Money(decimal v) => v.ToString("N0", new CultureInfo("vi-VN")) + "₫";
    }
}