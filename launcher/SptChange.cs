using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;

namespace SPTarkov.Launcher;

/// <summary>
/// Changes the player's SPT to the version the group plays (owner, 27J/27K): down from a newer SPT the official
/// installer put in, or up when the pack moves to a new SPT. Each pair of versions has a file list made ahead of time
/// (tools/build_spt_change.py, folder spt/ of the public repo), so the launcher replaces exactly those files and
/// never scans the folder. The files come from SPT's own release archive and are checked one by one.
/// </summary>
internal static class SptChange
{
    /// <summary>The SPT version the pack plays when the release index doesn't name one.</summary>
    internal const string DefaultTarget = "4.1.6";
    /// <summary>The Tarkov build that SPT version runs on. Moving Pandipak to a new SPT changes these two lines.</summary>
    internal const string GameVersion = "0.16.9.40743";
    /// <summary>The version to pick in the SPT installer, like 4.1.</summary>
    internal static string Line => string.Join('.',DefaultTarget.Split('.')[..2]);

    /// <summary>What to tell a player whose folder has a newer Tarkov than Pandipak plays (owner, 30Q), or null.</summary>
    internal static string? TooNew(string? folder)
    {
        if (string.IsNullOrWhiteSpace(folder)) return null;
        var exe = Path.Combine(folder,"EscapeFromTarkov.exe");
        if (!File.Exists(exe)) return null;
        var game = FileVersionInfo.GetVersionInfo(exe);
        // GameAssembly.dll is only in the new Tarkov (Unity 6); SPT_Runtime is in every SPT, old or new.
        if (game.FilePrivatePart <= Version.Parse(GameVersion).Revision && !File.Exists(Path.Combine(folder,"GameAssembly.dll"))) return null;
        var steps = $"""
            1. Run the SPT installer and choose a new, empty folder.
            2. On its Pre-checks page, under Details > Version, pick {Line}. The installer starts on the newest version.
            3. Choose that new folder here.
            """;
        var launcher = Path.Combine(folder,"SPT_Runtime","SPT.Launcher.exe");
        if (!File.Exists(launcher))
            return $"This is a normal Tarkov folder without SPT.\n\nChoose the folder where you installed SPT {Line}. If you don't have one yet:\n\n{steps}";
        var spt = FileVersionInfo.GetVersionInfo(launcher);
        var name = spt.FileMajorPart > 0 ? $"SPT {spt.FileMajorPart}.{spt.FileMinorPart}" : "a newer SPT";
        return $"This folder has {name}, which runs on the new Tarkov.\nPandipak needs SPT {Line}.\n\n{steps}";
    }
    const string Lists = "https://raw.githubusercontent.com/PandizeLive/spt-pandipak/main/spt/";
    const string Official = "https://github.com/SP-Tushonka/build/releases/download/";
    static readonly HttpClient Web = new(){ Timeout = TimeSpan.FromMinutes(30) };

    internal record Check(string Path, string FileVersion);
    internal record Archive(string Url, long Size, string Sha256);
    internal record Plan(int Schema, string From, string To, int EftBuild, Check Check, Archive Archive,
                         string[] Delete, string[] Dirs, Dictionary<string,string> Extract);

    static string Root => Pandipak.Root;

    /// <summary>The installed SPT version, like 4.1.7, read from the SPT launcher's file version.</summary>
    internal static string? Installed()
    {
        var exe = Path.Combine(Root,"SPT_Runtime","SPT.Launcher.exe");
        if (!File.Exists(exe)) return null;
        var parts = (FileVersionInfo.GetVersionInfo(exe).FileVersion ?? "").Split('.');
        return parts.Length >= 3 ? string.Join('.',parts[..3]) : null;
    }

    /// <summary>The SPT version the latest Pandipak release plays. SPTPP_SPT_TARGET overrides it for maintainer tests.</summary>
    internal static async Task<string> Target()
    {
        if (Environment.GetEnvironmentVariable("SPTPP_SPT_TARGET") is { Length: > 0 } test) return test;
        var index = await Web.GetFromJsonAsync<Pandipak.Index>(Pandipak.Releases+"/latest/download/Pandipak-index.json");
        return index?.Spt is { Length: > 0 } spt ? spt : DefaultTarget;
    }

