#define MyAppName "VibeWindows"
#define MyAppVersion "0.1.0"
#define MyAppPublisher "VibeWindows"
#define MyAppExeName "VibeWindows.exe"

[Setup]
AppId={{A4E54C1D-96B8-4D47-9D8B-7E81B6D1A6F3}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\VibeWindows
DefaultGroupName={#MyAppName}
UninstallDisplayIcon={app}\{#MyAppExeName}
OutputDir=..\installer-output
OutputBaseFilename=VibeWindows-Setup-{#MyAppVersion}-x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
CloseApplications=yes
RestartApplications=no
DisableProgramGroupPage=yes

[Languages]
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Создать ярлык на рабочем столе"; GroupDescription: "Дополнительные параметры:"; Flags: checkedonce

[Files]
Source: "..\publish\VibeWindows.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\VibeWindows"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\VibeWindows"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Запустить VibeWindows"; Flags: postinstall nowait skipifsilent

[UninstallDelete]
; User settings in %LOCALAPPDATA% are intentionally preserved on uninstall.
