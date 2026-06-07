param(
    [string]$ApiUrl = "http://localhost:5100",
    [string]$Email = "admin@salesbilling.local",
    [string]$Password = "Admin123*"
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Invoke-CheckedGet {
    param(
        [string]$Uri,
        [hashtable]$Headers = @{}
    )

    Write-Host "GET $Uri"
    Invoke-RestMethod -Uri $Uri -Headers $Headers -Method Get | Out-Null
}

$loginBody = @{
    email = $Email
    password = $Password
} | ConvertTo-Json

Write-Host "Probando salud de API..."
Invoke-CheckedGet "$ApiUrl/api/health"

Write-Host "Probando login..."
$login = Invoke-RestMethod -Uri "$ApiUrl/api/Auth/login" -Method Post -Body $loginBody -ContentType "application/json"
$headers = @{ Authorization = "Bearer $($login.data.token)" }

Invoke-CheckedGet "$ApiUrl/api/Dashboard" $headers
Invoke-CheckedGet "$ApiUrl/api/Clientes" $headers
Invoke-CheckedGet "$ApiUrl/api/Productos" $headers
Invoke-CheckedGet "$ApiUrl/api/Categorias" $headers
Invoke-CheckedGet "$ApiUrl/api/Ventas" $headers
Invoke-CheckedGet "$ApiUrl/api/Facturas" $headers
Invoke-CheckedGet "$ApiUrl/api/Reportes/ventas" $headers
Invoke-CheckedGet "$ApiUrl/api/Inventario/movimientos" $headers

Write-Host "Smoke test OK."
