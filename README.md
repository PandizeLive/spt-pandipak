# Pandipak for SPT

**[Download SPTpp Launcher for Windows](https://github.com/PandizeLive/spt-pandipak/releases/download/launcher-latest/SPTpp-Launcher.exe)**

> **Install SPT 4.1, not 5.0. Pandipak doesn't support SPT 5.0 yet.** The SPT installer starts on 5.0: pick 4.1 on its Pre-checks page under **Details > Version**, and install into a new, empty folder.

## One-time setup

Open the EXE and select your SPT player folder (EFT build 40743). If you need SPT, choose the official installer option and use your own Tarkov installation, then select its folder. The group currently plays SPT 4.1.6. If your folder has another SPT version (the official installer now gives 4.1.7), the gold button reads **Change to SPT 4.1.6**. Click it once: the launcher downloads SPT's own release from GitHub (about 150 MB), checks it, and replaces only the files that differ. Files the other version adds are moved to `.msi-player-pack\spt-backup`. When the group moves to a newer SPT, the same button changes your folder to it.

Click **Install Pandipak**. The first install downloads about 32 GB, and a bar shows the whole job. If it stops, click **Install Pandipak** again to continue where it left off. The installer also fills the local cache for remote play. Downloads and temporary extraction need about 100 GB of free space while it runs. Keep the game folder between updates so verified files can be reused. The installer checks the player files before applying them. To add the group's server, click **Add New Server**, type the **invite code** your host sent you (like RustyOtter#4821; capital letters don't matter), give the server a name if you like, and click **Add**. The launcher fills in the addresses and your own key, all hidden behind an eye icon, and tries the main address first and a backup address when it doesn't answer. Invite codes are personal and usually work once, for a limited time. **Advanced** still takes a server and password.

The public release fetches third-party mod files directly from their pinned author downloads. [Player mod credits and download links](CREDITS.md)

## Update

Open **SPTpp Launcher**. It checks GitHub on startup. Click **Check for updates** to check again. When an update is available, close Tarkov and click the gold-bordered **Update Pandipak** button. The installer carries personal settings forward and merges new mod defaults. Keep the `.msi-player-pack` folder with your game for its update receipt and backups. Existing players can continue using **Update Pandipak.cmd**.

Launcher 1.0.0 users can close it and replace the EXE once using the download above. Starting with launcher 1.0.1, **Update launcher** appears when a newer executable is available. It verifies the download and reopens the same installation. Host-managed installations can also check the latest published player-pack version.

If a mod author removes a pinned download or its contents change, first installation stops and identifies the source. Retry after the host restores a verified source.

Maintainers can find the build and verification steps in the [release guide](docs/releasing.md).
