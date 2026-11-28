# Echo Music PC v2.0.6

## This update

- Removed the unsupported pairing, playback-handoff, remote-control, and cross-device-sync integration from the PC app.
- Added **Podcasts** and **Episodes** filters to the existing search page, using YouTube Music's podcast search filters. Podcast shows open their show page; episode rows use the normal playback queue.
- Changed Podcasts discovery so **Explore shows** is one compact horizontal row by default, with a chevron to expand/collapse the full list.
- Replaced the Podcasts navigation waveform with a microphone-style podcast icon so it is visually distinct from Equalizer and Wrapped.
- Rewrote the Podcasts page subtitle to describe discovery/listening rather than storage details.
- Removed manual **Load more podcasts** and **Load more episodes** buttons. Additional discovery/show pages now load gradually when scrolling near the end.

Previously added features retained without changes include the proper vector dislike control and its persisted local behavior, podcast follow/resume state and playback options, and the Hall Reverb Wet Mix range up to 65%.

## Podcast/search behavior and limits

- Podcast search uses separate **Podcasts** (shows) and **Episodes** filters; the **All** filter can also show podcast results when YouTube Music returns them.
- Follow a show from its page. Continue listening and playback speed/progress remain on this PC.
- Progress is not sent as YouTube watchtime and is not synchronized to another device.
- Results and playback rely on YouTube Music availability and may vary by region/account. This is not a general-purpose podcast directory or RSS reader.

## Installation artifacts

- `EchoMusic-Setup-v2.0.6-x64.exe` — per-user Windows x64 installer; WebView2 Runtime remains required for embedded sign-in/web content. Installer is unsigned, so Windows SmartScreen may show a warning.
- `EchoMusic-Linux-v2.0.6-x64.tar.gz` — self-contained Linux x64 archive with install/uninstall scripts.
- `EchoMusic-PC-v2.0.6-source.zip` — source package.
