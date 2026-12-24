param(
    [Parameter(Mandatory=$true)][ValidatePattern('^[0-9A-Fa-f]{40}$')][string]$Thumbprint,
    [Parameter(Mandatory=$true)][ValidatePattern('^https?://')][string]$TimestampUrl
)
$ErrorActionPreference = 'Stop'
$cert = Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert | Where-Object Thumbprint -eq $Thumbprint
if (!$cert -or !$cert.HasPrivateKey -or !(Test-Certificate -Cert $cert -Policy Authenticode)) {
    throw 'A trusted code signing certificate and private key are required.'
}
$exe = Join-Path $PSScriptRoot 'PetitPlanetFPS.exe'
$tool = (Get-Command signtool.exe -CommandType Application -ErrorAction Stop).Source
& $tool sign /sha1 $Thumbprint /fd SHA256 /tr $TimestampUrl /td SHA256 $exe
if ($LASTEXITCODE) {throw 'Signing failed'}
& $tool verify /pa /all /v $exe
if ($LASTEXITCODE) {throw 'Verification failed'}
$sig = Get-AuthenticodeSignature -LiteralPath $exe
if ($sig.Status -ne 'Valid' -or $sig.SignerCertificate.Thumbprint -ne $Thumbprint -or !$sig.TimeStamperCertificate) {throw 'Unexpected signature or missing timestamp'}
Get-FileHash -LiteralPath $exe
