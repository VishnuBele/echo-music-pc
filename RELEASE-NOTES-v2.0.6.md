# Echo Music PC v2.0.6

**Podcasts, episode resume, Disliked Songs and a cleaner desktop experience.**

v2.0.6 brings YouTube Music podcast discovery into the native PC app, gives podcasts their own search and playback behaviour, and makes the thumbs-down action persist across sessions. It also removes unsupported multi-device integration surfaces and records the build's validation limits clearly.

## Podcasts and discovery

### Dedicated Podcasts page

- Added **Podcasts** to the PC app's main navigation.
- Podcast discovery uses YouTube Music's podcast surfaces and the Podcasts discovery chip when available. This is not a general-purpose RSS reader or an independent podcast catalogue.
- **Explore shows** opens as a single horizontal row. The chevron expands the list into multiple rows and collapses it back to the compact row.
- The page can display **Discover episodes**, **Your shows**, **New episodes from your shows** and **Continue listening**, depending on the data available locally and from YouTube Music.
- Selecting a show opens its show page. The page exposes **Follow show** and lists playable episodes.
- Followed shows are stored in the local app database. Recent episode results can be loaded for followed shows when the service returns them.

### Scroll-based continuation

- Removed the manual **Load more podcasts** and **Load more episodes** actions.
- Podcast discovery and show pages request continuation pages as the user scrolls near the end of the content.
- The loader guards against overlapping requests, avoids fetching an entire feed on first render, and ignores duplicate show/episode IDs when appending results.
- A failed continuation leaves the page available and can be retried by scrolling again.
- The compact show row and its expanded view are updated together as additional show results arrive.

## Podcast search

- Added separate **Podcasts** and **Episodes** filters to the existing search page.
- The filters use YouTube Music's podcast-specific search filter parameters.
- The **All** filter may still include podcast results when the service returns them.
- Podcast show results open the show page; episode results are represented as podcast episodes and use the normal playback queue.
- Ordinary music parsing continues to exclude podcast/episode entries unless a podcast-specific parser path explicitly opts in. This prevents podcast episode rows from being treated as regular music tracks by default.

## Podcast playback and local progress

### Resume and Continue listening

