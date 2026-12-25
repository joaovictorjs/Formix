#ifndef AppName
  #define AppName "Formix"
#endif
#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif
#ifndef AppNumericVersion
  #define AppNumericVersion "1.0.0.0"
#endif
#ifndef AppPublisher
  #define AppPublisher "Formix"
#endif
#ifndef AppExeName
  #define AppExeName "Formix.exe"
#endif
#ifndef AppAssocExt
  #define AppAssocExt ".formix"
#endif
#ifndef AppAssocKey
  #define AppAssocKey "FormixFile.formix"
#endif
#ifndef AppArch
  #define AppArch "x64"
#endif
#ifndef PublishDir
  #error PublishDir must be defined (for example: /DPublishDir=..\src\bin\Release\net11.0\win-x64\publish)
#endif
#ifndef OutputDir
  #define OutputDir "..\artifacts\installer"
#endif
#ifndef OutputBaseFilename
  #define OutputBaseFilename AppName + "-" + AppVersion + "-win-" + AppArch + "-Setup"
#endif
#ifndef SetupIconFile
  #define SetupIconFile "..\src\Assets\avalonia-logo.ico"
#endif

[Setup]
AppId={{9B65ADD5-BA9E-47F3-BA9E-617D1BF112C1}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\{#AppName}
UninstallDisplayName={#AppName} {#AppVersion}
UninstallDisplayIcon={app}\{#AppExeName}
VersionInfoVersion={#AppNumericVersion}
VersionInfoTextVersion={#AppVersion}
VersionInfoProductName={#AppName}
VersionInfoProductVersion={#AppNumericVersion}
VersionInfoProductTextVersion={#AppVersion}
#if AppArch == "arm64"
ArchitecturesAllowed=arm64
ArchitecturesInstallIn64BitMode=arm64
#elif AppArch == "x64"
  #if VER >= EncodeVer(6, 3, 0, 0)
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
  #else
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
  #endif
#endif
ChangesAssociations=yes
ChangesEnvironment=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
ShowLanguageDialog=auto
OutputDir={#OutputDir}
OutputBaseFilename={#OutputBaseFilename}
SetupIconFile={#SetupIconFile}
SolidCompression=yes
Compression=lzma2
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[CustomMessages]
FileAssocDescription=Formix File
brazilianportuguese.FileAssocDescription=Arquivo Formix

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Registry]
Root: HKA; Subkey: "Software\Classes\{#AppAssocExt}"; ValueType: string; ValueName: ""; ValueData: "{#AppAssocKey}"; Flags: uninsdeletevalue uninsdeletekeyifempty
Root: HKA; Subkey: "Software\Classes\{#AppAssocExt}\OpenWithProgids"; ValueType: string; ValueName: "{#AppAssocKey}"; ValueData: ""; Flags: uninsdeletevalue uninsdeletekeyifempty
Root: HKA; Subkey: "Software\Classes\{#AppAssocKey}"; ValueType: string; ValueName: ""; ValueData: "{cm:FileAssocDescription}"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\Classes\{#AppAssocKey}\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\{#AppExeName},0"
Root: HKA; Subkey: "Software\Classes\{#AppAssocKey}\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#AppExeName}"" ""%1"""

[Run]
Filename: "{app}\{#AppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(AppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
procedure GetPathRegistryLocation(out RootKey: Integer; out SubKeyName: string);
begin
  if IsAdminInstallMode then
  begin
    RootKey := HKEY_LOCAL_MACHINE;
    SubKeyName := 'SYSTEM\CurrentControlSet\Control\Session Manager\Environment';
  end
  else
  begin
    RootKey := HKEY_CURRENT_USER;
    SubKeyName := 'Environment';
  end;
end;

function PathContainsEntry(const PathValue, TargetDir: string): Boolean;
var
  Remaining, Entry: string;
  SepPos: Integer;
begin
  Result := False;
  Remaining := PathValue;

  while Remaining <> '' do
  begin
    SepPos := Pos(';', Remaining);
    if SepPos > 0 then
    begin
      Entry := Copy(Remaining, 1, SepPos - 1);
      Delete(Remaining, 1, SepPos);
    end
    else
    begin
      Entry := Remaining;
      Remaining := '';
    end;

    Entry := RemoveBackslashUnlessRoot(Trim(Entry));
    if (Entry <> '') and (CompareText(Entry, TargetDir) = 0) then
    begin
      Result := True;
      Exit;
    end;
  end;
end;

procedure AddAppToPath(const AppDir: string);
var
  RootKey: Integer;
  SubKeyName, TargetDir, CurrentPath, NewPath: string;
begin
  TargetDir := RemoveBackslashUnlessRoot(Trim(AppDir));
  if TargetDir = '' then
    Exit;

  GetPathRegistryLocation(RootKey, SubKeyName);

  if not RegQueryStringValue(RootKey, SubKeyName, 'Path', CurrentPath) then
    CurrentPath := '';

  if PathContainsEntry(CurrentPath, TargetDir) then
    Exit;

  if Trim(CurrentPath) = '' then
    NewPath := TargetDir
  else if CurrentPath[Length(CurrentPath)] = ';' then
    NewPath := CurrentPath + TargetDir
  else
    NewPath := CurrentPath + ';' + TargetDir;

  if not RegWriteExpandStringValue(RootKey, SubKeyName, 'Path', NewPath) then
    Log('Failed to add "' + TargetDir + '" to PATH.');
end;

procedure RemoveAppFromPath(const AppDir: string);
var
  RootKey: Integer;
  SubKeyName, TargetDir, CurrentPath, Remaining, RawEntry, NormalizedEntry, NewPath: string;
  SepPos: Integer;
  Changed: Boolean;
begin
  TargetDir := RemoveBackslashUnlessRoot(Trim(AppDir));
  if TargetDir = '' then
    Exit;

  GetPathRegistryLocation(RootKey, SubKeyName);

  if not RegQueryStringValue(RootKey, SubKeyName, 'Path', CurrentPath) then
    Exit;

  Remaining := CurrentPath;
  NewPath := '';
  Changed := False;

  while Remaining <> '' do
  begin
    SepPos := Pos(';', Remaining);
    if SepPos > 0 then
    begin
      RawEntry := Copy(Remaining, 1, SepPos - 1);
      Delete(Remaining, 1, SepPos);
    end
    else
    begin
      RawEntry := Remaining;
      Remaining := '';
    end;

    NormalizedEntry := RemoveBackslashUnlessRoot(Trim(RawEntry));
    if (NormalizedEntry <> '') and (CompareText(NormalizedEntry, TargetDir) = 0) then
    begin
      Changed := True;
    end
    else if Trim(RawEntry) <> '' then
    begin
      if NewPath <> '' then
        NewPath := NewPath + ';';
      NewPath := NewPath + RawEntry;
    end;
  end;

  if not Changed then
    Exit;

  if (NewPath = '') and (not IsAdminInstallMode) then
    RegDeleteValue(RootKey, SubKeyName, 'Path')
  else if not RegWriteExpandStringValue(RootKey, SubKeyName, 'Path', NewPath) then
    Log('Failed to remove "' + TargetDir + '" from PATH.');
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
    AddAppToPath(ExpandConstant('{app}'));
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usPostUninstall then
    RemoveAppFromPath(ExpandConstant('{app}'));
end;
