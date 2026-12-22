using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace SPTarkov.Launcher;

/// <summary>
/// Every Pandipak update in player words, newest first (owner, 30F/30G). The text is CHANGELOG.md in the public repo, so a
/// new entry needs no launcher update. Its lines: "# v1.6.2 | Name | 2026-12-22", "## New|Balance|Bug Fixes",
/// "### Subcategory" and "- text" with **bold** and *italic*. Anything else is ignored.
/// </summary>
internal static class PandipakChangelog
{
    const string Source = "https://raw.githubusercontent.com/PandizeLive/spt-pandipak/main/CHANGELOG.md";
    static readonly HttpClient Web = new(){ Timeout = TimeSpan.FromSeconds(20) };

    /// <summary>Day is the date as written (yyyy-MM-dd), Lines a short hash of every "- text" line, in order.</summary>
    internal record Entry(string Version, string Name, string Day, string Date, string[] Lines, string Html);

    /// <summary>The last copy that loaded.</summary>
    internal static List<Entry>? Entries { get; private set; }

    internal static async Task<List<Entry>> Load()
    {
        // SPTPP_CHANGELOG points at a local file for maintainer tests before it is published.
        var local = Environment.GetEnvironmentVariable("SPTPP_CHANGELOG");
        var entries = Parse(local is { Length: > 0 } ? await File.ReadAllTextAsync(local) : await Web.GetStringAsync(Source));
        return Entries = entries.Count > 0 ? entries : throw new InvalidDataException("The changelog is empty.");
    }

    internal static List<Entry> Parse(string text)
    {
        var entries = new List<Entry>();
        string[]? head = null;
        var html = new StringBuilder();
        var lines = new List<string>();
        var list = false;
        void EndList() { if (list) html.Append("</ul>"); list = false; }
        void EndEntry()
        {
            EndList();
            if (head is not null)
                entries.Add(new(head[0], head.ElementAtOrDefault(1) ?? "", head.ElementAtOrDefault(2) ?? "",
                    DateTime.TryParseExact(head.ElementAtOrDefault(2), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day)
                        ? day.ToString("MMMM d, yyyy", CultureInfo.InvariantCulture) : "", [.. lines], html.ToString()));
            html.Clear();
            lines.Clear();
        }
        foreach (var line in text.Split('\n').Select(l => l.Trim()))
        {
            if (line.StartsWith("# ")) { EndEntry(); head = line[2..].Split('|', StringSplitOptions.TrimEntries); }
            else if (head is null) continue;
            else if (line.StartsWith("## "))
            {
                EndList();
                var (css, symbol) = line[3..] switch { "New" => ("new", "✚"), "Balance" => ("balance", "⚖"), _ => ("fixes", "✔") };
                html.Append($"<h3 class=\"pp-{css}\"><span aria-hidden=\"true\">{symbol}</span>{Inline(line[3..])}</h3>");
            }
            else if (line.StartsWith("### ")) { EndList(); html.Append($"<h4>{Inline(line[4..])}</h4>"); }
            else if (line.StartsWith("- "))
            {
                if (!list) html.Append("<ul>");
                list = true;
                lines.Add(Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(line)))[..10]);
                html.Append($"<li data-line=\"{lines[^1]}\">{Inline(line[2..])}</li>");
            }
        }
        EndEntry();
        return entries;
    }

    /// <summary>The entry with the lines that are new to this player marked.</summary>
    internal static string Html(Entry entry, Func<string,bool> isNew) => Regex.Replace(entry.Html, "<li data-line=\"(.+?)\">",
        m => isNew(m.Groups[1].Value) ? "<li class=\"pp-fresh\">" : "<li>");

    // Encoded first, so the file can only ever add bold and italic.
    static string Inline(string text) => Regex.Replace(Regex.Replace(WebUtility.HtmlEncode(text),
        @"\*\*(.+?)\*\*", "<b>$1</b>"), @"\*(.+?)\*", "<i>$1</i>");
}
