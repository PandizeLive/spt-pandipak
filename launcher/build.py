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
    for name in ("Pandipak.cs","PandipakPanel.razor","LauncherUpdate.cs","PandipakColors.cs","PandipakColorDialog.razor","SptChange.cs","PandipakAddress.razor"):
        shutil.copy2(HERE/name,ui/name)
    (ui/"App.razor").write_text("<PandipakPanel><Routes/></PandipakPanel>\n",encoding="utf8")
    def replace(path, old, new):
        data=path.read_text(encoding="utf-8-sig")
        if data.count(old)!=1: raise ValueError("Upstream source changed: "+str(path))
        path.write_text(data.replace(old,new),encoding="utf8")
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
