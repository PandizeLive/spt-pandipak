using System.Diagnostics;
using System.IO.Compression;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SPTarkov.Launcher;

internal static class Pandipak
{
    internal const string Releases = "https://github.com/PandizeLive/spt-pandipak/releases";
    internal static string Root => Directory.GetParent(Environment.CurrentDirectory)!.FullName;
    internal static string Receipt => Path.Combine(Root, ".msi-player-pack", "installed.json");
    internal static bool Managed => File.Exists(Path.Combine(Root,"HeadlessConfig.json"))
        || Directory.Exists(Path.Combine(Root,"MSI-RaidHost"))
        || File.Exists(Path.Combine(Root,"BepInEx/plugins/Fika/Fika.Headless.dll"));
    internal record Release(string Tag, string[] Steps);
    // Spt: the SPT version the latest release plays (27J). Older indexes leave it out, which means SptChange.DefaultTarget.
    internal record Index(string Latest, Release[] Releases, string? Spt = null);
    internal record Step(string Tag, string Target, string Hash);
    internal record Plan(string Version, List<Step> Steps);
    internal record BaseKit(string Url, string Sha256, string Receipt);
    /// <summary>One line of progress. Done is 0..1 for the bar, or null when the length is unknown.</summary>
    internal record Status(string Text, double? Done = null);
    /// <summary>The pack version in this folder, known after Check. A host-managed folder counts as the latest.</summary>
    internal static string? Installed { get; private set; }
    static readonly HttpClient Web = new(){ Timeout = TimeSpan.FromMinutes(30) };

    [DllImport("user32.dll", CharSet=CharSet.Unicode)]
    static extern int MessageBoxW(IntPtr window, string text, string title, uint type);

    internal static bool SelectInstallation(string[] args)
    {
        try { return ChooseGame(args); }
        catch (Exception error)
        {
            MessageBoxW(IntPtr.Zero,error.Message,"SPTpp Launcher",0x10);
            return false;
        }
    }

