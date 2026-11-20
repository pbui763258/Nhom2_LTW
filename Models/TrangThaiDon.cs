namespace ChronoWatch.Models;

/// <summary>Trạng thái đơn hàng: 0 Chờ xử lý, 1 Đang giao, 2 Đã giao, 3 Đã hủy.</summary>
public static class TrangThaiDon
{
    public static string Nhan(int t) => t switch { 0 => "Chờ xử lý", 1 => "Đang giao", 2 => "Đã giao", 3 => "Đã hủy", _ => "Khác" };
    public static string Badge(int t) => t switch { 0 => "text-bg-warning", 1 => "text-bg-info", 2 => "text-bg-success", 3 => "text-bg-secondary", _ => "text-bg-light" };
    /// <summary>Chỉ cho phép đi tiếp: 0→1, 0→3, 1→2, 1→3. Đơn đã giao/đã hủy là trạng thái cuối.</summary>
    public static bool ChoPhep(int tu, int den) => (tu, den) is (0, 1) or (0, 3) or (1, 2) or (1, 3);
}