    /// <summary>The file list from the installed version to the target, or null when they already match.</summary>
    internal static async Task<Plan?> Find(string target)
    {
        var from = Installed() ?? throw new InvalidDataException("SPT is missing from this folder.");
        if (from == target) return null;
        var name = $"spt-{from}-to-{target}.json";
        // SPTPP_SPT_CHANGES points at a local folder of lists for maintainer tests before they are published.
        var local = Environment.GetEnvironmentVariable("SPTPP_SPT_CHANGES");
        Plan? plan;
        if (local is { Length: > 0 }) plan = System.Text.Json.JsonSerializer.Deserialize<Plan>(
            await File.ReadAllTextAsync(Path.Combine(local,name)),new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
        else
        {
            using var reply = await Web.GetAsync(Lists+name);
            if (reply.StatusCode == HttpStatusCode.NotFound)
                throw new InvalidDataException($"This folder has SPT {from}. SPTpp can't change it to SPT {target}. Install SPT {target}.");
            reply.EnsureSuccessStatusCode();
            plan = await reply.Content.ReadFromJsonAsync<Plan>();
        }
        if (plan is null || plan.Schema != 1 || plan.From != from || plan.To != target) throw new InvalidDataException("Invalid SPT change list.");
        if (!plan.Archive.Url.StartsWith(Official,StringComparison.Ordinal)) throw new InvalidDataException("Invalid SPT download location.");
        foreach (var path in plan.Delete.Concat(plan.Dirs).Concat(plan.Extract.Keys)) Inside(path);
        if (!plan.Extract.ContainsKey(plan.Check.Path)) throw new InvalidDataException("Invalid SPT change list.");
        var eft = FileVersionInfo.GetVersionInfo(Path.Combine(Root,"EscapeFromTarkov.exe")).FileVersion ?? "";
        if (!eft.EndsWith("."+plan.EftBuild,StringComparison.Ordinal))
            throw new InvalidDataException($"SPT {target} needs Tarkov build {plan.EftBuild}. This folder has {eft}.");
        return plan;
    }

    // Lists only name SPT's own files: its runtime folder, BepInEx and the loader files beside the game.
    static string Inside(string path)
    {
        var top = path.Split('/')[0];
        bool ok = !path.Contains('\\') && !path.Split('/').Any(p => p is "" or "." or "..")
            && (path.StartsWith("SPT_Runtime/",StringComparison.Ordinal) || path.StartsWith("BepInEx/",StringComparison.Ordinal)
                || (!path.Contains('/') && (top is "winhttp.dll" or "doorstop_config.ini" or ".doorstop_version" || top.StartsWith("LICENSE-",StringComparison.Ordinal))));
        if (!ok) throw new InvalidDataException("Invalid path in the SPT change list: "+path);
        return Path.Combine(Root,path.Replace('/',Path.DirectorySeparatorChar));
    }

    internal static async Task Apply(Plan plan, IProgress<Pandipak.Status> progress)
    {
        var dir = Directory.CreateTempSubdirectory("sptpp-spt-");
        try
        {
            var archive = Path.Combine(dir.FullName,"spt.7z");
            await Pandipak.Download(plan.Archive.Url,plan.Archive.Sha256,archive,new Part(progress,0,0.8));
            progress.Report(new("Unpacking SPT "+plan.To,0.8));
            var staging = Directory.CreateDirectory(Path.Combine(dir.FullName,"files")).FullName;
            var list = Path.Combine(dir.FullName,"files.txt");
            await File.WriteAllLinesAsync(list,plan.Extract.Keys);
            // Windows' own tar (libarchive) reads SPT's 7z archives, BCJ2 included, so nothing else is downloaded.
            var tar = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"tar.exe")){ UseShellExecute=false, CreateNoWindow=true, RedirectStandardError=true };
            foreach (var arg in new[]{"-xf",archive,"-C",staging,"-T",list}) tar.ArgumentList.Add(arg);
            using (var child = Process.Start(tar)!)
            {
                var error = child.StandardError.ReadToEndAsync();
                await child.WaitForExitAsync();
                if (child.ExitCode != 0) throw new InvalidOperationException("Unpacking SPT failed. "+(await error).Trim());
            }
            progress.Report(new("Checking SPT "+plan.To+" files",0.9));
            foreach (var (path,sha) in plan.Extract)
            {
                await using var file = File.OpenRead(Path.Combine(staging,path));
                if (!string.Equals(Convert.ToHexStringLower(await SHA256.HashDataAsync(file)),sha,StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("An SPT file differs from its list: "+path);
            }
            // Files the target version doesn't have go to a dated backup, not the bin.
            var backup = Path.Combine(Root,".msi-player-pack","spt-backup",$"{plan.From}-{DateTime.Now:yyyyMMdd-HHmmss}");
            foreach (var path in plan.Delete)
            {
                var file = Inside(path);
                if (!File.Exists(file)) continue;
                var keep = Path.Combine(backup,path.Replace('/',Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(keep)!);
                File.Move(file,keep,true);
            }
            foreach (var path in plan.Dirs)
                if (Directory.Exists(Inside(path)) && !Directory.EnumerateFileSystemEntries(Inside(path)).Any()) Directory.Delete(Inside(path));
            // The SPT launcher goes in last: until it changes, the folder still reads as the old version, so a change
            // that stops part way shows the button again and simply runs once more.
            progress.Report(new("Replacing SPT files",0.95));
            foreach (var path in plan.Extract.Keys.Where(p => p != plan.Check.Path).Append(plan.Check.Path))
            {
                var target = Inside(path);
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                if (File.Exists(target)) File.SetAttributes(target,FileAttributes.Normal);
                File.Copy(Path.Combine(staging,path),target,true);
            }
            if (Installed() != plan.To) throw new InvalidDataException("SPT still reads as "+Installed()+".");
            progress.Report(new("SPT "+plan.To,1));
        }
        finally { dir.Delete(true); }
    }

    sealed class Part(IProgress<Pandipak.Status> inner, double from, double to) : IProgress<Pandipak.Status>
    {
        public void Report(Pandipak.Status value) => inner.Report(value with { Done = value.Done is { } d ? from + (to - from) * d : null });
    }
}
