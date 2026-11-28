# Echo Music PC v2.0.6

**Podcasts, episode resume, Disliked Songs and a cleaner desktop experience.**

v2.0.6 brings YouTube Music podcast discovery into the native PC app, adds dedicated podcast search and playback behaviour, and makes disliked tracks persist across sessions.

## Podcasts

- Added a dedicated **Podcasts** page with show discovery, playable episode lists, followed shows, recent episodes from followed shows and a **Continue listening** shelf.
- **Explore shows** starts as one horizontal row with an expand/collapse control.
- Podcast discovery and show pages load more results as you scroll near the end; manual Load more buttons have been removed.
- Follow shows from their page. Followed shows and episode progress are stored locally.
- Unfinished episodes resume from their saved position when available. Episodes can be dismissed from Continue listening without unfollowing the show.

## Podcast search and playback

- Added separate **Podcasts** and **Episodes** search filters using YouTube Music's podcast search surfaces.
- Podcast rows remain separate from ordinary music-only parsing unless a podcast-specific path opts in.
- Added a podcast-only playback-speed preference with **1×, 1.25×, 1.5×, 1.75×, 2× and 0.75×** steps.
- Added **Skip back 15 seconds** and **Skip ahead 30 seconds** actions for the currently playing episode.
- Podcast resume progress is local to this PC. It is not sent as YouTube watchtime and does not sync to another device.

## Disliked Songs and desktop cleanup

- Added a persistent **Disliked Songs** collection. Disliked tracks are skipped/filtered from discovery, search suggestions and radio where possible; restore them to make them eligible again.
- Disliking a track also removes it from Liked Songs.
- Removed unsupported pairing, playback-handoff, remote-control and cross-device-sync integration surfaces from the PC app.
- Hall Reverb wet mix supports values up to **65%**.

## Downloads

- **Windows 10/11 · x64:** [EchoMusic-Setup-v2.0.6-x64.exe](https://github.com/VishnuBele/echo-music-pc/releases/download/v2.0.6/EchoMusic-Setup-v2.0.6-x64.exe)
- **Linux · x86-64:** [EchoMusic-Linux-v2.0.6-x64.tar.gz](https://github.com/VishnuBele/echo-music-pc/releases/download/v2.0.6/EchoMusic-Linux-v2.0.6-x64.tar.gz)
- **Source:** [v2.0.6 tag archive](https://github.com/VishnuBele/echo-music-pc/archive/refs/tags/v2.0.6.zip)

## Build and compatibility notes

- Release build completed with **0 warnings and 0 errors**. Podcast discovery/search and local progress/dislike smoke checks passed.
- The complete `--selftest` did not finish because the live India Top 100 endpoint returned **71 playable tracks** against an **80-track** threshold. This was a live network/content threshold failure, not a compile failure.
- The Windows installer is per-user and unsigned. **Microsoft Edge WebView2 Runtime** remains required for embedded sign-in/web content; Windows SmartScreen may show a reputation warning.
- The Linux package is self-contained and includes the .NET runtime, but compatible desktop graphics/audio libraries are still required. Audio uses ALSA's default output.
- The Windows installer was built but not launched on a Windows machine in the build environment; Windows GUI, audio and installer runtime behaviour are not claimed as verified by that build run.

See [RELEASE-NOTES-v2.0.6.md](https://github.com/VishnuBele/echo-music-pc/blob/main/RELEASE-NOTES-v2.0.6.md) and [BUILD-REPORT-v2.0.6.md](https://github.com/VishnuBele/echo-music-pc/blob/main/BUILD-REPORT-v2.0.6.md) for the full change list and validation details.

---

**Made and maintained by V!SHNU · GPL-3.0**
