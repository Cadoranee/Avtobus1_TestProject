namespace Avtobus1.Application.DTO;

public record ShortLinkItemDto(Guid Id, string LongUrl, string ShortUrl, string ShortCode, DateTime CreatedAt, int ClickCount);
