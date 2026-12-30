#define AppName "DIVINA"
#ifndef AppVersion
  #define AppVersion "0.1.0"
#endif

[Setup]
AppId={{8E2B8D72-4C61-4A42-92C5-0E8D2A0F1001}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=DIVINA
DefaultDirName={localappdata}\Programs\DIVINA
DefaultGroupName=DIVINA
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\artifacts
OutputBaseFilename=DIVINA-Setup
UninstallDisplayIcon={app}\DIVINA.Launcher.exe
ArchitecturesInstallIn64BitMode=x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
Uninstallable=yes

[Files]
Source: "..\artifacts\Package\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Tasks]
Name: "desktopicon"; Description: "Создать ярлык на рабочем столе"; GroupDescription: "Дополнительные параметры:"

[Icons]
Name: "{autoprograms}\DIVINA"; Filename: "{app}\DIVINA.Launcher.exe"
Name: "{autodesktop}\DIVINA"; Filename: "{app}\DIVINA.Launcher.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\DIVINA.Launcher.exe"; Description: "Запустить DIVINA Launcher"; Flags: postinstall nowait skipifsilent
