using System.IO.Compression;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace SPTarkov.Launcher;

/// <summary>
/// Joining with an invite code (27T). The code (like RustyOtter#4821) is looked up online, which gives the server's
/// main and fallback addresses; the server then checks the code again and hands back this friend's own long key.
/// The lookup address lives in launcher-release.json ("invite"), so nothing about the server is in this repository.
/// </summary>
internal static class PandipakJoin
{
    internal record Joined(string Main, string Fallback, string Key);
    record Lookup(string? main, string? fallback);
    record Redeemed(bool ok, string? key);

    static readonly HttpClient Web = new(new HttpClientHandler { ServerCertificateCustomValidationCallback = (_, _, _, _) => true })
        { Timeout = TimeSpan.FromSeconds(10) };

    static async Task<string?> LookupUrl()
    {
        var test = Environment.GetEnvironmentVariable("SPTPP_INVITE_URL");   // tests only
        if (!string.IsNullOrWhiteSpace(test)) return test;
        try
        {
            using var doc = JsonDocument.Parse(await Web.GetStringAsync("https://raw.githubusercontent.com/PandizeLive/spt-pandipak/main/launcher-release.json"));
            return doc.RootElement.TryGetProperty("invite", out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
        }
        catch (Exception) { return null; }
    }

    /// <summary>Null when the code doesn't work, for whatever reason (unknown, used up, expired, offline).</summary>
    internal static async Task<Joined?> Redeem(string code)
    {
        code = code.Trim();
        if (code.Length == 0) return null;
        var url = await LookupUrl();
        if (url is null) return null;
        Lookup? found;
        try
        {
            using var answer = await Web.PostAsync(url, new StringContent(JsonSerializer.Serialize(new { code }), Encoding.UTF8, "application/json"));
            if (!answer.IsSuccessStatusCode) return null;
            found = await answer.Content.ReadFromJsonAsync<Lookup>();
        }
        catch (Exception) { return null; }
        if (string.IsNullOrWhiteSpace(found?.main)) return null;
        var main = PandipakInvite.Clean(found.main);
        var fallback = PandipakInvite.Clean(found.fallback ?? "");
        foreach (var address in new[] { main, fallback })
        {
            if (address.Length == 0) continue;
            try
            {
                using var body = new MemoryStream();
                using (var z = new ZLibStream(body, CompressionLevel.Optimal, true))
                    z.Write(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { code })));
                using var answer = await Web.PutAsync($"https://{address}/pandipak/invite/redeem", new ByteArrayContent(body.ToArray()));
                var raw = await answer.Content.ReadAsByteArrayAsync();
                string text;
                try { using var inflate = new ZLibStream(new MemoryStream(raw), CompressionMode.Decompress); using var r = new StreamReader(inflate); text = r.ReadToEnd(); }
                catch (Exception) { text = Encoding.UTF8.GetString(raw); }
                var redeemed = JsonSerializer.Deserialize<Redeemed>(text);
                // The server answered: a refusal means the code is no good, so don't spend it on the other address.
                return redeemed is { ok: true, key.Length: > 0 } ? new Joined(main, fallback, redeemed.key!) : null;
            }
            catch (Exception) { /* this address didn't answer: try the fallback */ }
        }
        return null;
    }
}
