[Setup]
AppId=PetCafe.Offline.Desktop
AppName=Pet Café
AppVersion=2.0.2
SetupIconFile=src\Resources\PetCafe.ico
DefaultDirName={localappdata}\Programs\PetCafe
DefaultGroupName=Pet Café
PrivilegesRequired=lowest
OutputDir=release
OutputBaseFilename=PetCafe-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\Pet_Cafe.exe
MinVersion=10.0
InfoBeforeFile=Installed.txt
[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; Flags: unchecked
[Files]
Source: "src\bin\Release\Pet_Cafe.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "src\bin\Release\Pet_Cafe.exe.config"; DestDir: "{app}"; Flags: ignoreversion
Source: "src\bin\Release\System.Data.SQLite.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "src\bin\Release\x86\SQLite.Interop.dll"; DestDir: "{app}\x86"; Flags: ignoreversion
Source: "src\bin\Release\x64\SQLite.Interop.dll"; DestDir: "{app}\x64"; Flags: ignoreversion
Source: "src\Resources\PetCafe.ico"; DestDir: "{app}"; Flags: ignoreversion
Source: "installed.flag"; DestDir: "{app}"; Flags: ignoreversion
Source: "Installed.txt"; DestDir: "{app}"; Flags: ignoreversion; AfterInstall: FinishLogin
[Icons]
Name: "{group}\Pet Café"; Filename: "{app}\Pet_Cafe.exe"; WorkingDir: "{app}"; IconFilename: "{app}\PetCafe.ico"
Name: "{userdesktop}\Pet Café"; Filename: "{app}\Pet_Cafe.exe"; WorkingDir: "{app}"; IconFilename: "{app}\PetCafe.ico"; Tasks: desktopicon
[Run]
Filename: "{app}\Pet_Cafe.exe"; Description: "Open Pet Café"; Flags: postinstall nowait skipifsilent
[Code]
function InitializeSetup(): Boolean;
begin
  Result := IsDotNetInstalled(net48, 0);
  if not Result then
    MsgBox('Pet Café requires Microsoft .NET Framework 4.8 or later. Install it and run setup again.', mbError, MB_OK);
end;

#include "Login.iss"

var
  LoginPath: String;
  PasswordPage: TInputQueryWizardPage;
  NewLogin: AnsiString;

procedure InitializeWizard();
begin
  LoginPath := ExpandConstant('{localappdata}\PetCafe\Data\login.dat');
  if not FileExists(LoginPath) then
  begin
    PasswordPage := CreateInputQueryPage(wpSelectTasks, 'Create your Pet Café password',
      'Use this password each time you open Pet Café.',
      'Choose a password for this Windows account. Keep it somewhere safe. Reinstalling preserves the password.');
    PasswordPage.Add('Password:', True);
    PasswordPage.Add('Confirm password:', True);
    PasswordPage.Edits[0].MaxLength := 256;
    PasswordPage.Edits[1].MaxLength := 256;
  end;
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;
  if PasswordPage = nil then Exit;
  if CurPageID <> PasswordPage.ID then Exit;
  Result := False;
  if Trim(PasswordPage.Values[0]) = '' then
    MsgBox('Please enter a password.', mbError, MB_OK)
  else if PasswordPage.Values[0] <> PasswordPage.Values[1] then
    MsgBox('The passwords do not match. Please try again.', mbError, MB_OK)
  else
    Result := True;
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';
  NewLogin := '';
  if FileExists(LoginPath) then Exit;
  if (PasswordPage = nil) or WizardSilent then
  begin
    Result := 'Run the interactive setup wizard to create your Pet Café password.';
    Exit;
  end;
  if (Trim(PasswordPage.Values[0]) = '') or (PasswordPage.Values[0] <> PasswordPage.Values[1]) then
  begin
    Result := 'Enter and confirm a password to continue.';
    Exit;
  end;
  NewLogin := MakeVerifier(PasswordPage.Values[0]);
  PasswordPage.Values[0] := '';
  PasswordPage.Values[1] := '';
end;

procedure FinishLogin();
begin
  if FileExists(LoginPath) then Exit;
  if not SaveNewLogin(LoginPath, NewLogin) then
    RaiseException('Could not save your password. Check write access to your local PetCafe data folder and run setup again.');
end;
