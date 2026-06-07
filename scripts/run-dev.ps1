Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

Get-CimInstance Win32_Process |
    Where-Object { $_.Name -eq "dotnet.exe" -and $_.CommandLine -like "*GestorVentas*" } |
    ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }

$root = Resolve-Path "$PSScriptRoot\.."

Start-Process dotnet -ArgumentList "run --project SalesBilling.Api --launch-profile https" -WorkingDirectory $root -WindowStyle Hidden
Start-Process dotnet -ArgumentList "run --project SalesBilling.Client --launch-profile https" -WorkingDirectory $root -WindowStyle Hidden

Write-Host "API:     https://localhost:7100/swagger"
Write-Host "Blazor:  https://localhost:7200"
