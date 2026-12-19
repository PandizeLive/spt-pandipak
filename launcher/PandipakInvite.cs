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
}
