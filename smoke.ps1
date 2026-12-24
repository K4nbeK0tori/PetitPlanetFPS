$ErrorActionPreference = 'Stop'
$exe = Join-Path $PSScriptRoot 'PetitPlanetFPS.exe'
$asm = [Reflection.Assembly]::LoadFrom($exe)
foreach ($key in 'Logo','Icon') {
    if ($key -notin $asm.GetManifestResourceNames()) { throw "Missing $key" }
}
$dir = Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($dir)
$file = Join-Path $dir 'sample.blk'
try {
    [IO.File]::WriteAllBytes($file, [byte[]]::new(7793779))
    $before = (Get-FileHash $file).Hash
    try { [Block]::Backup($file,$dir); throw 'Unexpected backup' } catch [IO.InvalidDataException] {}
    try { [Block]::Change($file,240,$dir,60); throw 'Unexpected write' } catch [IO.InvalidDataException] {}
    if ((Get-FileHash $file).Hash -ne $before) {throw 'Unknown file was modified'}
} finally {
    [IO.File]::Delete($file)
    [IO.Directory]::Delete($dir)
}
