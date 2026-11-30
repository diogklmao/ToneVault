$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'ToneVault.Desktop/ToneVault.Desktop.csproj'
$localSdk = Join-Path $PSScriptRoot '.dotnet/dotnet.exe'
$dotnet = if (Test-Path -LiteralPath $localSdk) { $localSdk } else { 'dotnet' }
$publish = Join-Path $PSScriptRoot 'ToneVault.Desktop/bin/windows-publish'
$distribution = Join-Path $PSScriptRoot 'dist'

& $dotnet publish $project -c Release -r win-x64 --self-contained true -o $publish `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true -p:DebugType=None -p:DebugSymbols=false
if ($LASTEXITCODE -ne 0) { throw 'Falhou a publicação do ToneVault.' }

New-Item -ItemType Directory -Path $distribution -Force | Out-Null
$executable = Join-Path $distribution 'ToneVault.exe'
Copy-Item -LiteralPath (Join-Path $publish 'ToneVault.Desktop.exe') -Destination $executable
Get-Item -LiteralPath $executable | Select-Object FullName, Length
