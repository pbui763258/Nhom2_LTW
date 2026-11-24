namespace ChronoWatch.Services;

/// <summary>
/// Chống đoán mật khẩu: đếm số lần đăng nhập SAI và khóa tạm.
/// Hai lớp đếm (đều lưu trong RAM, khởi động lại web thì đếm lại từ đầu):
///  1) theo cặp (địa chỉ IP + tên đăng nhập): tối đa 5 lần sai -> khóa 15 phút.
///     Gắn kèm IP để kẻ xấu KHÔNG thể cố tình nhập sai nhiều lần để khóa tài khoản admin của người khác.
///  2) theo riêng địa chỉ IP: tối đa 20 lần sai (với bất kỳ tên nào) -> khóa 15 phút.
///     Chặn kiểu thử lần lượt nhiều tên đăng nhập khác nhau.
/// Dùng chung một đối tượng cho cả web (đăng ký Singleton trong Program.cs).
/// </summary>
public class GioiHanDangNhap
{
    public const int ToiDaMoiTaiKhoan = 5;
    public const int ToiDaMoiIp = 20;
    public static readonly TimeSpan ThoiGianKhoa = TimeSpan.FromMinutes(15);

    private sealed class BoDem { public int Sai; public DateTimeOffset LanSaiCuoi; }

    private readonly TimeProvider _time;
    private readonly object _khoa = new();
    private readonly Dictionary<string, BoDem> _dem = new();

    // TimeProvider để test được: test đưa đồng hồ giả vào, không phải ngồi chờ 15 phút thật
    public GioiHanDangNhap(TimeProvider time) => _time = time;

    private static string KeyTaiKhoan(string ip, string ten) => $"u|{ip}|{ten.Trim().ToLowerInvariant()}";
    private static string KeyIp(string ip) => $"ip|{ip}";

    /// <summary>Trả về thời gian còn bị khóa, hoặc null nếu được phép thử đăng nhập.</summary>
    public TimeSpan? DangKhoa(string ip, string tenDangNhap)
    {
        lock (_khoa)
        {
            var a = ConKhoa(KeyTaiKhoan(ip, tenDangNhap), ToiDaMoiTaiKhoan);
            var b = ConKhoa(KeyIp(ip), ToiDaMoiIp);
            if (a == null) return b;
            if (b == null) return a;
            return a > b ? a : b;
        }
    }

    /// <summary>Ghi nhận 1 lần sai mật khẩu / sai tên. Chỉ gọi khi thực sự đã kiểm tra mật khẩu và sai.</summary>
    public void GhiNhanSai(string ip, string tenDangNhap)
    {
        lock (_khoa)
        {
            Tang(KeyTaiKhoan(ip, tenDangNhap));
            Tang(KeyIp(ip));
            if (_dem.Count > 2000) DonRac();   // tránh phình RAM nếu bị quét hàng nghìn tên
        }
    }

    /// <summary>Đăng nhập đúng thì xóa bộ đếm của cặp (IP + tên). Bộ đếm theo IP giữ nguyên.</summary>
    public void XoaSauKhiThanhCong(string ip, string tenDangNhap)
    {
        lock (_khoa) _dem.Remove(KeyTaiKhoan(ip, tenDangNhap));
    }

    // ---------- Hàm phụ (luôn gọi bên trong lock) ----------
    private TimeSpan? ConKhoa(string key, int toiDa)
    {
        if (!_dem.TryGetValue(key, out var d) || d.Sai < toiDa) return null;
        var daQua = _time.GetUtcNow() - d.LanSaiCuoi;
        return daQua < ThoiGianKhoa ? ThoiGianKhoa - daQua : null;
    }

    private void Tang(string key)
    {
        var now = _time.GetUtcNow();
        if (!_dem.TryGetValue(key, out var d)) _dem[key] = d = new BoDem();
        // Quá 15 phút kể từ lần sai trước thì coi như làm lại từ đầu (cửa sổ trượt)
        else if (now - d.LanSaiCuoi >= ThoiGianKhoa) d.Sai = 0;
        d.Sai++;
        d.LanSaiCuoi = now;
    }

    private void DonRac()
    {
        var now = _time.GetUtcNow();
        foreach (var k in _dem.Where(x => now - x.Value.LanSaiCuoi >= ThoiGianKhoa).Select(x => x.Key).ToList())
            _dem.Remove(k);
    }
}
