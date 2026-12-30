# DIVINA

**A native Windows companion inspired by Dynamic Island.**

DIVINA is split into two Windows desktop applications: the floating Island and a separate Hub for launching, verifying, and repairing the installation.

## Current implementation

- **DIVINA Island** — compact top-centred floating pill, expandable control surface, Windows 11 Desktop Acrylic backdrop where supported, subtle transitions, and a 25-minute focus timer.
- **DIVINA Hub** — native WPF launcher with launch, package synchronization, SHA-256 verification, repair, and install-folder access.
- **Installer** — per-user Inno Setup package, no administrator privileges required.
- **CI** — Windows x64 build, self-contained publish, portable ZIP, and setup EXE.

## Screenshots

Screenshots will be added after the first successful Windows build and an actual desktop run. The repository does not use mockups as evidence of working software.

## Build

Requires .NET 8 SDK on Windows:

```powershell
dotnet restore DIVINA.sln
dotnet build DIVINA.sln -c Release --no-restore
dotnet publish src/DIVINA.Island/DIVINA.Island.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
dotnet publish src/DIVINA.Launcher/DIVINA.Launcher.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

## Roadmap

The current code is an early prototype, not a finished commercial release. Planned work includes Windows media-session controls, notification integration, system metrics, calendar/weather widgets, display-aware positioning, settings, startup behavior, and a documented extension model.

DIVINA uses documented Windows APIs and does not patch Explorer or system DLLs. Acrylic is requested through DWM on supported Windows 11 builds; unsupported systems retain the app's dark fallback surface.
