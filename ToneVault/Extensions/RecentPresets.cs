namespace ToneVault.Extensions;

internal static class RecentPresets
{
    private const string CookieName = "ToneVault.Recent";
    private const int Limit = 4;

    public static int[] Read(HttpRequest request) =>
        (request.Cookies[CookieName] ?? "").Split('.')
            .Select(value => int.TryParse(value, out var id) ? id : 0)
            .Where(id => id > 0).Distinct().Take(Limit).ToArray();

    public static void Record(HttpContext context, int id)
    {
        var ids = Read(context.Request).Prepend(id).Distinct().Take(Limit);
        context.Response.Cookies.Append(CookieName, string.Join(".", ids), new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Secure = context.Request.IsHttps,
            Path = context.Request.PathBase.HasValue ? context.Request.PathBase.Value : "/",
            MaxAge = TimeSpan.FromDays(30)
        });
    }
}
