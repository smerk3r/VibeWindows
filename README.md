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

## Windows installer

GitHub Actions publishes exactly one downloadable file: `VibeWindows-Setup-0.1.0-x64.exe`.

The installer:
- Lets you choose the installation folder (default: `C:\\Program Files\\VibeWindows`).
- Adds VibeWindows to the Start menu.
- Offers a desktop shortcut (selected by default).
- Registers VibeWindows in **Settings → Apps → Installed apps** and **Control Panel → Programs and Features**.
- Provides a standard **Uninstall** entry in Windows.
- Preserves personal settings in `%LOCALAPPDATA%\\VibeWindows` when uninstalling.

Download the single installer from **GitHub → Actions → latest successful run → Artifacts → VibeWindows-Setup**. There is no separate portable download.

## Performance-first design

VibeWindows is intentionally a small native WPF application. It does not embed a browser, continuously animate, poll CPU/GPU sensors, capture the screen, or make network requests. The clock refreshes every 15 seconds and fullscreen detection runs every 2 seconds at background dispatcher priority. When a fullscreen app is detected, the island hides itself.

No overlay can guarantee zero impact or appear over every exclusive-fullscreen game. For the smoothest gameplay, VibeWindows hides while another app occupies the full monitor. Actual resource use depends on Windows, drivers, display scaling, and the machine.

## Build manually

Requirements: Windows 10/11, .NET 8 SDK and Inno Setup 6.

```powershell
dotnet publish VibeWindows.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
& "${env:ProgramFiles(x86)}\\Inno Setup 6\\ISCC.exe" "installer\\VibeWindows.iss"
```

## Controls

- Hover the island to expand it.
- Move the pointer away to collapse it.
- Press `Ctrl + Alt + V` to show or hide it.
- Right-click the tray icon for visibility and exit controls.
- Click **Настройки** to toggle fullscreen auto-hide.

## License

MIT.
