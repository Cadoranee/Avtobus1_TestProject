using Avtobus1.Application.Interfaces;  
using Avtobus1.Domain.Entities;

namespace Avtobus1.Application.Implementations;

public sealed class ShortLinkService(
    IShortLinkRepository _repository,
    IShortCodeGenerator _generator,
    IRedirectCache _cache)
    : IShortLinkService
{
    private const int MaxAttempts = 5;
    

    public async Task<Result<ShortLink>> CreateAsync(string longUrl, CancellationToken ct = default)
    {
        var urlResult = ValidateUrl(longUrl);
        if (!urlResult.IsSuccess)
            return Result<ShortLink>.Failure(urlResult.Error!);
        
        var url = urlResult.Value!;

        for (var attempt = 0; attempt < MaxAttempts; attempt++)
        {
            var shortCode = _generator.Generate();
            var existing = await _repository.GetByShortCodeAsync(shortCode, ct);
            if (existing != null)
                continue;

            var entity = new ShortLink(url, shortCode);
            
            await _repository.AddAsync(entity, ct);
            
            return Result<ShortLink>.Success(entity);
        }

        return Result<ShortLink>.Failure("Could not generate unique short code. Please try again.");
    }

    public async Task<string?> GetLongUrlAndIncrementClicksAsync(string shortCode, CancellationToken ct = default)
    {
        var cached = await _cache.GetLongUrlAsync(shortCode, ct);
        if (cached != null)
        {
            await _repository.IncrementClickCountByShortCodeAsync(shortCode, ct);
            return cached;
        }
        var link = await _repository.GetByShortCodeAsync(shortCode, ct);
        if (link == null)
            return null;
        await _cache.SetAsync(shortCode, link.LongUrl, ct);
        link.IncrementClickCount();
        await _repository.UpdateAsync(link, ct);
        return link.LongUrl;
    }

    public async Task<IReadOnlyList<ShortLink>> GetAllAsync(CancellationToken ct = default) =>
        await _repository.GetAllAsync(ct);
    

    public async Task<Result> UpdateLongUrlAsync(Guid id, string longUrl, CancellationToken ct = default)
    {
        var urlResult = ValidateUrl(longUrl);
        
        if (!urlResult.IsSuccess)
            return Result.Failure(urlResult.Error!);
        
        var url = urlResult.Value!;
        
        var link = await _repository.GetByIdAsync(id, ct);
        if (link == null)
            return Result.Failure("Link not found.");
        
        link.UpdateLongUrl(url);
        await _repository.UpdateAsync(link, ct);
        await _cache.SetAsync(link.ShortCode, url, ct);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var link = await _repository.GetByIdAsync(id, ct);
        if (link == null)
            return Result.Failure("Link not found.");
        await _repository.DeleteAsync(id, ct);
        await _cache.RemoveAsync(link.ShortCode, ct);
        return Result.Success();
    }
    
    private static Result<string> ValidateUrl(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return Result<string>.Failure("URL is required.");
        
        var url = input.Trim();
        
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || !uri.IsWellFormedOriginalString())
            return Result<string>.Failure("Invalid URL format.");
        
        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            return Result<string>.Failure("Only HTTP and HTTPS URLs are allowed.");
        
        return Result<string>.Success(url);
    }
}
