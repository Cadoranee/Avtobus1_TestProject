using Avtobus1.Application.DTO;
using Avtobus1.Application.Interfaces;

namespace Avtobus1.Web.MinimalAPIs;

public static class ShortLinkEndpoints
{
    public static void MapShortLinkEndpoints(this WebApplication app)
    {
        app.MapPost("/api/shorten", async (CreateShortLinkRequest request, IShortLinkService service, HttpContext ctx, CancellationToken ct) =>
        {
            var result = await service.CreateAsync(request.Url ?? "", ct);
            if (!result.IsSuccess)
                return Results.BadRequest(new { error = result.Error });
            var baseUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}";
            return Results.Created($"{baseUrl}/api/links/{result.Value!.Id}", new CreateShortLinkResponse(
                result.Value.LongUrl,
                $"{baseUrl}/r/{result.Value.ShortCode}",
                result.Value.ShortCode,
                result.Value.CreatedAt
            ));
        }).WithName("CreateShortLink");

        app.MapGet("/api/links", async (IShortLinkService service, HttpContext ctx, CancellationToken ct) =>
        {
            var list = await service.GetAllAsync(ct);
            var baseUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}";
            var dtos = list.Select(x => new ShortLinkItemDto(
                x.Id,
                x.LongUrl,
                $"{baseUrl}/r/{x.ShortCode}",
                x.ShortCode,
                x.CreatedAt,
                x.ClickCount
            )).ToList();
            return Results.Ok(dtos);
        }).WithName("GetAllLinks");

        app.MapPut("/api/links/{id:guid}", async (Guid id, UpdateShortLinkRequest request, IShortLinkService service, CancellationToken ct) =>
        {
            var result = await service.UpdateLongUrlAsync(id, request.Url ?? "", ct);
            if (!result.IsSuccess)
                return Results.BadRequest(new { error = result.Error });
            return Results.NoContent();
        }).WithName("UpdateLink");

        app.MapDelete("/api/links/{id:guid}", async (Guid id, IShortLinkService service, CancellationToken ct) =>
        {
            var result = await service.DeleteAsync(id, ct);
            if (!result.IsSuccess)
                return Results.NotFound(new { error = result.Error });
            return Results.NoContent();
        }).WithName("DeleteLink");

        app.MapGet("/r/{shortCode}", async (string shortCode, IShortLinkService service, CancellationToken ct) =>
        {
            var longUrl = await service.GetLongUrlAndIncrementClicksAsync(shortCode, ct);
            if (longUrl == null)
                return Results.NotFound();
            return Results.Redirect(longUrl, permanent: false);
        }).WithName("RedirectByShortCode");
    }
}
