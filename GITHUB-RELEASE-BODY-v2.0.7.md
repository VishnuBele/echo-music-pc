# Echo Music PC v2.0.7

**Best Part, imported-playlist auto-sync, stronger discovery exclusions and playback reliability.**

v2.0.7 adds a quick route to a track's likely highlight, refreshes supported Spotify and YouTube Music playlists from their sources, improves content exclusions across alternate uploads and combined artist labels, and reworks podcast discovery around YouTube Music's desktop browse data.

## What's new

### ✨ Best Part

- New **Best Part** player action for supported streamed tracks.
- Uses YouTube's engagement heatmap when available, or repeated timed lyric lines as a chorus clue when a usable heatmap is not available.
- Aligns the selected timestamp near a lyric line where possible, then seeks directly to it.
- The button appears only when a usable heatmap/lyrics point can be found; local files and tracks without suitable source data are not eligible.

### 🔁 Imported playlist auto-sync

- Supported imported Spotify and YouTube Music playlists keep their source URL and can refresh from that source.
- Auto-sync is enabled by default for eligible source playlists and runs quietly after startup. Disable it per playlist from the More menu.
- Manual **Refresh from Spotify** / **Refresh from YouTube Music** actions are also available.
- Source refreshes add new tracks, update matching source tracks and remove source-owned entries no longer present.
- Echo-side manual additions and local files are preserved. Empty/unplayable source responses do not wipe the saved playlist.
- Legacy Spotify IDs are classified before they are treated as playlist sources, avoiding accidental sync of album/track snapshots.

### 🛡️ Stronger discovery exclusions

- Track, album and artist exclusions match provider IDs or normalized names, helping block alternate uploads of an excluded title.
- Combined artist/collaborator labels are handled, and excluded names are filtered from search suggestions.
- Manage or restore exclusions from **Settings → Manage excluded content**.
- The standalone Disliked Songs collection from v2.0.6 is not present in v2.0.7; persistent discovery filtering now uses song/album/artist exclusions.

### 🎙️ Podcast browse rework

- Uses YouTube Music's desktop podcast browse surface first, with Home-shelf and show/episode search fallbacks.
- Dedicated Podcasts page with Refresh, show/episode shelves, show detail pages and Load more when a continuation is available.
- Podcast-specific parsing keeps podcast episodes separate from ordinary music-track parsing.
- The v2.0.6 followed-show, local episode-resume and podcast-specific speed controls are not retained in this v2.0.7 implementation. The separate Podcasts/Episodes search chips are not in the current main search filter row.

### 🎧 Playback and request resilience

- Full-file-capable player profiles are prioritized before preview-limited profiles.
- Windows skips preview-capped candidates and verifies large candidates with a tail-byte probe before accepting them.
- InnerTube retries transient server errors with backoff and can retry 403 responses without stale sign-in cookies or with refreshed visitor data.

### 🎨 Desktop refinements

- Added **Nothing OLED Dark** and **Nothing Light** themes.
- Added a **GTA 6** app-icon option.
- Second launches forward startup arguments to the existing instance instead of intentionally starting another app instance.
- Saved Hall Reverb wet mix is clamped to the supported 0–65% range.

## Downloads

- **Windows 10/11 · x64:** [EchoMusic-Setup-v2.0.7-x64.exe](https://github.com/VishnuBele/echo-music-pc/releases/download/v2.0.7/EchoMusic-Setup-v2.0.7-x64.exe)
- **Linux · x86-64:** [EchoMusic-Linux-v2.0.7-x64.tar.gz](https://github.com/VishnuBele/echo-music-pc/releases/download/v2.0.7/EchoMusic-Linux-v2.0.7-x64.tar.gz)
- **Source:** [v2.0.7 tag archive](https://github.com/VishnuBele/echo-music-pc/archive/refs/tags/v2.0.7.zip)
### SHA-256 checksums

Compare these GitHub-reported release-asset digests with the files you downloaded:

```text
caab8ee747e7a7368bbcb57f47d76c12f3352d2a5068b961fbc582c3d3783db1  EchoMusic-Setup-v2.0.7-x64.exe
a8c40f9a6d53d489eda93294b809b5347926a5b9e1937d40732f197e89a71924  EchoMusic-Linux-v2.0.7-x64.tar.gz
```

The matching [`SHA256SUMS-v2.0.7.txt`](SHA256SUMS-v2.0.7.txt) file is included with the project documentation.

## Compatibility and notes

- Windows setup is per-user and self-contained; Microsoft Edge WebView2 Runtime is still required for embedded web content. The installer is unsigned unless built with a configured signing certificate; SmartScreen may warn.
- Linux uses the included `install.sh` / `uninstall.sh` scripts. The installer checks whether the archive includes the `.self-contained` marker and only demands .NET 8 when it does not. See the Linux README for the exact package note.
- Playlist refresh is source-to-local refresh, not an Echo cloud service or cross-device sync. Echo-created playlists are not externally syncable.
- Podcasts are provided by YouTube Music and depend on its current results/availability; this is not an RSS reader.
- The v2.0.7 source contains self-test assertions for new matching, sync, Best Part, podcast and settings logic, but no v2.0.7 self-test execution log was available for this release audit. No full test-pass claim is made here.

---

**Made and maintained by V!SHNU · GPL-3.0**
