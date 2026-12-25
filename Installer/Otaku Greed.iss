; Inno Setup script for Otaku Greed.
; Build the solution in Release first, then compile this script with
; Inno Setup 6 or later (ISCC.exe "Otaku Greed.iss").
; The installer is written to Installer\Release.

#define AppName      "Otaku Greed"
#define AppPublisher "Golden Belt Otaku LLC"
#define AppExeName   "Otaku Greed.exe"
#define BuildDir     "..\Otaku Greed\bin\Release"
; The version is read from the built exe, so it follows AssemblyInfo.cs.
#define AppVersion   GetVersionNumbersString(BuildDir + "\" + AppExeName)

[Setup]
; AppId identifies this application to Windows. Do not change it between
; versions, or upgrades will install side by side instead of replacing.
AppId={{8E2B6C5A-3F47-4D19-9A6E-5C1D7B0F2A43}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
VersionInfoVersion={#AppVersion}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\{#AppExeName}
OutputDir=Release
OutputBaseFilename=Otaku Greed Setup {#AppVersion}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
; The optional JoyToKey profile copy goes to the Documents folder on purpose.
UsedUserAreasWarning=no
; .NET Framework 4.8.1 needs Windows 10 version 20H2 or later.
MinVersion=10.0.19042

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "joytokeyprofile"; Description: "Copy the buzzer profile to Documents\JoyToKey"; GroupDescription: "JoyToKey:"

[Files]
; The sounds and images are embedded in the exe, so these are the only files.
Source: "{#BuildDir}\{#AppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\{#AppExeName}.config"; DestDir: "{app}"; Flags: ignoreversion
; JoyToKey buzzer profile (Button 1 = the 1 key, Button 16 = the = key).
; A copy is always kept with the game. The optional second copy goes where
; JoyToKey looks for profiles; it never replaces an existing profile and is
; left in place on uninstall.
Source: "JoyToKey\Otaku Greed.cfg"; DestDir: "{app}\JoyToKey"; Flags: ignoreversion
Source: "JoyToKey\Otaku Greed.cfg"; DestDir: "{userdocs}\JoyToKey"; Tasks: joytokeyprofile; Flags: onlyifdoesntexist uninsneveruninstall

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{group}\{cm:UninstallProgram,{#AppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent

[Code]
const
  // "Release" value written by the .NET Framework 4.8.1 installer.
  DotNet481Release = 533320;

function IsDotNet481Installed(): Boolean;
var
  Release: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM,
    'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Release)
    and (Release >= DotNet481Release);
end;

function InitializeSetup(): Boolean;
begin
  Result := True;
  if not IsDotNet481Installed() then
  begin
    Result := MsgBox(
      '{#AppName} needs Microsoft .NET Framework 4.8.1, which was not found on this computer.' + #13#10 + #13#10 +
      'You can download it from https://dotnet.microsoft.com/download/dotnet-framework/net481' + #13#10 + #13#10 +
      'Install {#AppName} anyway?',
      mbConfirmation, MB_YESNO or MB_DEFBUTTON2) = IDYES;
  end;
end;
