namespace Avtobus1.Application.Interfaces;

public interface IRedirectCache
{
    Task<string?> GetLongUrlAsync(string shortCode, CancellationToken ct = default);
    Task SetAsync(string shortCode, string longUrl, CancellationToken ct = default);
    Task RemoveAsync(string shortCode, CancellationToken ct = default);
}
