namespace Avtobus1.Domain.Entities;

public class ShortLink
{
    public Guid Id { get; private set; }
    public string LongUrl { get; private set; } = string.Empty;
    public string ShortCode { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public int ClickCount { get; private set; }

    private ShortLink() { }

    public ShortLink(string longUrl, string shortCode)
    {
        Id = Guid.NewGuid();
        LongUrl = longUrl;
        ShortCode = shortCode;
        CreatedAt = DateTime.UtcNow;
        ClickCount = 0;
    }

    public void UpdateLongUrl(string longUrl)
    {
        LongUrl = longUrl;
    }

    public void IncrementClickCount()
    {
        ClickCount++;
    }
}
