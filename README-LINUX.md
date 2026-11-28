# Echo Music v2.0.6 for Linux (x86-64)

The v2.0.6 Linux archive is built as a **self-contained** package. It includes the .NET runtime, so a separate .NET 8 runtime installation is not required.

The desktop still needs its normal graphics and audio libraries. Audio is written to ALSA's default output; on common desktop systems that is routed through PulseAudio or PipeWire. If startup reports that `libasound.so.2` is missing, install the ALSA runtime (`libasound2` / `libasound2t64` on Debian or Ubuntu, or `alsa-lib` on Fedora or Arch).

This package is for **Linux x86-64**, not ARM64. The standard v2.0.6 build script uses `SELF_CONTAINED=true` by default; a framework-dependent build can be produced by setting it to `false` when building from source.

## Install

1. Download [EchoMusic-Linux-v2.0.6-x64.tar.gz](https://github.com/VishnuBele/echo-music-pc/releases/download/v2.0.6/EchoMusic-Linux-v2.0.6-x64.tar.gz) from the [v2.0.6 release](https://github.com/VishnuBele/echo-music-pc/releases/tag/v2.0.6).
2. Extract the archive.
3. Open a terminal in the extracted directory and run:

   ```sh
   chmod +x install.sh
   ./install.sh
   ```

4. Launch **Echo Music** from your applications menu, or run:

   ```sh
   ~/.local/opt/echo-music/EchoMusic
   ```

The installer works inside your user profile and does not require administrator privileges. It installs the application under `~/.local/opt/echo-music`, adds an application-menu entry and installs the Echo Music icon into the user's hicolor icon directory.

## Run without installing

The extracted package can also be launched directly:

```sh
./EchoMusic
```

## Uninstall

Run:

```sh
~/.local/opt/echo-music/uninstall.sh
```

This removes the per-user application installation, application-menu entry and installed icon. User data in the platform's application-data directory is separate from the installation directory.

## Platform notes

Linux runs in Guest Mode. Windows-only integrations—such as Windows media-session controls and the optional Windows Google sign-in integration—are not included. Podcast follows and resume progress are stored locally on this PC and are not synchronized with another device. Audio-device behaviour depends on the distribution and desktop audio stack.

Echo Music is maintained by **V!SHNU** and licensed under **GNU GPL-3.0**. See `LICENSE.txt` for the full license and attribution.
