using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace BazarMissionario.Admin.Infrastructure;

public static class SessionExtensions
{
    public static void SetJson<T>(this ISession session, string key, T value)
    {
        session.SetString(key, JsonSerializer.Serialize(value));
    }

    public static T? GetJson<T>(this ISession session, string key)
    {
        var str = session.GetString(key);
        if (string.IsNullOrWhiteSpace(str))
        {
            return default;
        }

        return JsonSerializer.Deserialize<T>(str);
    }
}
