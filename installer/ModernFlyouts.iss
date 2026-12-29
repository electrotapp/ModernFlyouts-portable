#define MyAppName "ModernFlyouts"
#define MyAppVersion "0.11.1"
#define MyAppPublisher "electrotapp"
#define MyAppURL "https://github.com/electrotapp/ModernFlyouts-portable"
#define MyAppExeName "ModernFlyouts.exe"

[Setup]
AppId={{8F7B2F4E-3B1C-4D2A-9F6E-7A5C1D8E2B40}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} Portable {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}/releases
AppUpdatesURL={#MyAppURL}/releases
VersionInfoVersion=0.11.1.0
VersionInfoProductVersion=0.11.1
VersionInfoCompany={#MyAppPublisher}
VersionInfoDescription={#MyAppName} Portable installer
VersionInfoProductName={#MyAppName} Portable
VersionInfoCopyright=ModernFlyouts Community
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.17763
OutputDir=..\artifacts
OutputBaseFilename=ModernFlyouts_0.11.1_x64_Setup
SetupIconFile=..\ModernFlyouts\Assets\Logo.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName} Portable {#MyAppVersion}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
CloseApplications=yes
LicenseFile=..\LICENSE
InfoAfterFile=..\artifacts\portable-stage\README.txt

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked
Name: "startupicon"; Description: "Start {#MyAppName} when Windows starts"; GroupDescription: "Startup:"; Flags: unchecked

[Files]
Source: "..\artifacts\portable-stage\ModernFlyouts.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\artifacts\portable-stage\ModernFlyouts.dll.config"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\artifacts\portable-stage\README.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon
Name: "{userstartup}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: startupicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch {#MyAppName}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: files; Name: "{app}\settings.json"
Type: files; Name: "{app}\settings.json.tmp"
Type: files; Name: "{app}\startup.log"
