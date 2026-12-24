$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
& $csc /nologo /codepage:65001 /target:winexe /optimize+ /win32icon:planet.ico /resource:logo.png,Logo /resource:planet.ico,Icon /out:PetitPlanetFPS.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll Main.cs
if ($LASTEXITCODE) { throw 'Compilation failed' }
Get-FileHash -LiteralPath .\PetitPlanetFPS.exe

