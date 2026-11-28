<div align="center">
  <img src="https://raw.githubusercontent.com/VishnuBele/echo-music-pc/main/Assets/echo-logo.png" alt="Echo Music logo" width="124">

  <h1>Echo Music PC</h1>
  <p><strong>Your music. Your desktop. Your controls.</strong></p>
  <p>A feature-rich native music player for Windows 10/11 and 64-bit Linux.</p>

  [![Latest release](https://img.shields.io/github/v/release/VishnuBele/echo-music-pc?style=for-the-badge&label=latest%20release)](https://github.com/VishnuBele/echo-music-pc/releases)
  [![License](https://img.shields.io/badge/license-GPL--3.0-2ea44f?style=for-the-badge)](LICENSE.txt)
  [![Platforms](https://img.shields.io/badge/platform-Windows%20%7C%20Linux-6c63ff?style=for-the-badge)](#platform-support)
  [![Built with Avalonia](https://img.shields.io/badge/UI-Avalonia-8b5cf6?style=for-the-badge)](https://avaloniaui.net/)

  **[Download Echo Music](https://github.com/VishnuBele/echo-music-pc/releases/tag/v2.0.6) · [What's new](RELEASE-NOTES-v2.0.6.md) · [Linux guide](README-LINUX.md) · [License](LICENSE.txt)**

  <sub>Created and maintained by <strong>V!SHNU</strong> · Open source · GPL-3.0</sub>
</div>

---

## One player. A lot more room to listen.

Echo Music PC brings music discovery, streaming, **podcasts**, synced lyrics, local listening and desktop controls together in one native application. Open it in **Guest Mode** and start listening—an account is not required for the core experience.

Built for the desktop: a proper library, a queue, keyboard shortcuts, a mini-player, a full-screen player and audio controls that go well beyond play and pause.

## Explore what you can do

| | | |
|:---:|---|---|
| 🔎 | **Discover music** | Search, recommendations, charts, artists, albums, playlists, related tracks, moods, genres, Music Flow and Music DNA. |
| 🎙️ | **Explore podcasts** | Discover shows and episodes, follow shows, continue unfinished episodes and use podcast-specific playback speed controls. |
| 👎 | **Shape your discovery** | Dislike tracks to keep them out of discovery, search suggestions and radio where possible; restore them from Disliked Songs whenever you change your mind. |
| 🎤 | **Follow the lyrics** | Synced lyrics, timing adjustments, translation/romanization options and a dedicated full-screen lyrics experience. Video uploads can use captions tied to the exact YouTube video. |
| 🎧 | **Shape the sound** | 10-band equalizer and presets, playback speed with pitch-lock processing, volume normalization, crossfade and additional audio effects. |
| 📚 | **Keep your music close** | Local music, liked and disliked tracks, followed shows, playlists, listening History, offline downloads and Echo Wrapped. |
| 🔁 | **Bring playlists with you** | Import supported public Spotify and YouTube Music links, plus local `.CSV`, `.M3U` and `.M3U8` files. No Spotify password is requested. |
| 🧠 | **Let Echo Brain continue** | Smart radio continuation, Music DNA, recommendation shelves and queue refresh that keeps manually queued tracks intact. |
| 🎨 | **Make it yours** | Themes, content filters, typography options, four seek-bar styles, Low / Auto / High performance modes and Resource Saver. |
| 🖥️ | **Connect your desktop** | Keyboard shortcuts, compact mini-player, Command Palette, optional Discord Rich Presence and Windows media-session controls. |

## What's new in v2.0.6

### Podcasts have their own home

The new **Podcasts** page brings YouTube Music podcast discovery into the PC app, with a layout designed around shows and episodes rather than treating every result as a music track.

- **Explore shows** starts as one compact, horizontally scrollable row. Use the chevron to expand the complete show list or collapse it back to the single row.
- **Discover episodes** displays playable episode results. More shows and episodes load as you scroll near the end; the old manual Load more buttons are gone.
- Open a show and select **Follow show**. Followed shows remain in the local library and appear under **Your shows**.
- **New episodes from your shows** surfaces recent episode results from followed shows when YouTube Music returns them.
- **Continue listening** collects unfinished episodes with saved progress. Selecting an episode resumes from its stored position when enough progress is available.
- Podcast progress and followed shows are stored locally on this PC. Progress is **not** submitted as YouTube watchtime and is **not** synchronized to another device.

### Podcast search, without mixing episodes into song results

The existing search page now includes separate **Podcasts** and **Episodes** filters. These use YouTube Music's podcast-specific search filters. The regular **All** results can still include podcast items when the service returns them; show results open the show page, while episode rows use the normal playback queue.

Podcast episode rows remain excluded from ordinary music-only parsing unless the podcast search or podcast page explicitly opts in. This keeps non-music episode entries out of standard song parsing.

### Playback controls made for longer listening

- Podcast playback speed has its own setting and does not overwrite the regular music playback-speed preference.
- The episode menu cycles through **1× → 1.25× → 1.5× → 1.75× → 2× → 0.75×**.
- While an episode is playing, its menu also offers **Skip back 15 seconds** and **Skip ahead 30 seconds**.
- Unfinished episodes can be dismissed from **Continue listening** without unfollowing the show or deleting the episode.

### Disliked Songs and better discovery control

The persistent **Disliked Songs** collection gives the thumbs-down action a lasting effect. Disliked tracks are skipped when possible and filtered from discovery, search suggestions and radio. Restore a track from the Disliked Songs list to make it eligible again. Disliking a track also removes it from Liked Songs.

### A cleaner desktop integration surface

The unsupported pairing, playback-handoff, remote-control and cross-device-sync integration has been removed from the PC app. Echo Music's local playlists, followed shows and podcast resume progress remain local to this installation; the removed integration should not be mistaken for a working multi-device sync feature.

### Hall Reverb range

The Hall Reverb wet mix now supports values up to **65%**, with the audio pipeline clamping the wet amount to that supported range.

### Release and validation notes

The v2.0.6 Release build completed with **0 warnings and 0 errors**. Podcast discovery, show browsing, continuation, Podcasts/Episodes search filtering, local podcast-progress persistence and dislike-store smoke checks are recorded in the build report.

The complete `--selftest` did **not** finish: the live India Top 100 check received 71 playable tracks while the test threshold is 80. This is recorded as a live network/content threshold failure, not a compile failure. The Windows installer was built but was not launched on a Windows machine in the build environment; Windows GUI, audio and installer runtime behaviour are therefore not claimed as verified. See **[BUILD-REPORT-v2.0.6.md](BUILD-REPORT-v2.0.6.md)** for the exact scope and limitations.

See **[RELEASE-NOTES-v2.0.6.md](RELEASE-NOTES-v2.0.6.md)** for the complete change log.

## Playback and library

- Stream supported tracks or play music files stored on the computer.
- Manage the queue, liked songs, disliked songs and personal playlists.
- Save supported tracks for offline playback.
- Browse listening History, including album and playlist sessions.
- Follow podcast shows and resume unfinished episodes on this PC.
- Use shuffle, repeat, seeking, playback-speed and volume controls.
- Import supported public Spotify playlists, albums, tracks and public profiles; import public YouTube Music playlists and individual YouTube/YouTube Music video links.

### Lyrics that respect the recording

Echo Music can retrieve timed lyrics from multiple sources. For music videos and longer uploads, the exact-video caption path checks captions associated with that video's ID, preserves caption timing and prefers creator-provided captions when usable. It avoids treating a title-only match for a shorter audio edit as though it were automatically synchronized to a longer video.

Lyrics availability still depends on the source exposing usable lyrics or captions. Some videos have no matching captions; in that case, an unavailable result is better than confidently displaying lyrics for a different recording.

### Audio controls

- 10-band EQ with presets.
- Playback-speed control with pitch-preserving processing for regular tracks.
- Separate podcast playback-speed preference.
- Volume normalization and adjustable crossfade.
- Additional DSP effects, including Hall Reverb.
- Audio output and playback behaviour depend on the operating system and available devices.

## Performance, without the mystery settings

Echo Music includes **Low**, **Auto** and **High** animation modes. These select internal animation update targets of approximately 30, 60 and up to 120 updates per second; they do not change the monitor's refresh rate or promise a particular FPS. Actual smoothness depends on the display, GPU, operating system, desktop compositor and current workload.

**Resource Saver** reduces controllable background costs, including artwork decode size, in-memory artwork-cache capacity, simultaneous artwork requests, stream buffering and nonessential visual activity. In **Auto** mode, reduced visual work can activate while Echo Music is not the foreground app. Audio maintenance continues; visual work is reduced. The goal is to avoid unnecessary work—not to promise a fixed RAM figure.

## Download and install

Get the published v2.0.6 builds from the **[GitHub Releases page](https://github.com/VishnuBele/echo-music-pc/releases/tag/v2.0.6)**.

### Windows 10/11 · x64

1. Download [EchoMusic-Setup-v2.0.6-x64.exe](https://github.com/VishnuBele/echo-music-pc/releases/download/v2.0.6/EchoMusic-Setup-v2.0.6-x64.exe).
2. Run the installer and follow the setup prompts.
3. Launch Echo Music from the Start Menu or desktop shortcut.

The installer is **per-user** and does not require administrator elevation. It installs the self-contained Echo Music payload, creates Start Menu/Desktop shortcuts and registers an uninstaller. **Microsoft Edge WebView2 Runtime** remains required for embedded web content and sign-in features. The installer is **unsigned**; Windows SmartScreen or antivirus reputation warnings may appear. Download only from this repository's Releases page.

### Linux · x86-64

The Linux archive is **self-contained** and includes the .NET runtime, so a separate .NET 8 runtime installation is not required. Normal desktop graphics and audio libraries are still required.

1. Download [EchoMusic-Linux-v2.0.6-x64.tar.gz](https://github.com/VishnuBele/echo-music-pc/releases/download/v2.0.6/EchoMusic-Linux-v2.0.6-x64.tar.gz).
2. Extract the archive.
3. Open a terminal in the extracted directory and run:

   ```sh
   chmod +x install.sh
   ./install.sh
   ```

Launch **Echo Music** from the applications menu, or run `./EchoMusic` directly from the extracted folder. To uninstall after installation:

```sh
~/.local/opt/echo-music/uninstall.sh
```

Linux audio uses ALSA's default output, commonly routed through PulseAudio or PipeWire by the desktop. On Debian/Ubuntu, install the available ALSA runtime package (`libasound2` or `libasound2t64`) if `libasound.so.2` is missing; Fedora/Arch use `alsa-lib`. See **[README-LINUX.md](README-LINUX.md)** for details.

### Source

The source is available under the **[v2.0.6 tag](https://github.com/VishnuBele/echo-music-pc/tree/v2.0.6)** and as a [GitHub-generated ZIP archive](https://github.com/VishnuBele/echo-music-pc/archive/refs/tags/v2.0.6.zip).

## Build from source

The project targets **.NET 8** and uses **C# / Avalonia** for its native desktop UI.

```bash
# Windows x64 custom setup installer
bash installer/build-windows-setup.sh

# Self-contained Linux x64 archive
SELF_CONTAINED=true bash installer/build-linux-package.sh
```

The Windows packaging script uses NSIS (`makensis`) and Python 3 to assemble the payload manifest. Code signing can be supplied through the build script's signing environment variables; without a signing certificate, the Windows installer is unsigned.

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
| Podcasts, show following and local resume | ✓ | ✓ |
| Guest Mode | ✓ | ✓ |
| Synced lyrics and exact-video caption lookup | ✓ | ✓ |
| Local music, playlists and offline downloads | ✓ | ✓ |
| Equalizer and playback DSP | ✓ | ✓ |
| Music Flow and Echo Brain | ✓ | ✓ |
| Disliked Songs and discovery filtering | ✓ | ✓ |
| Discord Rich Presence | ✓ | ✓ |
| Windows media-session controls | ✓ | — |
| Optional Google sign-in integration | ✓ | — |

Linux remains in Guest Mode. Windows-specific integrations, including Windows media-session controls and the optional Google sign-in flow, are not included in the Linux edition. Linux audio-device behaviour can vary with the distribution and its ALSA/PulseAudio/PipeWire configuration.

## Accounts, privacy and local data

- **Guest Mode:** the core player does not require sign-in.
- **Podcast progress:** followed shows and episode resume positions are stored locally on this PC. Progress is not sent as YouTube watchtime and does not sync across devices.
- **Disliked Songs:** the local dislike collection is saved with app data and can be reviewed or restored from the Disliked Songs interface.
- **Spotify import:** public metadata is used; Echo Music does not request a Spotify password or Spotify OAuth credentials.
- **YouTube Music import:** accepts supported public playlist and individual video links. Private playlists, channel/profile browsing and auto-mix/radio links are not supported by this importer.
- **Optional Windows sign-in:** the YouTube Music web integration is cookie-based; it is not an official Google OAuth integration and does not provide full account-library sync, listening history, Recaps or a personalized Home feed.
- **Local data:** settings, playlists, followed shows, podcast progress, disliked tracks, cached artwork, downloads and other app data are stored in your user profile.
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
