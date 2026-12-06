# VibeWindows

A lightweight Dynamic Island-inspired desktop companion for Windows 10 and 11.

## Features

- Compact floating island with a clean dark / violet interface.
- Expands on hover with a short, one-shot animation.
- Clock and a simple five-minute timer.
- Focus-mode indicator.
- System-tray menu and `Ctrl + Alt + V` visibility shortcut.
- Automatically hides over fullscreen applications (including games).
- Saves settings under `%LOCALAPPDATA%\\VibeWindows\\settings.json`.
- No ads, telemetry, analytics, network calls, or embedded browser.

## Performance-first design

VibeWindows is intentionally a small native WPF application. It does not embed a browser, continuously animate, poll CPU/GPU sensors, capture the screen, or make network requests. The clock refreshes every 15 seconds and fullscreen detection runs every 2 seconds at background dispatcher priority. When a fullscreen app is detected, the island hides itself.

No overlay can guarantee zero impact or appear over every exclusive-fullscreen game. For the smoothest gameplay, VibeWindows hides while another app occupies the full monitor. Actual resource use depends on Windows, drivers, display scaling, and the machine.

## Build

Requirements: Windows 10/11 and the .NET 8 SDK.

```powershell
dotnet restore
dotnet run -c Release
```

Create a self-contained single-file build:

```powershell
dotnet publish VibeWindows.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

GitHub Actions builds the portable app on every push. Download it from **Actions → latest workflow run → Artifacts**.

## Controls

- Hover the island to expand it.
- Move the pointer away to collapse it.
- Press `Ctrl + Alt + V` to show or hide it.
- Right-click the tray icon for visibility and exit controls.
- Click **Настройки** to toggle fullscreen auto-hide.

## License

MIT.