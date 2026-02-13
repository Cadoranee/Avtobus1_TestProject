using System.Text;
using Avtobus1.Application.Interfaces;
using Microsoft.Extensions.Caching.Distributed;

namespace Avtobus1.Infrastructure.Cache;

public sealed class RedirectCache(IDistributedCache cache) : IRedirectCache
{
    private const string KeyPrefix = "shortlink:";
    private static readonly DistributedCacheEntryOptions EntryOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(7)
    };

    private static string Key(string shortCode) => KeyPrefix + shortCode;

    public async Task<string?> GetLongUrlAsync(string shortCode, CancellationToken ct = default)
    {
        var bytes = await cache.GetAsync(Key(shortCode), ct);
        return bytes == null ? null : Encoding.UTF8.GetString(bytes);
    }

    public Task SetAsync(string shortCode, string longUrl, CancellationToken ct = default) =>
        cache.SetAsync(Key(shortCode), Encoding.UTF8.GetBytes(longUrl), EntryOptions, ct);

    public Task RemoveAsync(string shortCode, CancellationToken ct = default) =>
        cache.RemoveAsync(Key(shortCode), ct);
}
