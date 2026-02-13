using Avtobus1.Application.Interfaces;
using Avtobus1.Domain.Entities;
using Avtobus1.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Avtobus1.Infrastructure.Repositories;

public sealed class ShortLinkRepository(AppDbContext _dbContext) : IShortLinkRepository
{
    public async Task<ShortLink> AddAsync(ShortLink entity, CancellationToken ct = default)
    {
        await _dbContext.ShortLinks.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);
        return entity;
    }
    
    public async Task UpdateAsync(ShortLink entity, CancellationToken ct = default)
    {
        _dbContext.ShortLinks.Update(entity);
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<ShortLink?> GetByShortCodeAsync(string shortCode, CancellationToken ct = default) =>
        await _dbContext.ShortLinks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ShortCode == shortCode, ct);
    

    public async Task<ShortLink?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _dbContext.ShortLinks
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    

    public async Task<IReadOnlyList<ShortLink>> GetAllAsync(CancellationToken ct = default) =>
        await _dbContext.ShortLinks
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);

    public async Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        await _dbContext.ShortLinks
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync(ct);

    public async Task IncrementClickCountByShortCodeAsync(string shortCode, CancellationToken ct = default) =>
        await _dbContext.ShortLinks
            .Where(x => x.ShortCode == shortCode)
            .ExecuteUpdateAsync(s => 
                s.SetProperty(x => x.ClickCount, x => x.ClickCount + 1), ct);
}
