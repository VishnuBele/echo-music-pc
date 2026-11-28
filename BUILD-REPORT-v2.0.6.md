# Echo Music PC v2.0.6 — build and verification

## Deliverables

- Windows setup: `EchoMusic-Setup-v2.0.6-x64.exe` (per-user NSIS/Avalonia setup; unsigned).
- Linux x64: `EchoMusic-Linux-v2.0.6-x64.tar.gz` (self-contained .NET app with install/uninstall scripts).
- Source: `EchoMusic-PC-v2.0.6-source.zip`.

## Verification

- Release build completed with 0 warnings and 0 errors.
- Podcast chip discovery, show browsing, and continuation requests returned live YouTube Music results.
- Against a live search response, the new **Podcasts** filter returned show results and the **Episodes** filter returned episode results. The parser smoke fixture also confirmed podcast rows remain excluded from ordinary music-only search parsing.
- Existing local podcast progress persistence and dislike store smoke checks passed.
- The built-in `--selftest` ran its local audio/parser invariants successfully through the chart probe, then exited with code 14 because the live India Top 100 endpoint returned 71 playable tracks while that test requires at least 80. This is a network/content threshold failure, not a failed compile; the full self-test did not complete.

## Limits

- Network data and availability depend on YouTube Music, account, and region. A successful browse/search is not an end-to-end audio-playback test.
- The Windows app/installer was built in the sandbox but not launched on a Windows machine; Windows GUI/audio and installer runtime behavior are therefore not claimed as tested.
- Podcast progress remains local to this PC; YouTube watchtime reporting and device-to-device podcast-progress sync are not implemented.
