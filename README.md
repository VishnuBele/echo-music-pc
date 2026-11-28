# Echo Music PC v2.0.6

A focused update to the native PC app. The Windows installer, Linux x64 bundle, and source archive are provided separately.

## Downloads

- Windows setup installer: `EchoMusic-Setup-v2.0.6-x64.exe`
- Linux x64 package: `EchoMusic-Linux-v2.0.6-x64.tar.gz`
- Source: `EchoMusic-PC-v2.0.6-source.zip`

The Windows installer is per-user and does not require administrator elevation. WebView2 Runtime is still required for embedded sign-in/web content. The Linux archive is self-contained and includes install/uninstall scripts.

## Podcast and search

Open **Podcasts** in the left navigation to discover shows. The show list starts as one horizontally scrollable row; use the chevron to expand/collapse it. Open a show and select **Follow show**. Episodes play from their rows. More shows and episodes load as you scroll near the end—there is no manual load-more button. Use the regular app search and choose **Podcasts** or **Episodes** to search those result types.

Podcast resume progress stays in the PC app's local data and is not submitted as YouTube watchtime.

## Installation

- **Windows:** run `EchoMusic-Setup-v2.0.6-x64.exe` and follow the installer. It installs under your user profile, creates Start Menu and desktop shortcuts, and adds an uninstaller.
- **Linux:** extract the tarball, then run `./install.sh` from the extracted folder. To remove the desktop launcher and app files, run `./uninstall.sh`.

See `RELEASE-NOTES-v2.0.6.md` and `BUILD-REPORT-v2.0.6.md` for changes, tests, and limits. Source remains GPL-3.0.