    static bool ChooseGame(string[] args)
    {
        // SPTPP_INSTALLATION replaces the remembered game folder's file for maintainer tests.
        var saved = Environment.GetEnvironmentVariable("SPTPP_INSTALLATION") is { Length: > 0 } test ? test
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"SPTpp","installation.txt");
        static bool Valid(string? folder) => !string.IsNullOrWhiteSpace(folder)
            && File.Exists(Path.Combine(folder,"EscapeFromTarkov.exe"))
            && FileVersionInfo.GetVersionInfo(Path.Combine(folder,"EscapeFromTarkov.exe")).FileVersion == SptChange.GameVersion
            // Any SPT version is accepted here: the panel changes it to the group's version (27J).
            && File.Exists(Path.Combine(folder,"SPT_Runtime","SPT.Launcher.exe"));
        var candidates = new[] {
            args.Length == 2 && args[0] == "--game" ? args[1] : null,
            AppContext.BaseDirectory, Directory.GetParent(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory))?.FullName,
            File.Exists(saved) ? File.ReadAllText(saved).Trim() : null
        };
        var game = candidates.FirstOrDefault(Valid);
        bool picked = false;
        if (game is null && candidates.Select(SptChange.TooNew).FirstOrDefault(text => text is not null) is { } tooNew)
            MessageBoxW(IntPtr.Zero,tooNew,"SPTpp Launcher",0x30);
        while (!Valid(game))
        {
            const string picker = """
                Add-Type -AssemblyName System.Windows.Forms
                $answer = [Windows.Forms.MessageBox]::Show("Do you already have SPT installed?`n`nYes: choose its game folder.`nNo: open the official SPT installer and install it using your own Tarkov copy. In the installer, pick version {SPT} under Details > Version, not the newest one.", 'SPTpp Launcher', 'YesNoCancel')
                if ($answer -eq 'Cancel') { exit }
                if ($answer -eq 'No') { [Console]::Write(':INSTALL:'); exit }
                $d = New-Object Windows.Forms.FolderBrowserDialog
                $d.Description = 'SPTpp Launcher: select your SPT game folder containing EscapeFromTarkov.exe. Install SPT first if needed.'
                $d.ShowNewFolderButton = $false
                if ($d.ShowDialog() -eq 'OK') { [Console]::OutputEncoding = [Text.UTF8Encoding]::new($false); [Console]::Write($d.SelectedPath) }
                """;
            var psi = new ProcessStartInfo("powershell.exe"){ UseShellExecute=false, CreateNoWindow=true, RedirectStandardOutput=true, StandardOutputEncoding=Encoding.UTF8 };
            foreach (var arg in new[]{"-NoProfile","-STA","-EncodedCommand",Convert.ToBase64String(Encoding.Unicode.GetBytes(picker.Replace("{SPT}",SptChange.Line)))}) psi.ArgumentList.Add(arg);
            using var process = Process.Start(psi)!;
            game = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            if (string.IsNullOrWhiteSpace(game)) return false;
            if (game==":INSTALL:")
            {
                var installer=Path.Combine(Path.GetDirectoryName(saved)!,"SPTInstaller.exe");
                Directory.CreateDirectory(Path.GetDirectoryName(saved)!);
                const string hash="c3020824e4be59c0a99c445abda1e485433ccdab46727af87527c34a0c8276c2";
                if (!File.Exists(installer) || Hash(installer).GetAwaiter().GetResult()!=hash)
                    Download("https://github.com/SP-Tushonka/installer/releases/download/v3.0.0.0/SPTInstaller.exe",
                             hash,installer,new Progress<Status>()).GetAwaiter().GetResult();
                using var setup=Process.Start(new ProcessStartInfo(installer){ UseShellExecute=true,WorkingDirectory=Path.GetDirectoryName(installer)! });
                setup?.WaitForExit();
                game=null;
                continue;
            }
            picked = true;
            if (!Valid(game))
                MessageBoxW(IntPtr.Zero,SptChange.TooNew(game) ?? $"Choose the folder where you installed SPT {SptChange.Line}. It contains EscapeFromTarkov.exe and SPT_Runtime.","SPTpp Launcher",0x30);
        }
        if (picked)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(saved)!);
            File.WriteAllText(saved,game!);
        }
        Directory.SetCurrentDirectory(Path.Combine(Path.GetFullPath(game!),"SPT_Runtime"));
        return true;
    }

    static async Task<string> Hash(string path)
    {
        await using var file = File.OpenRead(path);
        return Convert.ToHexStringLower(await SHA256.HashDataAsync(file));
    }

    internal static async Task<Plan> Check()
    {
        var index = await Web.GetFromJsonAsync<Index>(Releases+"/latest/download/Pandipak-index.json")
            ?? throw new InvalidDataException("Empty release index.");
        var steps = new Dictionary<string,Step>();
        var versions = new Dictionary<string,string>();
        string? latest = null;
        foreach (var release in index.Releases)
        {
            if (!Regex.IsMatch(release.Tag,@"\A[A-Za-z0-9][A-Za-z0-9._-]*\z")) throw new InvalidDataException("Invalid release tag.");
            foreach (var line in release.Steps)
            {
                if (!Regex.IsMatch(line,@"\A[0-9a-f]{64}( [0-9a-f]{64}){2}\z")) throw new InvalidDataException("Invalid release metadata.");
                var parts = line.Split(' ');
                steps.Add(parts[0], new(release.Tag,parts[1],parts[2]));
                versions[parts[1]] = Regex.Replace(release.Tag,@"\Acatchup-",""); // a catch-up kit ends at that version
                if (release.Tag == index.Latest) latest = parts[1];
            }
        }
        if (latest is null) throw new InvalidDataException("The latest pack version is missing.");
        Installed = Managed ? index.Latest : null;
        if (Managed) return new(index.Latest, []);
        var current = await Hash(Receipt);
        Installed = current == latest ? index.Latest : versions.GetValueOrDefault(current);
        var path = new List<Step>();
        while (current != latest)
        {
            if (!steps.Remove(current,out var step)) throw new InvalidDataException("This installed pack has no update path to "+index.Latest+".");
            path.Add(step);
            current = step.Target;
        }
        return new(index.Latest,path);
    }

    internal static async Task Download(string url, string sha, string path, IProgress<Status> progress)
    {
        using var reply = await Web.GetAsync(url,HttpCompletionOption.ResponseHeadersRead);
        reply.EnsureSuccessStatusCode();
        var length = reply.Content.Headers.ContentLength is > 0 ? reply.Content.Headers.ContentLength : null;
        await using var stream = await reply.Content.ReadAsStreamAsync();
        await using (var output = File.Create(path))
        {
            var buffer = new byte[131072];
            var timer = Stopwatch.StartNew();
            int n;
            while ((n = await stream.ReadAsync(buffer)) != 0)
            {
                await output.WriteAsync(buffer.AsMemory(0,n));
                if (timer.ElapsedMilliseconds < 300) continue;
                progress.Report(length is { } total
                    ? new($"Downloading · {output.Position / 1048576.0:N0} of {total / 1048576.0:N0} MB", Math.Min(1.0, (double)output.Position / total))
                    : new($"Downloading · {output.Position / 1048576.0:N0} MB"));
                timer.Restart();
            }
        }
        if (!string.Equals(await Hash(path),sha,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Download checksum mismatch. Try again.");
    }

    internal static async Task Apply(bool fresh,IProgress<Status> progress)
    {
        if (Managed) throw new InvalidOperationException("This installation is managed by the host.");
        if (fresh)
        {
            var kit = await Web.GetFromJsonAsync<BaseKit>("https://raw.githubusercontent.com/PandizeLive/spt-pandipak/main/full-install.json")
                ?? throw new InvalidDataException("Full install is unavailable.");
            if (!kit.Url.StartsWith(Releases+"/download/",StringComparison.Ordinal)) throw new InvalidDataException("Invalid kit location.");
            await RunKit(kit.Url,kit.Sha256,kit.Receipt,true,new Prefixed(progress,"Full install · ",0,1));
        }
        var plan = await Check();
        // A player who missed several releases installs them one by one; each step re-checks every player file,
        // so number the steps (decision 17G) and the long wait never looks frozen.
        for (int i = 0; i < plan.Steps.Count; i++)
        {
            var step = plan.Steps[i];
            await RunKit($"{Releases}/download/{step.Tag}/Pandipak-update.zip",step.Hash,step.Target,false,
                         new Prefixed(progress,$"Update {i+1} of {plan.Steps.Count} ({step.Tag}) · ",i,plan.Steps.Count));
        }
    }

    // One bar for the whole job: step i of n fills its own 1/n.
    sealed class Prefixed(IProgress<Status> inner, string prefix, int index, int count) : IProgress<Status>
    {
        public void Report(Status value) =>
            inner.Report(new(prefix + value.Text, value.Done is { } done ? (index + done) / count : count > 1 ? (double)index / count : null));
    }

    // Within one step the download fills the first part of the bar and checking the files fills the rest.
    const double DownloadShare = 0.25;
    sealed class Part(IProgress<Status> inner, double from, double to) : IProgress<Status>
    {
        public void Report(Status value) => inner.Report(value with { Done = value.Done is { } done ? from + (to - from) * done : null });
    }

    [StructLayout(LayoutKind.Sequential)]
    struct IoCounters { public ulong ReadOps, WriteOps, OtherOps, ReadBytes, WriteBytes, OtherBytes; }
    [DllImport("kernel32.dll")]
    static extern bool GetProcessIoCounters(IntPtr process, out IoCounters counters);

    // The installer inside an already published update prints nothing while it re-reads every pack file, so the launcher
    // watches how many bytes it has read. It checks the files that come from mod authors' archives first, then every
    // file in manifest order, which turns bytes into a count of checked files.
    static long[] FileEnds(string kit)
    {
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(kit,"manifest.json")));
        var ends = new List<long>();
        long sum = 0;
        void Add(string folder, string name)
        {
            var info = new FileInfo(Path.Combine(folder,name));
            sum += info.Exists ? info.Length : 0;
            ends.Add(sum);
        }
        var authors = Path.Combine(kit,"author-sources.json");
        if (File.Exists(authors))
        {
            using var sources = JsonDocument.Parse(File.ReadAllBytes(authors));
            foreach (var source in sources.RootElement.EnumerateArray())
                foreach (var name in source.GetProperty("files").EnumerateArray())
                    Add(Root,name.GetString()!);
        }
        foreach (var file in manifest.RootElement.GetProperty("files").EnumerateObject())
            Add(file.Value.GetProperty("mode").GetString() == "file" ? Root : Path.Combine(kit,"files"),file.Name);
        return [.. ends];
    }

    static async Task RunKit(string url,string checksum,string receipt,bool fresh,IProgress<Status> progress)
    {
        var dir = Directory.CreateTempSubdirectory("sptpp-");
        try
        {
            var zip = Path.Combine(dir.FullName,"download.zip");
            await Download(url,checksum,zip,new Part(progress,0,DownloadShare));
            var kit = Path.Combine(dir.FullName,"kit");
            progress.Report(new("Unpacking",DownloadShare));
            await Task.Run(()=>ZipFile.ExtractToDirectory(zip,kit));
            var ends = fresh ? [] : await Task.Run(()=>FileEnds(kit));
            var checking = new Part(progress,DownloadShare,1);
            var psi = new ProcessStartInfo(Path.Combine(kit,"runtime","python.exe")){
                WorkingDirectory=kit,UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};
            foreach (var arg in new[]{"-I","-u",fresh?"full_install.py":"setup.py",Root}) psi.ArgumentList.Add(arg);
            using var child=Process.Start(psi)!;
            var error=child.StandardError.ReadToEndAsync();
            // The step's own script prints only a few lines; a file count and a running clock show it is still working.
            const string verifying="Verifying player files";
            var status=verifying;
            var clock=Stopwatch.StartNew();
            var reader=Task.Run(async()=>{
                while (await child.StandardOutput.ReadLineAsync() is { } line)
                    if (!line.StartsWith("Enter the connection details",StringComparison.Ordinal)) status=line.TrimEnd('.');
            });
            while (!reader.IsCompleted)
            {
                var time=$"{(int)clock.Elapsed.TotalMinutes}:{clock.Elapsed.Seconds:00}";
                long read=0;
                try { if (GetProcessIoCounters(child.Handle,out var io)) read=(long)io.ReadBytes; }
                catch (InvalidOperationException) { /* it just finished */ }
                if (status==verifying && ends.Length>0 && ends[^1]>0)
                {
                    var files=Array.FindIndex(ends,end=>end>read);
                    if (files<0) files=ends.Length;
                    checking.Report(new($"{verifying} · {files:N0} of {ends.Length:N0} checks · {time}",Math.Min(1.0,(double)read/ends[^1])));
                }
                else if (Regex.Match(status,@"([\d,]+) ?/ ?([\d,]+)") is { Success: true } m
                    && double.TryParse(m.Groups[1].Value.Replace(",",""),out var part)
                    && double.TryParse(m.Groups[2].Value.Replace(",",""),out var whole) && whole>0)
                    progress.Report(new($"{status} · {time}",Math.Min(1.0,part/whole)));
                else
                    progress.Report(new($"{status} · {time}"));
                await Task.WhenAny(reader,Task.Delay(1000));
            }
            await reader;
            await child.WaitForExitAsync();
            var detail=(await error).Trim();
            if (child.ExitCode!=0) throw new InvalidOperationException(detail.Length==0?"Installation stopped.":detail);
            if (await Hash(Receipt)!=receipt) throw new InvalidDataException("Installation receipt differs from the release.");
        }
        finally { dir.Delete(true); }
    }
}
