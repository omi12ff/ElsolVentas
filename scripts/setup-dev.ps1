Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

Write-Host "Restaurando paquetes..."
dotnet restore

Write-Host "Compilando solucion..."
dotnet build

$ef = Join-Path $env:USERPROFILE ".dotnet\tools\dotnet-ef.exe"
if (-not (Test-Path $ef)) {
    Write-Host "Instalando dotnet-ef..."
    dotnet tool install --global dotnet-ef --version 8.0.0
    $ef = Join-Path $env:USERPROFILE ".dotnet\tools\dotnet-ef.exe"
}

Write-Host "Aplicando migraciones..."
& $ef database update --project SalesBilling.Infrastructure --startup-project SalesBilling.Api

Write-Host "Entorno listo."
