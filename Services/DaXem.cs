namespace ChronoWatch.Services;

/// <summary>Các đồng hồ khách vừa xem (mới nhất đầu tiên), lưu trong Session.</summary>
public static class DaXem
{
    private const string Key = "daxem";
    public static List<int> Get(ISession s) =>
        (s.GetString(Key) ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();

    public static void Add(ISession s, int id)
    {
        var ds = Get(s); ds.Remove(id); ds.Insert(0, id);
        s.SetString(Key, string.Join(",", ds.Take(8)));
    }
}
