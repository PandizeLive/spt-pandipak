using System.Text.Json.Serialization;
using SPTarkov.Core.Helpers;
using SPTarkov.Launcher.Helpers;

namespace SPTarkov.Launcher;

/// <summary>Profile colours. The stock launcher seeds the profile icon's colour from the username. A Pandipak server (Field
/// Perks) lets each player choose one instead; it is used for the icon here and for the player's lines on the shared perk
/// tree in game. A server without Field Perks answers nothing and every profile keeps its seeded colour.</summary>
internal static class PandipakColors
{
    internal record ColorsReply([property: JsonPropertyName("ok")] bool Ok, [property: JsonPropertyName("colors")] Dictionary<string, string>? Colors);
    internal record ColorReply([property: JsonPropertyName("ok")] bool Ok, [property: JsonPropertyName("color")] string? Color,
        [property: JsonPropertyName("chosen")] string? Chosen, [property: JsonPropertyName("seeded")] string? Seeded, [property: JsonPropertyName("error")] string? Error);
    internal record ColorRequest([property: JsonPropertyName("username")] string Username, [property: JsonPropertyName("color")] string? Color,
        [property: JsonPropertyName("set")] bool Set);

    static readonly Dictionary<string, string> Known = new(StringComparer.OrdinalIgnoreCase);
    static Task? _loading;
    internal static event Action? Changed;

    internal static string Get(string username) =>
        Known.TryGetValue(username ?? "", out var c) && IsColor(c) ? c : ModPageVisual.GetColor(username ?? "");

    internal static bool IsColor(string? c) => c is { Length: 7 } && c[0] == '#' && c.Skip(1).All(Uri.IsHexDigit);

    /// <summary>Asks the server once per launcher start (again after a change); failures leave the seeded colours.</summary>
    internal static Task Load(HttpHelper http, bool again = false)
    {
        if (again) _loading = null;
        return _loading ??= LoadNow(http);
    }

    static async Task LoadNow(HttpHelper http)
    {
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            var reply = await http.GameServerGet<ColorsReply>("/fieldperks/colors", cts.Token);
            if (reply?.Colors == null) return;
            Known.Clear();
            foreach (var kv in reply.Colors) if (IsColor(kv.Value)) Known[kv.Key] = kv.Value;
            Changed?.Invoke();
        }
        catch { /* not a Pandipak server, or offline: seeded colours */ }
    }

    /// <summary>Saves a colour ("#RRGGBB"), or null to go back to the seeded one. Returns an error text, or null when saved.</summary>
    internal static async Task<string?> Set(HttpHelper http, string username, string? color)
    {
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            var reply = await http.GameServerPut<ColorReply>("/fieldperks/color", new ColorRequest(username, color ?? "", true), cts.Token);
            if (reply is not { Ok: true }) return reply?.Error ?? "The server didn't save the colour.";
            if (IsColor(reply.Color)) Known[username] = reply.Color!; else Known.Remove(username);
            Changed?.Invoke();
            return null;
        }
        catch (Exception e) { return "The server didn't answer: " + e.Message; }
    }
}
