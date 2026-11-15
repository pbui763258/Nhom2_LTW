using System.Text.Json;
using Microsoft.AspNetCore.Http; // Bắt buộc cho ISession

namespace ChronoWatch.Services
{
    public static class GioHang
    {
        private const string Key = "gio";

        public static Dictionary<int, int> Get(ISession s) =>
            JsonSerializer.Deserialize<Dictionary<int, int>>(s.GetString(Key) ?? "{}") ?? new Dictionary<int, int>();

        public static void Save(ISession s, Dictionary<int, int> g) =>
            s.SetString(Key, JsonSerializer.Serialize(g));

        public static int Count(ISession s) => Get(s).Values.Sum();

        public static void Clear(ISession s) => s.Remove(Key);
    }
}