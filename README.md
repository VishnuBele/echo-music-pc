<div align="center">
  <img src="https://raw.githubusercontent.com/VishnuBele/echo-music-pc/main/Assets/echo-logo.png" alt="Echo Music logo" width="124">

  <h1>Echo Music PC</h1>
  <p><strong>Your music. Your desktop. Your controls.</strong></p>
  <p>A feature-rich native music player for Windows 10/11 and 64-bit Linux.</p>

  [![Latest release](https://img.shields.io/github/v/release/VishnuBele/echo-music-pc?style=for-the-badge&label=latest%20release)](https://github.com/VishnuBele/echo-music-pc/releases)
  [![License](https://img.shields.io/badge/license-GPL--3.0-2ea44f?style=for-the-badge)](LICENSE.txt)
  [![Platforms](https://img.shields.io/badge/platform-Windows%20%7C%20Linux-6c63ff?style=for-the-badge)](#platform-support)
  [![Built with Avalonia](https://img.shields.io/badge/UI-Avalonia-8b5cf6?style=for-the-badge)](https://avaloniaui.net/)

  **[Download Echo Music](https://github.com/VishnuBele/echo-music-pc/releases/tag/v2.0.7) · [What's new](RELEASE-NOTES-v2.0.7.md) · [Linux guide](README-LINUX.md) · [License](LICENSE.txt)**

  <sub>Created and maintained by <strong>V!SHNU</strong> · Open source · GPL-3.0</sub>
</div>

---

## One player. A lot more room to listen.

Echo Music PC brings music discovery, streaming, podcasts, synced lyrics, local listening and desktop controls together in one native application. Start in **Guest Mode**—an account is not required for the core experience.

Built for the desktop: a proper library, a queue, keyboard shortcuts, a mini-player, a full-screen player and audio controls that go well beyond play and pause.

## Explore what you can do

| | | |
|:---:|---|---|
| 🔎 | **Discover music** | Search, recommendations, charts, artists, albums, playlists, related tracks, moods, genres, Music Flow and Music DNA. |
| ✨ | **Jump to the Best Part** | Find a likely highlight using YouTube's engagement heatmap, or repeated lines in timed lyrics when a heatmap is unavailable. |
| 🎙️ | **Explore podcasts** | Browse YouTube Music podcast shelves, open shows and play available episodes from the dedicated Podcasts page. |
| 🎤 | **Follow the lyrics** | Synced lyrics, timing adjustments, translation/romanization options and a dedicated full-screen lyrics experience. Video uploads can use captions tied to the exact YouTube video. |
| 🎧 | **Shape the sound** | 10-band equalizer and presets, playback speed with pitch-lock processing, volume normalization, crossfade, Hall Reverb and SponsorBlock auto-skip. |
| 📚 | **Keep your music close** | Local music, liked tracks, playlists, listening History, offline downloads and Echo Wrapped. |
| 🔁 | **Keep imported playlists current** | Refresh supported Spotify and YouTube Music playlists automatically or manually, while preserving tracks added inside Echo and local files. |
| 🛡️ | **Control discovery** | Exclude songs, albums or artists from Home, search suggestions and radio; restore them from Settings. |
| 🎨 | **Make it yours** | Multiple themes, app icons, typography options, four seek-bar styles, Low / Auto / High performance modes and Resource Saver. |
| 🖥️ | **Connect your desktop** | Keyboard shortcuts, compact mini-player, Command Palette, optional Discord Rich Presence and Windows media-session controls. |

## What's new in v2.0.7

### Best Part — a quicker route to the highlight

- Added a **Best Part** action beside the player controls for supported streamed tracks.
- Echo first checks YouTube's engagement heatmap for a notable section. When a usable heatmap is not available, it can look for repeated lines in the track's timed lyrics as a chorus clue.
- The selected timestamp is aligned near a lyric line when possible, then the player seeks directly to that point.
- The button appears only when a heatmap- or lyric-based point can be identified. It is not shown for local files, and it is not guaranteed to appear for every track.
- If neither source provides a usable highlight, Echo does not present a guessed timestamp as a confirmed Best Part.

### Imported playlist auto-sync

- Supported imported Spotify and YouTube Music playlists now retain their source link and can refresh from that source.
- **Auto-sync is enabled by default** for eligible imported playlists. Echo checks them quietly after startup; auto-sync can be switched off separately from each playlist's More menu.
- **Refresh from Spotify** or **Refresh from YouTube Music** is also available as a manual action.
- Refresh compares the current source contents with the saved playlist, updates matching tracks, adds new source tracks and removes source tracks that are no longer present.
- Tracks added manually inside Echo and local audio files are preserved across a source refresh. A source response with no playable tracks does not overwrite the saved playlist.
- Auto-sync is for supported imported *playlists*. Echo-created playlists, and imported albums or individual tracks, do not have a playlist source to refresh.
- Legacy Spotify IDs are checked before being treated as playlist links, so old album/track imports are not automatically reclassified as playlists.

### More reliable discovery exclusions

- Song, album and artist exclusions now match by ID **or normalized display name**. This helps keep a blocked song out when a provider returns another upload ID for the same title.
- Artist matching accounts for combined collaborator labels, so a blocked artist can still be recognized when the service combines multiple names into one row.
- Excluded names are filtered from search suggestions as well as the applicable Home, search and radio results.
- Exclusions remain reversible from **Settings → Manage excluded content**. The queue also removes tracks that become excluded.
- The standalone **Disliked Songs** collection from v2.0.6 is not part of the v2.0.7 code path; use content exclusions for persistent discovery filtering.

### Podcast browsing rebuilt around YouTube Music

- The Podcasts page now tries YouTube Music's dedicated desktop podcast browse surface first, then a Home-feed podcast shelf, and finally separate show/episode discovery requests as fallbacks.
- Podcast shows and episodes are parsed through a dedicated path, keeping non-music podcast rows out of ordinary music-track parsing.
- Open a show to see its description and available episodes. The Podcasts page includes **Refresh** and, when a continuation token is available, **Load more podcasts**.
- Podcast availability and results are supplied by YouTube Music; this is not a general-purpose RSS directory.
- The v2.0.6 follow-show, local episode-resume and podcast-only speed controls are not retained in this v2.0.7 implementation. The separate Podcasts/Episodes search chips are also not present in the current main search filter row.

### Playback stream selection and request recovery

- Stream resolution now prioritizes full-file-capable player profiles before preview-limited profiles.
- On Windows, preview-capped profiles are skipped so a short preview stream is less likely to win a codec race and stop after its limited data range. Linux keeps those profiles as a last resort because its decoder path differs.
- Full-file candidates are checked with an initial range request and a tail-byte probe where applicable, rather than trusting a playable URL alone.
- InnerTube requests use backoff for transient server/rate-limit responses. A 403 can trigger a retry without stale sign-in cookies and a fresh visitor identity, rather than immediately presenting it as an Echo account failure.
- These changes improve selection and recovery but cannot guarantee that YouTube will serve every track in every region or account state.

### Desktop and appearance refinements

- Added **Nothing OLED Dark** and **Nothing Light** theme palettes.
- Added a **GTA 6** app-icon choice alongside the existing icon variants.
- Launching Echo Music a second time forwards startup arguments to the running instance instead of intentionally starting a second app instance.
- Reverb settings are clamped to the supported **0–65%** wet-mix range when settings are loaded.

See **[RELEASE-NOTES-v2.0.7.md](RELEASE-NOTES-v2.0.7.md)** for the full change list and the explicit v2.0.6-to-v2.0.7 behaviour changes.

## Playback and library

- Stream supported tracks or play music files stored on the computer.
- Manage the queue, Liked Songs and personal playlists.
- Save supported tracks for offline playback.
- Browse listening History, including album and playlist sessions.
- Use shuffle, repeat, seeking, playback-speed and volume controls.
- Import supported public Spotify and YouTube Music playlist links, plus local `.CSV`, `.M3U` and `.M3U8` playlists.
- Keep supported imported Spotify and YouTube Music playlists refreshed from their source, without losing local files or Echo-side manual additions.

### Lyrics that respect the recording

Echo Music can retrieve timed lyrics from multiple sources. For music videos and longer uploads, the exact-video caption path checks captions associated with that video's ID, preserves caption timing and prefers creator-provided captions when usable. It avoids treating a title-only match for a shorter audio edit as though it were automatically synchronized to a longer video.

Lyrics availability still depends on the source exposing usable lyrics or captions. Some videos have no matching captions; in that case, an unavailable result is better than confidently displaying lyrics for a different recording.

### Audio controls

- 10-band EQ with presets.
- Playback-speed control with pitch-preserving processing.
- Volume normalization and adjustable crossfade.
- Hall Reverb with a supported 0–65% wet-mix range.
- SponsorBlock auto-skip controls for Off, intro/outro only, or all submitted segment types.
- Audio output and playback behaviour depend on the operating system and available devices.

## Performance, without the mystery settings

Echo Music includes **Low**, **Auto** and **High** animation modes. These select internal animation update targets; they do not change the monitor's refresh rate or promise a particular FPS. Actual smoothness depends on the display, GPU, operating system, desktop compositor and current workload.

**Resource Saver** reduces controllable background costs, including artwork decode size, in-memory artwork-cache capacity, simultaneous artwork requests, stream buffering and nonessential visual activity. In **Auto** mode, reduced visual work can activate while Echo Music is not the foreground app. Audio maintenance continues; visual work is reduced. The goal is to avoid unnecessary work—not to promise a fixed RAM figure.

## Download and install

Get published builds from the **[v2.0.7 GitHub Release](https://github.com/VishnuBele/echo-music-pc/releases/tag/v2.0.7)**. The release currently contains Windows x64 and Linux x86-64 packages. GitHub also provides source archives for the tag.

### Windows 10/11 · x64

1. Download [EchoMusic-Setup-v2.0.7-x64.exe](https://github.com/VishnuBele/echo-music-pc/releases/download/v2.0.7/EchoMusic-Setup-v2.0.7-x64.exe).
2. Run the setup wizard and follow the prompts.
3. Launch Echo Music from the Start menu or desktop shortcut.

The installer is per-user and installs under `%LOCALAPPDATA%\Programs\EchoMusic`; it does not request administrator elevation. It creates Start Menu and desktop shortcuts and registers an uninstaller. The application payload is self-contained, but **Microsoft Edge WebView2 Runtime** is still required for embedded web content and the optional Windows sign-in flow.

The Windows installer is distributed unsigned. SmartScreen or antivirus software may show a reputation warning. Verify that the installer came from this repository's Release page and compare its SHA-256 value with **[SHA256SUMS-v2.0.7.txt](SHA256SUMS-v2.0.7.txt)**. Do not disable antivirus protection to install the app. The checksum values are taken from GitHub release-asset metadata; use `sha256sum --check SHA256SUMS-v2.0.7.txt` after downloading both packages to compare your local files.

### Linux · x86-64

1. Download [EchoMusic-Linux-v2.0.7-x64.tar.gz](https://github.com/VishnuBele/echo-music-pc/releases/download/v2.0.7/EchoMusic-Linux-v2.0.7-x64.tar.gz).
2. Extract the archive and open a terminal in the extracted directory.
3. Run `./install.sh` to create the per-user application-menu entry, or run `./EchoMusic` directly.
4. Run `./uninstall.sh` from the extracted directory to remove the installed app and launcher.

The checked-in v2.0.7 Linux guide describes the release archive as framework-dependent and requests the **.NET 8 runtime**. The packaging script defaults to self-contained output, however, and the installer checks for a `.self-contained` marker before requiring .NET. Because the published archive contents were not independently unpacked during this documentation check, use the installer result as the final dependency check: if `install.sh` reports that .NET 8 is missing, install the .NET 8 runtime and run it again. Compatible Linux graphics and audio libraries are required either way. Audio uses ALSA's default output, commonly routed through PulseAudio or PipeWire.

See **[README-LINUX.md](README-LINUX.md)** for Linux-specific installation notes.

## Build from source

Echo Music PC targets **.NET 8** and uses **C# / Avalonia** for its native desktop UI.

```bash
# Restore/build the desktop application
dotnet build EchoMusic.csproj -c Release

# Windows x64 custom setup installer
bash installer/build-windows-setup.sh

# Linux x64 package (self-contained by default)
SELF_CONTAINED=true bash installer/build-linux-package.sh
```

The Windows packaging script uses NSIS (`makensis`) and Python 3 to assemble the payload manifest. A trusted Authenticode certificate can be supplied through the build script's signing environment variables; without one, the Windows installer is unsigned. The Linux script accepts `SELF_CONTAINED=false` for a framework-dependent package.

## Keyboard shortcuts

Single-letter shortcuts work when a text field is not focused.

| Keys | Action |
|---|---|
| `Space` | Play or pause |
| `←` / `→` | Seek 5 seconds backward or forward |
| `Ctrl` + `←` / `→` | Previous or next track |
| `F` or `F11` | Toggle the fullscreen player |
| `M` | Mute or unmute |
| `S` | Toggle shuffle |
| `R` | Cycle repeat mode |
| `L` | Like or unlike the current song |
| `Ctrl` + `F` | Focus search |
| `Ctrl` + `K` | Open the Command Palette |
| `Ctrl` + `Q` | Toggle the queue / lyrics panel |
| `Ctrl` + `,` | Open Settings |
| `Ctrl` + `M` | Toggle the mini-player |
| `Alt` + `←` / `→` | Go back or forward in navigation history |
| `Esc` | Close the topmost dialog or fullscreen player; clear search when applicable |

## Platform support

| Feature | Windows 10/11 x64 | Linux x86-64 |
|---|:---:|:---:|
| Core player, search and library | ✓ | ✓ |
| Guest Mode | ✓ | ✓ |
| Podcasts and Best Part | ✓ | ✓ |
| Synced lyrics and exact-video caption lookup | ✓ | ✓ |
| Local music, playlists and offline downloads | ✓ | ✓ |
| Equalizer and playback DSP | ✓ | ✓ |
| Playlist source refresh | ✓ | ✓ |
| Discord Rich Presence | ✓ | ✓ |
| Windows media-session controls | ✓ | — |
| Optional Google sign-in integration | ✓ | — |

Linux remains in Guest Mode. Windows-specific integrations, including Windows media-session controls and the optional Google sign-in flow, are not included in the Linux edition. Linux audio-device behaviour can vary with the distribution and its ALSA/PulseAudio/PipeWire configuration.

## Accounts, privacy and local data

- **Guest Mode:** the core player does not require sign-in.
- **Spotify import:** supported public playlist metadata is used; Echo Music does not request a Spotify password.
- **YouTube Music import:** accepts supported public playlist links. Private or unsupported links may not be importable.
- **Playlist refresh:** refresh reads the linked public source playlist. Echo does not provide a cloud playlist account or cross-device Echo sync; Echo-created playlists and local files remain on the current installation.
- **Optional Windows sign-in:** the YouTube Music web integration is cookie-based; it is not an official Google OAuth integration and does not provide full account-library sync, listening history, Recaps or a personalized Home feed.
- **Local data:** settings, playlists, cached artwork, downloads and other app data are stored in your user profile.
- **Session protection:** optional Windows sign-in data is protected for the Windows user at rest. This does not make an active session immune to malware or session-hijacking risks.

## Credits and license

Echo Music PC is maintained by **V!SHNU** and released under the **GNU General Public License v3.0**. The PC edition retains attribution to the original Echo Music project and its contributors. See [LICENSE.txt](LICENSE.txt) and the About section in the app for attribution and license details.

---

<div align="center">
  <img src="https://raw.githubusercontent.com/VishnuBele/echo-music-pc/main/Assets/echo-logo.png" alt="Echo Music" width="52">
  <br>
  <strong>Made by V!SHNU</strong>
  <br>
  <sub>Listen your way. Built for the desktop. · GPL-3.0</sub>
</div>
