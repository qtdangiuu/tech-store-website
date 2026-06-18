using System.Text.Json;

namespace WebsiteBanHang.Extensions
{
    public static class SessionExtensions
    {
        // Lưu object vào Session dưới dạng JSON
        public static void SetObjectAsJson(
            this ISession session,
            string key,
            object value)
        {
            session.SetString(
                key,
                JsonSerializer.Serialize(value));
        }

        // Lấy object từ Session
        public static T? GetObjectFromJson<T>(
            this ISession session,
            string key)
        {
            var value = session.GetString(key);

            return value == null
                ? default
                : JsonSerializer.Deserialize<T>(value);
        }
    }
}