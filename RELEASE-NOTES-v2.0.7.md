# Echo Music PC v2.0.7

**Best Part, imported-playlist auto-sync, stronger discovery exclusions and playback reliability.**

v2.0.7 adds a quick route to a track's likely highlight, refreshes linked Spotify and YouTube Music playlists, improves how blocked content is recognized across alternate uploads, and reworks podcast discovery around YouTube Music's desktop browse data.

## Best Part

- Added a **Best Part** action to the player controls for supported streamed tracks.
- The first source is YouTube's video engagement heatmap. The detector smooths the heatmap, compares it with a longer-term baseline and looks for a clear local rise rather than simply choosing the loudest absolute segment.
- If a usable heatmap peak is not available, timed lyrics can be checked for repeated lines as a chorus signal.
- A selected point is snapped close to a lyric line where possible, then the player seeks to it and refreshes the lyric view.
- The action is only shown when the heatmap or lyrics path produces a usable point. Local files are not eligible. Some tracks will not expose the required heatmap or lyrics, so the button is not guaranteed to appear for every song.
- Heatmap results are cached in memory by video ID. The service uses an eight-second request timeout and keeps a previous usable cached heatmap if a later refresh fails.

## Imported playlist auto-sync

### Supported source playlists

- Added `PlaylistSyncService` for supported Spotify playlist URLs and YouTube Music playlist URLs.
- Imported playlists store their original source URL and a per-playlist **Auto-sync** preference. Auto-sync defaults to enabled for eligible source playlists.
- On startup, Echo waits briefly, recovers/classifies legacy Spotify source IDs where possible, and refreshes eligible playlists in sequence. Startup refresh runs quietly; a manual refresh reports its result.
- The playlist More menu includes an **Auto-sync** toggle and **Refresh from Spotify** or **Refresh from YouTube Music** action.
- Echo-created playlists, Spotify album/track snapshots and unsupported source URLs are not treated as refreshable playlists.

### How refresh merges changes

- A source refresh fetches current source contents instead of reusing the ordinary cached import result.
- Matching source tracks are updated; new source tracks are appended; source-owned tracks that have disappeared are removed.
- Tracks added manually inside Echo and local-file entries are preserved, even when the source playlist no longer contains a matching item.
- Duplicate source IDs are collapsed during the merge.
- If the source returns no playable tracks, the saved playlist is not replaced with an empty list.
- `LastSyncedAt` and the playlist update timestamp are refreshed after a successful merge. The UI reports whether the playlist was already current or how many items were added/removed.
- Only one refresh task per playlist is run at a time. Refresh work is kept off the navigation path, so switching pages does not cancel an in-progress request.
- A YouTube 403/429 or related rate-limit response stops the remaining startup refresh sequence rather than repeatedly hitting the service.

### Legacy source classification

- Older Spotify import data could store a Spotify ID for albums or individual tracks in the same legacy field used by playlists.
- v2.0.7 checks those legacy IDs before making them refreshable. Confirmed playlists receive a source URL; non-playlist snapshots are not auto-synced.
- Legacy YouTube Music playlist IDs can be recovered from saved track playlist IDs when the playlist source label allows it.

## Content exclusions and search suggestions

- Track, album and artist exclusions now match by provider ID **or normalized name**. A different upload ID for a blocked title can therefore still be excluded by name.
- Artist matching handles combined collaborator labels such as a credited pair containing an already blocked artist.
- Search suggestions are checked against excluded names, in addition to the existing Home/search/radio discovery filtering.
- Exclusions are reversible from **Settings → Manage excluded content**. The player/track More menu retains the song, album and artist exclusion actions.
- When an exclusion changes, excluded queued tracks are removed and the active Home/search view can refresh to apply the new rule.
- The separate **Disliked Songs** collection from v2.0.6 is no longer part of the v2.0.7 store or UI. Persistent discovery filtering is handled through song/album/artist exclusions instead.

## Podcasts: desktop browse and parser rework

- Podcast discovery now tries YouTube Music's dedicated desktop browse endpoint first.
- If the direct podcast browse surface is unavailable or empty, Echo tries a podcast shelf from the Home browse response, then falls back to dedicated show and episode search requests.
- The Podcasts page renders the returned YouTube Music shelves, has a manual **Refresh** button and exposes **Load more podcasts** when a continuation token is available.
- Podcast show pages use dedicated parsing for their header, description, thumbnail, episode list, duration text and continuation token.
- Podcast episode rows are represented as episodes in the PC model and remain excluded from ordinary music-only parsing unless a podcast-specific parser is used.
- This remains YouTube Music-backed discovery, not a general-purpose RSS reader or independent podcast directory.

