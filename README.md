# DIVINA

DIVINA is a native Windows desktop companion inspired by Dynamic Island, built as two separate WPF applications.

## Projects

- `src/DIVINA.Island`: compact floating island with an expandable control surface and a 25-minute focus session.
- `src/DIVINA.Launcher`: launcher with launch, SHA-256 verification, repair, and installed-copy synchronization.
- `installer/DIVINA.iss`: per-user Windows installer definition.
- `.github/workflows/windows-ci.yml`: Windows build, publish, packaging, and installer pipeline.

## Build locally

Requires the .NET 8 SDK on Windows:

```powershell
dotnet restore DIVINA.sln
dotnet build DIVINA.sln -c Release --no-restore
dotnet publish src/DIVINA.Island/DIVINA.Island.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
dotnet publish src/DIVINA.Launcher/DIVINA.Launcher.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The Windows CI workflow is the authoritative compile check. A release binary is considered verified only after the workflow succeeds and its artifacts are available.

## Current scope

The current repository is an early foundation, not a finished commercial release. Media-session integration, real Windows notification integration, system metrics, weather, calendar, plugin APIs, and voice control are not implemented yet.

DIVINA is intended to use documented Windows APIs. It does not patch Explorer or system DLLs.
