using Avtobus1.Domain;
using Avtobus1.Domain.Entities;

namespace Avtobus1.Application.Interfaces;

public interface IShortLinkRepository
{
    Task<ShortLink> AddAsync(ShortLink entity, CancellationToken ct = default);
    Task<ShortLink?> GetByShortCodeAsync(string shortCode, CancellationToken ct = default);
    Task<ShortLink?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<ShortLink>> GetAllAsync(CancellationToken ct = default);
    Task UpdateAsync(ShortLink entity, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task IncrementClickCountByShortCodeAsync(string shortCode, CancellationToken ct = default);
}
