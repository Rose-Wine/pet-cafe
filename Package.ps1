# Run after compiling the Release configuration.
param([string]$Compiler = "$PSScriptRoot\tools\inno\tools\ISCC.exe")
$ErrorActionPreference = "Stop"
Push-Location $PSScriptRoot
try {
New-Item -ItemType Directory -Force tools,release | Out-Null
foreach($run in 'checks','demo'){
$mode = @()
if($run -eq 'demo'){ $mode = @('seed') }
$ErrorActionPreference="Stop"
$root=$PWD.Path
$stage=New-Item -ItemType Directory ("tools\test-"+[guid]::NewGuid().ToString("N").Substring(0,8))
Copy-Item src\bin\Release\Pet_Cafe.exe,src\bin\Release\Pet_Cafe.exe.config,src\bin\Release\System.Data.SQLite.dll,src\bin\Release\x86,src\bin\Release\x64 -Destination $stage -Recurse
Push-Location $stage
& "$env:windir\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /target:exe /platform:x86 /r:Pet_Cafe.exe /r:System.Data.SQLite.dll "$root\Check.cs"
if($LASTEXITCODE){throw 'test compile failed'}
& .\Check.exe "$root\Demo.sql" @mode
if($LASTEXITCODE){throw 'test failed'}
if($run -eq 'demo'){
    Copy-Item "$root\Portable.txt" README.txt
    $files = 'Pet_Cafe.exe','Pet_Cafe.exe.config','System.Data.SQLite.dll','x86','x64','Data','README.txt'
    Compress-Archive -LiteralPath $files -DestinationPath "$root\release\PetCafe-Portable.zip" -Force
}
Pop-Location
}
& $Compiler /Qp PetCafe.iss
if($LASTEXITCODE){throw 'Setup did not compile'}
Get-ChildItem release | Select-Object Name,Length
} finally { Set-Location $PSScriptRoot; Pop-Location }
