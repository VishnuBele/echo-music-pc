# Echo Music v2.0.7 for Linux (x86-64)

Echo Music is available as a Linux x86-64 archive with per-user install and uninstall scripts. The checked-in v2.0.7 Linux guide describes the release archive as framework-dependent and requests the **.NET 8 runtime**. The package build script defaults to self-contained output, and the installer checks for a `.self-contained` marker before deciding whether .NET is required. Because the release archive was not independently unpacked during this documentation check, let the installer make the final dependency check: if it reports that .NET 8 is missing, install the .NET 8 runtime and run the installer again.

The desktop also needs compatible Linux graphics and audio libraries. Audio uses ALSA's default output, commonly routed through PulseAudio or PipeWire. If startup reports `libasound.so.2` is missing, install the ALSA runtime (`libasound2` / `libasound2t64` on Debian or Ubuntu, or `alsa-lib` on Fedora or Arch).

## Download

Get **[EchoMusic-Linux-v2.0.7-x64.tar.gz](https://github.com/VishnuBele/echo-music-pc/releases/download/v2.0.7/EchoMusic-Linux-v2.0.7-x64.tar.gz)** from the [v2.0.7 Release](https://github.com/VishnuBele/echo-music-pc/releases/tag/v2.0.7).

## Install and launch

1. Extract `EchoMusic-Linux-v2.0.7-x64.tar.gz`.
2. Open a terminal in the extracted directory.
3. Run the installer:

   ```sh
   ./install.sh
   ```

4. Launch **Echo Music** from the applications menu, or run the executable directly from the extracted directory:

   ```sh
   ./EchoMusic
   ```

The installer works inside your user profile and does not require administrator privileges. It installs the application under `~/.local/opt/echo-music`, adds an application-menu entry and installs the Echo Music icon into the user's hicolor icon directory.

## Uninstall

Run the script from the extracted archive:

```sh
./uninstall.sh
```

The script removes the per-user app installation, application-menu entry and installed icon. User data in the platform's application-data directory is separate from the installation directory.

## Platform notes

- The package targets **Linux x86-64**, not ARM64.
- Linux runs in Guest Mode. Windows-only integrations, including Windows media-session controls and the optional Windows Google sign-in integration, are not included.
- Playlist source refresh is local to this installation; there is no Echo cloud account or cross-device Echo sync.
- Audio-device behaviour depends on the distribution and desktop audio stack.

Echo Music is maintained by **V!SHNU** and licensed under **GNU GPL-3.0**. See `LICENSE.txt` in the source repository for the full license and attribution.
