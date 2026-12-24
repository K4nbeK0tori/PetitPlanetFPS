param([Parameter(Mandatory=$true)][string]$Sample)
$ErrorActionPreference = 'Stop'
[void][Reflection.Assembly]::LoadFrom((Join-Path $PSScriptRoot 'PetitPlanetFPS.exe'))
$dir = Join-Path ([IO.Path]::GetTempPath()) ('PetitPlanetFPS-' + [guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($dir)
$f = Join-Path $dir '00000062.blk'
$backup = Join-Path $dir 'Backups'
try {
    Copy-Item -LiteralPath $Sample -Destination $f
    $start = [Block]::Inspect($f)
    foreach ($fps in 60,240,240,60) {
        [Block]::Change($f,$fps,$backup)
        if ([Block]::Inspect($f) -ne $fps) { throw 'Mismatch' }
        Write-Output "$start -> $fps OK"
        $start = $fps
    }
    foreach ($fps in 60,240) {
        if ([Block]::Inspect((Join-Path $backup "6985709-$fps.bak")) -ne $fps) {throw 'Backup mismatch'}
    }
    $bytes = [IO.File]::ReadAllBytes($f)
    $bytes[0] = $bytes[0] -bxor 1
    [IO.File]::WriteAllBytes($f,$bytes)
    $hash = (Get-FileHash -LiteralPath $f).Hash
    $rejected = $false
    try { [Block]::Change($f,240,$backup) } catch [IO.InvalidDataException] { $rejected = $true }
    if (!$rejected -or (Get-FileHash -LiteralPath $f).Hash -ne $hash) {throw 'Unexpected write'}
    Write-Output 'Backups and unknown version rejection OK'
} finally {
    if ((Resolve-Path -LiteralPath $dir).Path -eq $dir -and (Split-Path $dir -Leaf) -match '^PetitPlanetFPS-[0-9a-f]{32}$') {
        Remove-Item -LiteralPath $dir -Recurse -Force
    }
}
