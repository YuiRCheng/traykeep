# Builds dist\AppTrayManager.exe with the C# compiler that ships with .NET Framework
# (csc.exe is present on every Windows 10/11 machine, nothing to install).
# The prebuilt src\HiderHook64.dll is embedded as a manifest resource named "HiderHook64.dll".
#
# Usage:
#   powershell -ExecutionPolicy Bypass -File .\build.ps1

$ErrorActionPreference = 'Stop'

$root   = Split-Path -Parent $MyInvocation.MyCommand.Path
$fw     = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$csc    = Join-Path $fw 'csc.exe'
if (-not (Test-Path -LiteralPath $csc)) { throw "csc.exe not found: $csc" }

$src    = Join-Path $root 'src'
$outDir = Join-Path $root 'dist'
if (-not (Test-Path -LiteralPath $outDir)) { New-Item -ItemType Directory -Path $outDir | Out-Null }
$out    = Join-Path $outDir 'AppTrayManager.exe'

$cscArgs = @(
    '-nologo', '-target:winexe', '-optimize+',
    "-out:$out",
    "-win32icon:$(Join-Path $src 'app.ico')",
    "-resource:$(Join-Path $src 'HiderHook64.dll'),HiderHook64.dll",
    '-r:System.dll',
    '-r:System.Core.dll',
    '-r:System.Windows.Forms.dll',
    '-r:System.Drawing.dll',
    '-r:System.Web.Extensions.dll',
    "-r:$(Join-Path $fw 'WPF\UIAutomationClient.dll')",
    "-r:$(Join-Path $fw 'WPF\UIAutomationTypes.dll')",
    "-r:$(Join-Path $fw 'WPF\WindowsBase.dll')",
    (Join-Path $src 'AppTrayManager.cs')
)

& $csc @cscArgs
if ($LASTEXITCODE -ne 0) { throw "csc failed with exit code $LASTEXITCODE" }
Write-Host "Built: $out"
