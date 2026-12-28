{ Match the existing .NET login.dat format: 16 random bytes and a 32-byte PBKDF2-SHA256 verifier. }
function BCryptOpenAlgorithmProvider(var Handle: THandle; Algorithm: String;
  ProviderName: THandle; Flags: Cardinal): Integer;
  external 'BCryptOpenAlgorithmProvider@bcrypt.dll stdcall';
function BCryptCloseAlgorithmProvider(Handle: THandle; Flags: Cardinal): Integer;
  external 'BCryptCloseAlgorithmProvider@bcrypt.dll stdcall';
function BCryptGenRandom(Handle: THandle; Buffer: AnsiString; Count, Flags: Cardinal): Integer;
  external 'BCryptGenRandom@bcrypt.dll stdcall';
function BCryptDeriveKeyPBKDF2(Handle: THandle; Password: AnsiString; PasswordLength: Cardinal;
  Salt: AnsiString; SaltLength: Cardinal; Iterations: Int64; Output: AnsiString;
  OutputLength, Flags: Cardinal): Integer;
  external 'BCryptDeriveKeyPBKDF2@bcrypt.dll stdcall';

function MakeVerifier(Value: String): AnsiString;
var
  Handle: THandle;
  Password, Salt, Key: AnsiString;
begin
  Password := UTF8Encode(Value);
  SetLength(Salt, 16);
  SetLength(Key, 32);
  if BCryptGenRandom(0, Salt, 16, 2) <> 0 then
    RaiseException('Windows could not generate a password salt.');
  if BCryptOpenAlgorithmProvider(Handle, 'SHA256', 0, 8) <> 0 then
    RaiseException('Windows could not initialize password protection.');
  try
    if BCryptDeriveKeyPBKDF2(Handle, Password, Length(Password), Salt, 16,
      600000, Key, 32, 0) <> 0 then
      RaiseException('Windows could not create the login.');
    Result := Salt + Key;
  finally
    BCryptCloseAlgorithmProvider(Handle, 0);
  end;
end;

function SaveNewLogin(Path: String; Verifier: AnsiString): Boolean;
var
  Temp: String;
begin
  Result := False;
  if (Length(Verifier) <> 48) or FileExists(Path) then Exit;
  if not ForceDirectories(ExtractFileDir(Path)) then Exit;
  Temp := Path + '.' + Copy(GetSHA256OfString(Verifier), 1, 24) + '.tmp';
  try
    if SaveStringToFile(Temp, Verifier, False) then
      Result := RenameFile(Temp, Path);
  finally
    if FileExists(Temp) then DeleteFile(Temp);
  end;
end;
