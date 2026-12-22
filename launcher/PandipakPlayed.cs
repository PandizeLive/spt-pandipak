using System.Globalization;
using System.Text.Json;

namespace SPTarkov.Launcher;

/// <summary>
/// What each player last played, so the changelog can highlight what is new to them. "Played" is starting the game from
/// here, not updating. One record per profile, kept next to the launcher's own settings.
/// </summary>
internal static class PandipakPlayed
{
    /// <summary>Version is the pack that ran. Day is the changelog entry it belongs to, Lines what that entry said then:
    /// an entry covers a whole day, so it can still grow after someone played.</summary>
    internal record Record(string Version, string Day, string[] Lines, DateTime At);
    record Saved(Dictionary<string,Record> Profiles, string[] Opened);

    internal static event Action? Changed;
    static readonly string Store = Path.Combine(Environment.CurrentDirectory,"user","Launcher","PandipakPlayed.json");
    static Saved saved = Read();
    // Kept while the game runs, so someone reading during the loading screen still sees the highlights.
    static Dictionary<string,Record> shown = new(saved.Profiles);

    static Saved Read()
    {
        try
        {
            if (File.Exists(Store) && JsonSerializer.Deserialize<Saved>(File.ReadAllText(Store)) is { Profiles: not null, Opened: not null } old) return old;
        }
        catch (Exception) { /* unreadable: start over */ }
        return new(new(),[]);
    }

    static void Write()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Store)!);
            File.WriteAllText(Store+".tmp",JsonSerializer.Serialize(saved));
            File.Move(Store+".tmp",Store,true);
        }
        catch (Exception) { /* only highlights depend on it; never stop the game over it */ }
    }

    /// <summary>The record for this profile. A profile without one uses the last one played on this PC.</summary>
    internal static Record? Last(string? profile, List<PandipakChangelog.Entry> entries) =>
        profile is not null && shown.TryGetValue(profile,out var own) ? own
        : shown.Count > 0 ? shown.Values.MaxBy(r => r.At) : Guess(entries);

    // Before the first record: the game rewrites its mod log every time it runs, so the log's date is the last time
    // someone played. A PC that never ran the game has no log, and nothing is highlighted for a new player.
    static Record? Guess(List<PandipakChangelog.Entry> entries)
    {
        var log = new FileInfo(Path.Combine(Pandipak.Root,"BepInEx","LogOutput.log"));
        if (!log.Exists) return null;
        if (!Pandipak.Managed && Pandipak.Installed is { } tag && File.Exists(Pandipak.Receipt) && log.LastWriteTime > File.GetLastWriteTime(Pandipak.Receipt))
            return Make(tag,entries,log.LastWriteTime);
        // A session that ran past midnight belongs to the evening before.
        var day = log.LastWriteTime.AddHours(-6).ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);
        var entry = entries.Find(e => string.CompareOrdinal(e.Day,day) <= 0);
        return entry is null ? null : new(entry.Version,entry.Day,[.. entry.Lines],log.LastWriteTime);
    }

    static Record? Make(string tag, List<PandipakChangelog.Entry> entries, DateTime at)
    {
        static Version? Number(string text) => text.StartsWith('v') && Version.TryParse(text[1..],out var v) ? v : null;
        if (Number(tag) is not { } played) return null;
        // The day it belongs to is the oldest entry that is at least this version.
        var i = entries.FindLastIndex(e => Number(e.Version) >= played);
        var current = i < 0 || Number(entries[i].Version) == played;
        // Playing the newest pack also covers launcher-only days above it.
        if (i < 0 || (current && entries.Take(i).All(e => Number(e.Version) is null))) i = 0;
        if (entries.Count == 0) return null;
        // An older version from the middle of a day: which lines came later is unknown, so all of that day counts as new.
        return new(tag,entries[i].Day,current ? [.. entries[i].Lines] : [],at);
    }

    internal static bool IsNew(Record? last, PandipakChangelog.Entry entry, string line) => last is not null
        && (string.CompareOrdinal(entry.Day,last.Day) is var order && order > 0 || order == 0 && !last.Lines.Contains(line));

    static IEnumerable<string> NewLines(string? profile)
    {
        if (PandipakChangelog.Entries is not { } entries) return [];
        var last = Last(profile,entries);
        return entries.SelectMany(e => e.Lines.Where(l => IsNew(last,e,l)));
    }

    /// <summary>Something is new to this player and they haven't opened the changelog since it came.</summary>
    internal static bool Unread(string? profile) => NewLines(profile).Except(saved.Opened).Any();

    internal static void Opened(string? profile)
    {
        var lines = NewLines(profile).ToArray();
        if (!lines.Except(saved.Opened).Any()) return;
        saved = saved with { Opened = lines };
        Write();
        Changed?.Invoke();
    }

    /// <summary>The game was started: remember it now, and show it once the game closes (or the launcher restarts).</summary>
    internal static void Started(string? profile)
    {
        if (profile is null || Pandipak.Installed is not { } tag || PandipakChangelog.Entries is not { } entries
            || Make(tag,entries,DateTime.Now) is not { } now) return;
        if (Last(profile,entries) is { } before && before.Day == now.Day) now = now with { Lines = [.. now.Lines.Union(before.Lines)] };
        saved.Profiles[profile] = now;
        Write();
    }

    internal static void Closed()
    {
        shown = new(saved.Profiles);
        Changed?.Invoke();
    }
}