### Podcast behaviour changes from v2.0.6

- The v2.0.6 followed-show list, local **Continue listening** progress store, dismiss/resume controls and podcast-only playback-speed preference are not present in the v2.0.7 data model/UI.
- The separate Podcasts/Episodes chips are not present in the current main search filter row; podcast discovery is handled through the Podcasts page and its dedicated browse/search fallback.

## Playback stream resolution

- Reordered the player-profile cascade to prioritize full-file-capable clients before preview-limited profiles.
- On Windows, preview-capped IOS/iPadOS and legacy Android VR candidates are skipped. This avoids selecting a short, roughly 1 MiB preview stream when a full-file stream is available through another profile.
- Linux retains preview-capable candidates as a last resort because its pure-C# decoder path does not handle the same AAC fallback as Windows.
- Stream candidates are verified by fetching the initial byte range. Full-file candidates larger than the probe threshold also receive a tail-byte check, helping distinguish a full stream from a preview-capped response before the deck is accepted.
- Existing stream cache keys continue to distinguish codec preference, quality and strict codec requirements.

## InnerTube request recovery

- HTTP 5xx and 429 responses receive short increasing backoff delays before retry.
- A 403 response can first retry without sign-in cookies, then refresh visitor data on a subsequent attempt. This handles stale session/visitor identity cases without turning every server-side rejection into a false sign-in requirement.
- These retries improve resilience; they do not bypass YouTube access restrictions or guarantee availability.

## Desktop, appearance and settings

- Added **Nothing OLED Dark** and **Nothing Light** theme palettes.
- Added the **GTA 6** icon variant to the selectable app icon collection.
- Added a single-instance mutex/IPC startup path. A second launch forwards its startup arguments to the running app instead of intentionally creating another instance; the mutex closes the race while the first instance is starting.
- Reverb wet mix is clamped to the supported **0–65%** range while settings are loaded, including older saved values outside that range.

## Packages and published assets

The v2.0.7 GitHub Release was published on **24 December 2026** and currently contains these two assets:

| Package | Size | SHA-256 |
|---|---:|---|
| `EchoMusic-Setup-v2.0.7-x64.exe` | 100,490,799 bytes | `caab8ee747e7a7368bbcb57f47d76c12f3352d2a5068b961fbc582c3d3783db1` |
| `EchoMusic-Linux-v2.0.7-x64.tar.gz` | 44,781,360 bytes | `a8c40f9a6d53d489eda93294b809b5347926a5b9e1937d40732f197e89a71924` |

- Windows setup uses a custom Avalonia setup UI around an NSIS installation engine. It is per-user, self-contained and does not require administrator elevation. Microsoft Edge WebView2 Runtime remains a separate requirement for embedded web content.
- The Windows package is distributed unsigned unless a signing certificate is configured in the build environment. SmartScreen or antivirus reputation warnings may occur.
- The Linux installer checks for a `.self-contained` marker. If the marker is absent, it checks for the .NET 8 runtime before installing. See the build-report note below about the mismatch between the checked-in Linux guide and the build-script default.
- GitHub provides source archives for the tag; no separate source ZIP is attached as a release asset.

## Validation and known limits

- The v2.0.7 tag's source includes a `--selftest` harness with local assertions for Spotify match selection, content-exclusion matching, playlist sync merging, Best Part heatmap/lyrics logic, podcast parsing, reverb clamping and artwork sizing.
- No v2.0.7 self-test execution log or build report was present in the repository when these notes were prepared. The source assertions are therefore documented as test coverage, **not** as proof that the full self-test passed.
- No push-triggered GitHub Actions run was returned for the v2.0.7 release commit in the checked workflow-run query.
- YouTube Music/Spotify data, playlist refresh, podcast availability and stream playback remain dependent on provider responses, account state, network and region.
- The release binaries are published, but their GUI/audio runtime behaviour was not independently exercised as part of this documentation check.

See **[BUILD-REPORT-v2.0.7.md](BUILD-REPORT-v2.0.7.md)** for the source/release audit and verification scope.
