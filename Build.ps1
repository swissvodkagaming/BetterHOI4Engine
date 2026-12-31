# Compile offline with the .NET 8 SDK and Windows .NET Framework 4.8 assemblies.
[CmdletBinding()]
param([switch]$Tests,[string]$SdkVersion)
$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$sdk=dotnet --list-sdks | Where-Object {$_ -match '^8\.\d+\.\d+ \[' -and (!$SdkVersion -or $_.StartsWith("$SdkVersion "))} | Select-Object -Last 1
if(!$sdk){throw 'Install the .NET 8 SDK to build.'}
$parts=$sdk -split ' \['
$csc=Join-Path $parts[1].TrimEnd(']') "$($parts[0])\Roslyn\bincore\csc.dll"
$refs='mscorlib','System','System.Core','System.Windows.Forms','System.Drawing','Microsoft.CSharp' | ForEach-Object {"/reference:$fx\$_.dll"}
$flags=@('/nologo','/noconfig','/nostdlib+','/deterministic+','/debug-','/optimize+','/platform:x64','/langversion:7.3','/warnaserror+','/utf8output')
$files='Data.cs','Engine.cs','Fleet.cs','Cores.cs','Update.cs'
if($Tests) {
    & dotnet $csc @flags @refs /target:exe /out:Tests.exe @files Tests.cs
} else {
    & dotnet $csc @flags @refs /target:winexe /out:setup.exe @files Setup.cs
}
if($LASTEXITCODE){throw 'Build failed'}
