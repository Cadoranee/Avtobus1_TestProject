namespace Avtobus1.Application.DTO;

public record CreateShortLinkResponse(string LongUrl, string ShortUrl, string ShortCode, DateTime CreatedAt);
