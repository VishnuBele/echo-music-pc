# Echo Music v2.0.6 for Linux x86-64

The release archive is self-contained and includes the .NET runtime. Your desktop still needs compatible Linux graphics and audio libraries. Audio uses ALSA's default output, commonly routed through PulseAudio or PipeWire. If startup reports `libasound.so.2` is missing, install the ALSA runtime (`libasound2`/`libasound2t64` on Debian or Ubuntu, or `alsa-lib` on Fedora or Arch).

## Install and launch

1. Extract `EchoMusic-Linux-v2.0.6-x64.tar.gz`.
2. Run `./install.sh` from the extracted folder to install the app and desktop launcher.
3. Launch Echo Music from your applications menu, or run `~/.local/opt/echo-music/EchoMusic`.
4. To uninstall, run `~/.local/opt/echo-music/uninstall.sh`.

The installer can be run without installation by launching `./EchoMusic` directly from the extracted folder. Application data is stored in the platform-specific user data directory.
