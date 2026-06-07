param(
    [string]$Configuration = "Release"
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$root = Resolve-Path "$PSScriptRoot\.."
$artifacts = Join-Path $root "artifacts"

if (Test-Path $artifacts) {
    Remove-Item -LiteralPath $artifacts -Recurse -Force
}

New-Item -ItemType Directory -Force $artifacts | Out-Null

dotnet publish (Join-Path $root "SalesBilling.Api") -c $Configuration -o (Join-Path $artifacts "api")
dotnet publish (Join-Path $root "SalesBilling.Client") -c $Configuration -o (Join-Path $artifacts "client")

Write-Host "Publicacion creada en: $artifacts"
