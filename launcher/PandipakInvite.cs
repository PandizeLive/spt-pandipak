using System.Text;
using System.Text.Json;

namespace SPTarkov.Launcher;

/// <summary>
/// An invite code from the host (27N): one string a friend pastes once, holding the server's name, its main address,
/// a fallback address and the server key. Nothing about the server lives in the public repository.
/// Format: "PPK1." + base64url of {"n":name,"m":main,"f":fallback,"k":key}.
/// </summary>
internal static class PandipakInvite
{
    internal const string Prefix = "PPK1.";
    internal record Invite(string Name, string Main, string Fallback, string Key);

    internal static Invite? Parse(string? code)
    {
        try
        {
            code = code?.Trim();
            if (code is null || !code.StartsWith(Prefix,StringComparison.Ordinal)) return null;
            var body = code[Prefix.Length..].Replace('-','+').Replace('_','/');
            body = body.PadRight(body.Length + (4 - body.Length % 4) % 4,'=');
            using var json = JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(body)));
            string Get(string name) => json.RootElement.TryGetProperty(name,out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()!.Trim() : "";
            var invite = new Invite(Get("n"),Clean(Get("m")),Clean(Get("f")),Get("k"));
            return invite.Name.Length > 0 && invite.Main.Length > 0 ? invite : null;
        }
        catch (Exception) { return null; }
    }

    internal static string Clean(string address) => address.Replace("https://","").Trim().TrimEnd('/');

    // A bare domain (27S): the host keeps tarkov1.<domain> on the home address and tarkov2.<domain> on Tailscale.
    internal const string MainPrefix = "tarkov1.", FallbackPrefix = "tarkov2.";
    internal const int Port = 6969;

    /// <summary>
    /// Turns what a friend typed into the saved server: a domain gets both addresses, an address stays as typed,
    /// and an old PPK1. invite code in either field still fills everything in.
    /// </summary>
    internal static void Expand(SPTarkov.Core.Configuration.Server server)
    {
        var invite = Parse(server.IpAddress) ?? Parse(server.Key);
        if (invite is not null)
        {
            if (string.IsNullOrWhiteSpace(server.Name)) server.Name = invite.Name;
            server.IpAddress = invite.Main;
            server.FallbackAddress = invite.Fallback;
            server.Key = invite.Key;
            return;
        }
        var address = Clean(server.IpAddress ?? "").ToLowerInvariant();
        if (IsDomain(address))
        {
            if (string.IsNullOrWhiteSpace(server.Name)) server.Name = Title(address);
            server.IpAddress = $"{MainPrefix}{address}:{Port}";
            if (string.IsNullOrWhiteSpace(server.FallbackAddress)) server.FallbackAddress = $"{FallbackPrefix}{address}:{Port}";
        }
        else
        {
            server.IpAddress = address;
            if (string.IsNullOrWhiteSpace(server.Name)) server.Name = "My server";
        }
        server.Key = (server.Key ?? "").Trim();
    }

    static bool IsDomain(string address) =>
        address.Contains('.') && !address.Contains(':') && !address.Contains('/') && !System.Net.IPAddress.TryParse(address, out _)
        && !address.StartsWith(MainPrefix) && !address.StartsWith(FallbackPrefix) && address != "localhost";

    // "example.com" shows as "Example" on the server card.
    static string Title(string domain)
    {
        var first = domain.Split('.')[0];
        return first.Length == 0 ? domain : char.ToUpperInvariant(first[0]) + first[1..];
    }
}