- Playback progress is saved locally for podcast episodes.
- The Podcasts page shows unfinished episodes under **Continue listening** when saved progress is available.
- Selecting an unfinished episode resumes from its saved position when the saved point is available (the row action uses the persisted position once it reaches the app's resume threshold).
- Episodes close to completion are recorded as finished rather than remaining indefinitely in the unfinished list.
- A saved episode can be dismissed from **Continue listening** without unfollowing the show or deleting its entry. Dismissal is reversible when the episode is played again and progress is updated.
- The local progress store is bounded to the most recently updated 500 episode records.

### Separate playback speed and episode actions

- Podcast playback speed is stored separately from the regular music speed.
- The episode menu cycles through **1× → 1.25× → 1.5× → 1.75× → 2× → 0.75×**.
- Changing podcast speed while a podcast episode is active refreshes the live audio playback speed.
- The currently playing episode's menu includes **Skip back 15 seconds** and **Skip ahead 30 seconds**.
- Podcast speed is applied when a podcast episode is loaded and when crossfade advances to another podcast episode; regular music continues to use its own speed preference.

### Local-only behaviour

- Followed shows, podcast resume positions and the podcast playback-speed preference are stored in the PC app's local data.
- Podcast progress is **not** submitted as YouTube watchtime.
- Podcast progress is **not** synchronized to another device. A second installation starts with its own local progress store.
- Podcast availability, discovery results and episode playback depend on YouTube Music's current data and regional/account availability.

## Disliked Songs and discovery filtering

- Added a persistent **Disliked Songs** collection in the local app database.
- A track can be disliked from the player thumbs-down control or its more-actions menu.
- Disliked tracks are treated as excluded by discovery filtering and are skipped/filtered from discovery, search suggestions and radio where possible.
- Disliking a track also removes it from **Liked Songs**. When a signed-in cloud rating is available, the app attempts to update the corresponding rating.
- The Disliked Songs interface lists saved tracks and provides a **Restore** action. Restoring a track removes it from the local dislike collection and makes it eligible for discovery again.
- Existing dislike records are initialized safely when an older app database does not yet contain the new collection.

## Desktop integration cleanup

The unsupported pairing, playback-handoff, remote-control and cross-device-sync integration has been removed from the PC app. This removes UI/service surfaces that should not imply working device pairing or playback handoff. It does not remove local playlists, local downloads, followed shows or local podcast resume progress; those remain on the current installation.

## Audio adjustment

- Hall Reverb's supported wet-mix ceiling is **65%**. The audio pipeline clamps the wet amount to the supported 0–65% range.
- Podcast playback uses its own speed value, while regular tracks continue to use the regular playback-speed preference.

## Packaging and published release assets

The v2.0.6 GitHub Release is published with the following assets:

| Package | Description |
|---|---|
| `EchoMusic-Setup-v2.0.6-x64.exe` | Per-user Windows x64 setup installer with a self-contained application payload. |
| `EchoMusic-Linux-v2.0.6-x64.tar.gz` | Self-contained Linux x86-64 archive with the .NET runtime and install/uninstall scripts. |
| `v2.0.6` source archive | GitHub-generated source archive for the release tag. |

### Windows 10/11 · x64

- The setup installer is per-user and does not require administrator elevation.
- The application payload is self-contained and bundles the .NET runtime.
- **Microsoft Edge WebView2 Runtime** remains required for embedded sign-in/web content.
- The installer is unsigned in the published build. Windows SmartScreen or antivirus reputation warnings may appear.
- The installer was built in the supplied build environment but was not launched on a Windows machine during that build verification. Windows installer, GUI and audio runtime behaviour are therefore not claimed as tested by the build report.

### Linux · x86-64

- The archive is self-contained and includes the .NET runtime; a separate .NET 8 runtime installation is not required.
- The archive includes `install.sh`, `uninstall.sh` and the Linux-specific installation guide.
- Compatible desktop graphics and audio libraries are still required.
- Audio uses ALSA's default output, commonly routed through PulseAudio or PipeWire by the desktop.
- The package targets x86-64, not ARM64.

## Build and validation notes

- Release build completed with **0 warnings and 0 errors**.
- Podcast chip discovery, show browsing and continuation requests returned live YouTube Music results.
- Against a live search response, the **Podcasts** filter returned show results and the **Episodes** filter returned episode results.
- Parser smoke checks confirmed podcast rows remain excluded from ordinary music-only search parsing unless the podcast path opts in.
- Local podcast-progress persistence and the dislike-store smoke checks passed.
- The built-in `--selftest` ran its local audio/parser invariants through the chart probe, then exited with code **14** because the live India Top 100 endpoint returned **71 playable tracks** while the test requires at least **80**. The complete self-test therefore did not finish. This is a live network/content threshold failure, not a compile failure.
- A successful podcast browse/search response is not an end-to-end audio-playback test.
- The Windows application and installer were not launched on a Windows machine in the build environment. Windows GUI, audio and installer runtime behaviour are not claimed as verified by that build run.

## Known limits

- Podcast search and discovery depend on YouTube Music's available data and can vary by region/account.
- Echo Music's Podcasts page is not a general-purpose RSS podcast directory.
- Followed shows, playback speed and episode progress remain local to this PC; there is no podcast progress sync between devices.
- Podcast progress is not sent as YouTube watchtime.
- Linux audio-device behaviour depends on the distribution and installed audio stack.

For the exact build checks and limitations, see [BUILD-REPORT-v2.0.6.md](BUILD-REPORT-v2.0.6.md).

---

**Made and maintained by V!SHNU · GPL-3.0**
