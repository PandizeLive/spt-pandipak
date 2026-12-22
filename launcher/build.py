"""Build SPTpp from the pinned upstream SPT 4.1.6 Windows launcher."""
import argparse
from pathlib import Path
import shutil
import subprocess

HERE = Path(__file__).resolve().parent
UPSTREAM = "21225a2fc49ae1a7ece5185586322194de8fe662"

def build(source, out, dotnet, packages=None):
    if subprocess.check_output(["git","-C",source,"rev-parse","HEAD"],text=True).strip()!=UPSTREAM:
        raise ValueError("Expected the upstream 4.1.6 launcher commit.")
    out.mkdir(parents=True,exist_ok=True)
    tree=out/"src"
    for directory in ("SPTushonka.Core","SPTushonka.Launcher"):
        shutil.copytree(source/directory,tree/directory,dirs_exist_ok=True,
                        ignore=shutil.ignore_patterns("bin","obj"))
    shutil.copy2(source/"Build.props",tree/"Build.props")
    ui=tree/"SPTushonka.Launcher"
    for name in ("Pandipak.cs","PandipakPanel.razor","LauncherUpdate.cs","PandipakColors.cs","PandipakColorDialog.razor","SptChange.cs","PandipakAddress.razor","PandipakInvite.cs","PandipakJoin.cs",
                 "PandipakChangelog.cs","PandipakChangelogPanel.razor","PandipakPlayed.cs"):
        shutil.copy2(HERE/name,ui/name)
    (ui/"App.razor").write_text("<PandipakPanel><Routes/></PandipakPanel>\n",encoding="utf8")
    shutil.copy2(HERE/"pandipakChangelog.js",ui/"wwwroot/js/scripts/pandipakChangelog.js")
    def replace(path, old, new):
        data=path.read_text(encoding="utf-8-sig")
        if data.count(old)!=1: raise ValueError("Upstream source changed: "+str(path))
        path.write_text(data.replace(old,new),encoding="utf8")
    replace(ui/"wwwroot/js/app.js","    '/js/scripts/userTabset.js',\n",
            "    '/js/scripts/userTabset.js',\n    '/js/scripts/pandipakChangelog.js',\n")
    replace(ui/"Launcher.cs","        SetNvidiaLinuxEnv();",
            "        if (!Pandipak.SelectInstallation(args)) return;\n        SetNvidiaLinuxEnv();")
    replace(ui/"Helpers/TitleHelper.cs",'"SPT Launcher"','"SPTpp Launcher"')
    replace(ui/"Platform/SingleInstanceGuard.cs","var identity = Environment.ProcessPath;",
            'var identity = Path.Combine(Environment.CurrentDirectory, "SPT.Launcher.exe");')
    # Field Tokens (Pandipak Field Perks) next to the other currencies. Pandipak Tools 1.4.0+ on the server sends
    # profileCurrency.fieldTokens; a server without it sends nothing and the launcher shows no FT entry.
    replace(tree/"SPTushonka.Core/Spt/MiniProfile.cs",
            '    public int GP { get; set; } = 0;\n',
            '    public int GP { get; set; } = 0;\n\n'
            '    [JsonPropertyName("fieldTokens")]\n'
            '    public int? FieldTokens { get; set; }\n')
    replace(ui/"Pages/Profile.razor",
            '<MudText Typo="Typo.h6">GP: @SelectedMiniProfile.ProfileCurrency.GP</MudText>',
            '<MudText Typo="Typo.h6">GP: @SelectedMiniProfile.ProfileCurrency.GP</MudText>\n'
            '            @if (SelectedMiniProfile.ProfileCurrency.FieldTokens is int fieldTokens)\n'
            '            {\n'
            '                <MudText Typo="Typo.h6">FT: @fieldTokens</MudText>\n'
            '            }')
    # The changelog highlights what is new since the player last started the game.
    replace(ui/"Pages/Profile.razor",
            "        // If enabled, remember this server/profile so",
            "        PandipakPlayed.Started(StateHelper.SelectedProfile?.ProfileId);\n\n"
            "        // If enabled, remember this server/profile so")
    replace(ui/"Pages/Profile.razor",
            '            Snackbar.Add(LocaleHelper.Get("profile_page_game_closed"), Severity.Info);\n        }\n',
            '            Snackbar.Add(LocaleHelper.Get("profile_page_game_closed"), Severity.Info);\n        }\n\n'
            '        PandipakPlayed.Closed();\n')
    # A player's own colour (Pandipak Field Perks 21L): the profile icon uses the colour the server holds, and an
    # eyedropper beside it opens a colour wheel. A server without Field Perks keeps the stock seeded colours.
    card=ui/"Components/Profiles/ProfileCardComponent.razor"
    replace(card,'@inject ISnackbar Snackbar\n','@inject ISnackbar Snackbar\n@inject HttpHelper HttpHelper\n@implements IDisposable\n')
    replace(card,'    private string ProfileIconStyle => $"color: {ModPageVisual.GetColor(MiniProfile.Username)};";',
            '    private string ProfileIconStyle => $"color: {PandipakColors.Get(MiniProfile.Username)};";\n\n'
            '    private void ColorsChanged() => InvokeAsync(StateHasChanged);\n\n'
            '    public void Dispose() => PandipakColors.Changed -= ColorsChanged;\n\n'
            '    private async Task PickColor()\n'
            '    {\n'
            '        var dialogParams = new DialogParameters { { "Username", MiniProfile.Username } };\n'
            '        await DialogService.ShowAsync<PandipakColorDialog>("PandipakColorDialog", dialogParams, ConfigHelper.DialogOptions);\n'
            '    }')
    replace(card,'                <div class="d-flex align-center gap-1 card-actions" @onclick:stopPropagation="true">\n',
            '                <div class="d-flex align-center gap-1 card-actions" @onclick:stopPropagation="true">\n'
            '                    <MudTooltip Color="Color.Dark" Arrow="false" Inline="false" Placement="Placement.Top" ShowOnHover="true"\n'
            '                                ShowOnFocus="false" ShowOnClick="false" Text="Choose your colour">\n'
            '                        <MudIconButton Icon="@Icons.Material.Filled.Colorize" Color="Color.Inherit" Size="Size.Small" OnClick="PickColor"/>\n'
            '                    </MudTooltip>\n')
    replace(card,'    protected override void OnInitialized()\n    {\n        base.OnInitialized();\n',
            '    protected override void OnInitialized()\n    {\n        base.OnInitialized();\n'
            '        PandipakColors.Changed += ColorsChanged;\n'
            '        _ = PandipakColors.Load(HttpHelper);\n')
    # The server address stays hidden behind an eye icon (owner, 27M): on the server cards, the remove dialog and the
    # add/edit fields. The launcher log names the address only with debug logging on.
    replace(ui/"Components/Home/ServerCardComponent.razor",
            '<MudText Typo="Typo.h6" Class="text-overflow card-mono no-pointers no-select">@Server.IpAddress</MudText>',
            '<PandipakAddress Value="@Server.IpAddress" Class="no-pointers"/>')
    replace(ui/"Dialogs/Server/ServerRemoveDialog.razor",
            '<MudText Typo="Typo.body2" Class="card-mono">@Server.IpAddress</MudText>',
            '<PandipakAddress Value="@Server.IpAddress" Typo="Typo.body2"/>')
    for dialog,field in (("ServerAddDialog","_server"),("ServerEditDialog","Server")):
        path=ui/f"Dialogs/Server/{dialog}.razor"
        replace(path,f'<MudTextField Immediate="true" @bind-Value="{field}.IpAddress" ',
                f'<MudTextField Immediate="true" @bind-Value="{field}.IpAddress" InputType="@(_showAddress ? InputType.Text : InputType.Password)" '
                'Adornment="Adornment.End" AdornmentIcon="@(_showAddress ? Icons.Material.Filled.VisibilityOff : Icons.Material.Filled.Visibility)" '
                'AdornmentAriaLabel="@(_showAddress ? "Hide address" : "Show address")" OnAdornmentClick="() => _showAddress = !_showAddress" ')
        replace(path,'@code {\n','@code {\n    private bool _showAddress;\n')
    replace(tree/"SPTushonka.Core/Helpers/GameHelper.cs",
            '_logger.LogInformation("Server: {server}", _stateHelper.SelectedServer?.IpAddress);',
            '_logger.LogDebug("Server: {server}", _stateHelper.SelectedServer?.IpAddress);')
    replace(tree/"SPTushonka.Core/Helpers/StateHelper.cs",
            'logger.LogInformation("Logged out of server {SelectedServerIpAddress} and disposed", SelectedServer?.IpAddress ?? "Unknown");',
            'logger.LogInformation("Logged out of the server and disposed");')
    # Two addresses, an invite code and a server key per server (27N). The card pings the main address, then the
    # fallback, and logs in with whichever answered; the key rides along on every request to that server.
    replace(tree/"SPTushonka.Core/Configuration/Server.cs",
            "    public string IpAddress { get; set; } = string.Empty;\n",
            "    public string IpAddress { get; set; } = string.Empty;\n\n"
            "    /// <summary>Tried when IpAddress doesn't answer, e.g. a Tailscale address (Pandipak 27N).</summary>\n"
            "    public string FallbackAddress { get; set; } = string.Empty;\n\n"
            "    /// <summary>The host's server key from the invite code, sent as X-Pandipak-Key (Pandipak 27N).</summary>\n"
            "    public string Key { get; set; } = string.Empty;\n")
    http=tree/"SPTushonka.Core/Helpers/HttpHelper.cs"
    replace(http,"        _httpClient = new HttpClient(handler);",
            "        _httpClient = new HttpClient(new PandipakKeyHandler(stateHelper) { InnerHandler = handler });")
    http.write_text(http.read_text(encoding="utf-8-sig").rstrip()+"\n\n"+(HERE/"PandipakKeyHandler.cs.txt").read_text(encoding="utf-8"),encoding="utf8")
    card=ui/"Components/Home/ServerCardComponent.razor"
    replace(card,
            "        var online = await HttpHelper.PingServerAsync(Server.IpAddress, probeCts.Token);\n"
            "        _status = online ? ServerStatus.Online : ServerStatus.Offline;",
            "        var online = await HttpHelper.PingServerAsync(Server.IpAddress, probeCts.Token);\n"
            "        _active = Server.IpAddress;\n"
            "        _onFallback = false;\n"
            "        if (!online && !string.IsNullOrWhiteSpace(Server.FallbackAddress))\n"
            "        {\n"
            "            using var fallbackCts = CancellationTokenSource.CreateLinkedTokenSource(token);\n"
            "            fallbackCts.CancelAfter(StatusProbeTimeout);\n"
            "            if (await HttpHelper.PingServerAsync(Server.FallbackAddress, fallbackCts.Token))\n"
            "            {\n"
            "                online = true;\n"
            "                _active = Server.FallbackAddress;\n"
            "                _onFallback = true;\n"
            "            }\n"
            "        }\n"
            "        _status = online ? ServerStatus.Online : ServerStatus.Offline;")
    replace(card,"    private static readonly TimeSpan StatusProbeTimeout = TimeSpan.FromSeconds(3);",
            "    private static readonly TimeSpan StatusProbeTimeout = TimeSpan.FromSeconds(2);\n\n"
            "    // The address that answered last: the main one, or the fallback when only that one did (27N).\n"
            "    private string? _active;\n    private bool _onFallback;")
    replace(card,'            ServerStatus.Online => LocaleHelper.Get("server_card_status_online"),',
            '            ServerStatus.Online => LocaleHelper.Get("server_card_status_online")\n'
            '                + (string.IsNullOrWhiteSpace(Server.FallbackAddress) ? "" : _onFallback ? " · Fallback" : " · Direct"),')
    replace(card,"                serverToChange.IpAddress = Server.IpAddress;\n",
            "                serverToChange.IpAddress = Server.IpAddress;\n"
            "                serverToChange.FallbackAddress = Server.FallbackAddress;\n"
            "                serverToChange.Key = Server.Key;\n")
    replace(card,
            "        var param = new DialogParameters\n"
            "        {\n"
            "            {\n"
            "                \"Server\", Server\n"
            "            }\n"
            "        };\n\n"
            "        var dialog = await DialogService.ShowAsync<ServerLoginDialog>",
            "        // Log in with the address that answered; the stored entry keeps both (27N).\n"
            "        var target = _onFallback && !string.IsNullOrWhiteSpace(_active) ? Server with { IpAddress = _active } : Server;\n"
            "        var param = new DialogParameters\n"
            "        {\n"
            "            {\n"
            "                \"Server\", target\n"
            "            }\n"
            "        };\n\n"
            "        var dialog = await DialogService.ShowAsync<ServerLoginDialog>")
    replace(card,"            StateHelper.SetSelectedServer(Server);\n",
            "            StateHelper.SetSelectedServer(target);\n")

    def eye(flag,label):
        return (f'InputType="@({flag} ? InputType.Text : InputType.Password)" Adornment="Adornment.End" '
                f'AdornmentIcon="@({flag} ? Icons.Material.Filled.VisibilityOff : Icons.Material.Filled.Visibility)" '
                f'AdornmentAriaLabel="@({flag} ? "Hide {label}" : "Show {label}")" OnAdornmentClick="() => {flag} = !{flag}"')
    for dialog,field,required in (("ServerAddDialog","_server","server_add_required"),("ServerEditDialog","Server","server_edit_required")):
        path=ui/f"Dialogs/Server/{dialog}.razor"
        tail=(f'Placeholder="127.0.0.1:6969" Required="true" RequiredError="@(LocaleHelper.Get("{required}"))" '
              'Variant="Variant.Outlined" Margin="Margin.Dense" OnKeyDown="SubmitOnEnter"/>\n')
        fallback=(f'                <MudTextField Immediate="true" @bind-Value="{field}.FallbackAddress" Label="Fallback address" '
            'HelperText="Tried when the address doesn\'t answer, like a Tailscale address. Optional." ShrinkLabel="true" '
            f'{eye("_showFallback","fallback address")} Variant="Variant.Outlined" Margin="Margin.Dense" OnKeyDown="SubmitOnEnter"/>\n')
        # The server password (27S): friends type it, so it's a short AdjectiveNoun#1234 and capital letters don't matter.
        password=(f'                <MudTextField Immediate="true" @bind-Value="{field}.Key" Label="Password" '
            'HelperText="Filled in by an invite code, or the password from your host." ShrinkLabel="true" '
            f'{eye("_showKey","password")} Variant="Variant.Outlined" Margin="Margin.Dense" OnKeyDown="SubmitOnEnter"/>\n')
        # Adding a server takes just Server and Password; the fallback comes from the domain (Edit still shows it).
        replace(path,tail,tail+(password if dialog=="ServerAddDialog" else fallback+password))
        replace(path,"    private bool _showAddress;\n","    private bool _showAddress, _showFallback, _showKey;\n")
        replace(path,f"        {field}.IpAddress = {field}.IpAddress.Trim();\n",
                f"        {field}.IpAddress = {field}.IpAddress.Trim();\n"
                f"        {field}.FallbackAddress = PandipakInvite.Clean({field}.FallbackAddress ?? \"\");\n"
                f"        {field}.Key = ({field}.Key ?? \"\").Trim();\n")
    # Add Server (27S): Server first (a bare domain like example.com becomes tarkov1/tarkov2.<domain>:6969), then
    # Password, then an optional name. A 1.0.8 PPK1. invite code still works pasted into Server or Password.
    add=ui/"Dialogs/Server/ServerAddDialog.razor"
    text=add.read_text(encoding="utf-8-sig")
    name_line=next(l for l in text.split("\n") if '@bind-Value="_server.Name"' in l)+"\n"
    replace(add,name_line,"")
    replace(add,'Label="Password" HelperText="Filled in by an invite code, or the password from your host." ShrinkLabel="true" '
            +eye("_showKey","password")+' Variant="Variant.Outlined" Margin="Margin.Dense" OnKeyDown="SubmitOnEnter"/>\n',
            'Label="Password" HelperText="Filled in by an invite code, or the password from your host." ShrinkLabel="true" '
            +eye("_showKey","password")+' Variant="Variant.Outlined" Margin="Margin.Dense" OnKeyDown="SubmitOnEnter"/>\n'
            +'                <MudTextField Immediate="true" @bind-Value="_server.Name" Label="@(LocaleHelper.Get("server_add_name"))" '
            'HelperText="Optional. Shown on the server card." ShrinkLabel="true" Variant="Variant.Outlined" Margin="Margin.Dense" OnKeyDown="SubmitOnEnter"/>\n')
    replace(add,'Label="@(LocaleHelper.Get("server_add_address"))" HelperText="@(LocaleHelper.Get("server_add_address_help"))" ShrinkLabel="true" Placeholder="127.0.0.1:6969" ',
            'Label="Server" HelperText="Your host\'s domain, like example.com. An address like 127.0.0.1:6969 works too." ShrinkLabel="true" Placeholder="example.com" ')
    replace(add,"    private bool CanSubmit => !string.IsNullOrWhiteSpace(_server.Name) && !string.IsNullOrWhiteSpace(_server.IpAddress);",
            "    private bool CanSubmit => !string.IsNullOrWhiteSpace(_server.IpAddress) || PandipakInvite.Parse(_server.Key) is not null;")
    replace(add,"        _server.Key = (_server.Key ?? \"\").Trim();\n",
            "        _server.Key = (_server.Key ?? \"\").Trim();\n        PandipakInvite.Expand(_server);\n")
    # Add Server (27T): one invite code; the 27S Server + Password fields move under Advanced. Our own dialog replaces the
    # patched one, so the edits above still prove the upstream file is the one we expect.
    shutil.copyfile(HERE/"ServerAddDialog.razor.txt",add)
    shutil.copy2(source/"LICENSE.md",ui/"wwwroot/UPSTREAM-LICENSE.txt")
    subprocess.run([dotnet,"publish",ui/"SPTushonka.Launcher.csproj","-c","Release","-r","win-x64",
                    "--self-contained","true","-p:PublishSingleFile=true","-p:SptVersion=4.1.6",
                    "-p:SptCommitTag=731d7a2","-p:DebugType=None","-p:DebugSymbols=false",
                    "-p:PathMap="+str(tree)+"=/_/src","--verbosity","quiet",
                    *(["--source",str(packages),"-p:NuGetAudit=false"] if packages else [])],check=True)
    shutil.copyfile(tree/"Build/SPT.Launcher.exe",out/"SPTpp-Launcher.exe")
    shutil.copyfile(source/"LICENSE.md",out/"SPT-Launcher-LICENSE.txt")

if __name__=="__main__":
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source",type=Path)
    parser.add_argument("out",type=Path)
    parser.add_argument("--dotnet",default="dotnet")
    parser.add_argument("--packages",type=Path,help="offline NuGet folder (restore without nuget.org)")
    args=parser.parse_args()
    build(args.source.resolve(),args.out.resolve(),args.dotnet,args.packages.resolve() if args.packages else None)
