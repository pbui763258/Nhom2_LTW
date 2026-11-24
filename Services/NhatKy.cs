using System.Text;
namespace ChronoWatch.Services;

/// <summary>Hỗ trợ ghi nhật ký (log) an toàn.</summary>
public static class NhatKy
{
    /// <summary>
    /// Làm sạch chuỗi DO NGƯỜI DÙNG NHẬP trước khi ghi vào log: thay ký tự điều khiển (xuống dòng, tab...) bằng "_"
    /// để không ai giả mạo được một dòng log mới (log injection), và cắt ngắn để log không bị phình.
    /// Quy ước của project: KHÔNG BAO GIỜ ghi mật khẩu (kể cả mật khẩu tạm), mã băm, token hay số điện thoại/địa chỉ vào log.
    /// </summary>
    public static string LamSach(string? s, int toiDa = 60)
    {
        if (string.IsNullOrEmpty(s)) return "";
        var sb = new StringBuilder(Math.Min(s.Length, toiDa + 1));
        foreach (var c in s)
        {
            if (sb.Length >= toiDa) { sb.Append('…'); break; }
            sb.Append(char.IsControl(c) ? '_' : c);
        }
        return sb.ToString();
    }
}
