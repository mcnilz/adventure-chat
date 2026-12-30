using System.Security.Cryptography;
using System.Text.Json;
using AdventureChat.Server.Models;
using Microsoft.AspNetCore.DataProtection;

namespace AdventureChat.Server.Services;

internal static class SoloSaveProtection
{
    private const string Cookie = "AdventureChat.SoloProfile";
    // Leave space for the JoinRoom request envelope below SignalR's 32 KiB message limit.
    private const int MaxTokenLength = 24 * 1024;

    public static void UseSoloProfiles(this WebApplication app, IReadOnlyList<WorldPackage> worlds)
    {
        app.Use(async (context, next) =>
        {
            if (context.Request.Path == "/hub/room/negotiate" && worlds.Any(w => w.PlayMode is "solo" or "shared"))
            {
                var profile = Profile(context) ?? Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
                context.Response.Cookies.Append(Cookie, profile, new CookieOptions
                {
                    HttpOnly = true, Secure = context.Request.IsHttps, SameSite = SameSiteMode.Strict,
                    Path = "/hub/room", MaxAge = TimeSpan.FromDays(365)
                });
            }
            await next();
        });
    }

    private static string? Profile(HttpContext? context) =>
        context?.Request.Cookies[Cookie] is { Length: 64 } id && id.All(char.IsAsciiHexDigit) ? id : null;

    public static SoloSaveResultDto Protect(IDataProtectionProvider provider, HttpContext? context, SoloCheckpoint save)
    {
        if (Profile(context) is not { } profile)
            return new(null, "Zum Speichern bitte Cookies erlauben und erneut beitreten.");
        try
        {
            var token = provider.CreateProtector("AdventureChat.SoloSave.v1", profile).Protect(JsonSerializer.Serialize(save));
            return token.Length <= MaxTokenLength ? new(token, null) : new(null, "Der Spielstand ist zu groß.");
        }
        catch (CryptographicException)
        {
            return new(null, "Der Server konnte den Spielstand nicht schützen.");
        }
    }

    public static SoloCheckpoint? Read(IDataProtectionProvider provider, HttpContext? context, string token)
    {
        if (token.Length is 0 or > MaxTokenLength || Profile(context) is not { } profile) return null;
        try
        {
            var json = provider.CreateProtector("AdventureChat.SoloSave.v1", profile).Unprotect(token);
            return JsonSerializer.Deserialize<SoloCheckpoint>(json);
        }
        catch (Exception ex) when (ex is CryptographicException or JsonException or FormatException)
        {
            return null;
        }
    }
}
