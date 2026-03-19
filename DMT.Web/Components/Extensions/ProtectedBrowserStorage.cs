using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Security.Cryptography;

namespace DMT.Web.Components.Extensions;

public static class ProtectedBrowserStorageExtensions
{
    public static async Task<T?> SafeGetAsync<T>(this ProtectedBrowserStorage storage, string key, T? fallback = default)
    {
        try
        {
            var result = await storage.GetAsync<T>(key);
            return result.Success ? result.Value : fallback;
        }
        catch (CryptographicException)
        {
            await storage.DeleteAsync(key);
            return fallback;
        }
    }
}
