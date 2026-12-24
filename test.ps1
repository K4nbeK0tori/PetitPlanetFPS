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
    $initial = (Get-FileHash -LiteralPath $f).Hash
    $other = if ($start -eq 60) {240} else {60}
    try { [Block]::Change($f,$other,$backup,$start);throw "Missing backup accepted" } catch [IO.IOException] {}
    if ((Get-FileHash -LiteralPath $f).Hash -ne $initial) { throw "Unexpected write" }
    foreach ($fps in 60,240,240,60) {
         $expected = [Block]::Backup($f,$backup)
        if ($expected -ne $start -or [Block]::Inspect($f) -ne $start) {throw "Backup altered sample"}
        [Block]::Change($f,$fps,$backup,$expected)
        if ([Block]::Inspect($f) -ne $fps) { throw 'Mismatch' }
        Write-Output "$start -> $fps OK"
        $start = $fps
    }
    foreach ($fps in 60,240) {
        if ([Block]::Inspect((Join-Path $backup "6985709-$fps.bak")) -ne $fps) {throw 'Backup mismatch'}
    }
    try { [Block]::Change($f,240,$backup,220);throw "Changed sample accepted" } catch [IO.IOException] {}
    $original = Join-Path $backup "6985709-60.bak"
    [IO.File]::WriteAllBytes($original,[byte[]](1,2,3))
    try { [Block]::Change($f,240,$backup,60);throw "Bad backup accepted" } catch [IO.InvalidDataException] {}
    if ([Block]::Inspect($f) -ne 60) {throw "Unexpected write"}
    Write-Output "Missing, changed and corrupt backup checks OK"
    $bytes = [IO.File]::ReadAllBytes($f)
    $bytes[0] = $bytes[0] -bxor 1
    [IO.File]::WriteAllBytes($f,$bytes)
    $hash = (Get-FileHash -LiteralPath $f).Hash
    $rejected = $false
    try { $null = [Block]::Backup($f,$backup) } catch [IO.InvalidDataException] { $rejected = $true }
    if (!$rejected -or (Get-FileHash -LiteralPath $f).Hash -ne $hash) {throw 'Unexpected write'}
    Write-Output 'Backups and unknown version rejection OK'
} finally {
    if ((Resolve-Path -LiteralPath $dir).Path -eq $dir -and (Split-Path $dir -Leaf) -match '^PetitPlanetFPS-[0-9a-f]{32}$') {
        Remove-Item -LiteralPath $dir -Recurse -Force
    }
}

