using Avtobus1.Domain;
using Avtobus1.Domain.Entities;

namespace Avtobus1.Application.Interfaces;

public interface IShortLinkService
{
    Task<Result<ShortLink>> CreateAsync(string longUrl, CancellationToken ct = default);
    Task<string?> GetLongUrlAndIncrementClicksAsync(string shortCode, CancellationToken ct = default);
    Task<IReadOnlyList<ShortLink>> GetAllAsync(CancellationToken ct = default);
    Task<Result> UpdateLongUrlAsync(Guid id, string longUrl, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid id, CancellationToken ct = default);
}
