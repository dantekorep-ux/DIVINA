# DIVINA

A native Windows desktop companion inspired by Dynamic Island: a compact floating island, expandable controls, and a separate launcher.

## Projects
- `src/DIVINA.Island`: native WPF island for Windows 10/11.
- `src/DIVINA.Launcher`: native WPF launcher for install/launch/diagnostics.
- `.github/workflows/windows-ci.yml`: Windows build and publish pipeline.

## Build locally
Requires .NET 8 SDK on Windows:
```powershell
dotnet build DIVINA.sln -c Release
dotnet publish src/DIVINA.Island/DIVINA.Island.csproj -c Release -r win-x64 --self-contained true
dotnet publish src/DIVINA.Launcher/DIVINA.Launcher.csproj -c Release -r win-x64 --self-contained true
```

The first CI run is the authoritative compile check. Download its artifacts from GitHub Actions. This repository does not claim a tested binary until the workflow succeeds.

## Safety and scope
DIVINA uses documented Windows APIs and does not patch Explorer or system DLLs. Some integrations (notification access, startup, media metadata) require explicit user configuration and are staged for later releases.
