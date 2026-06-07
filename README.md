# El Sol

Sistema web full stack de ventas, facturacion, inventario y reportes construido con ASP.NET Core Web API, Entity Framework Core, SQL Server y Blazor WebAssembly.

> Nombre tecnico interno: `SalesBilling`.

## Modulos

- Autenticacion JWT con roles `Administrador` y `Vendedor`.
- CRUD de clientes.
- CRUD de productos y categorias.
- Registro de ventas con multiples productos, calculo automatico de subtotal, IVA, descuento y total.
- Control de stock y movimientos de inventario.
- Facturacion con PDF, cambio de estado y anulacion con reposicion de stock.
- Dashboard con total vendido, ventas, clientes, productos, facturas y bajo stock.
- Reportes por fecha, cliente, producto, dia y mes, con exportacion PDF y CSV compatible con Excel.

## Estructura

- `SalesBilling.Api`: API REST, Swagger, JWT, CORS y middleware de errores.
- `SalesBilling.Application`: contratos, DTOs, servicios y reglas de negocio.
- `SalesBilling.Domain`: entidades del negocio.
- `SalesBilling.Infrastructure`: EF Core, SQL Server, DbContext, migraciones, repositorios y seed data.
- `SalesBilling.Client`: frontend Blazor WebAssembly.
- `scripts`: comandos utiles de setup, ejecucion, pruebas y publicacion.
- `docs`: notas de entrega y capturas sugeridas.

## Requisitos

- .NET SDK 8 o superior.
- SQL Server LocalDB o SQL Server Express.
- Visual Studio Code o Visual Studio.

## Configuracion

La cadena por defecto esta en `SalesBilling.Api/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=SalesBillingDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

## Instalacion rapida

Desde la carpeta del proyecto:

```powershell
.\scripts\setup-dev.ps1
```

Ese script restaura paquetes, compila, instala `dotnet-ef` si hace falta y aplica migraciones.

## Ejecutar

```powershell
.\scripts\run-dev.ps1
```

URLs principales:

- API Swagger: `https://localhost:7100/swagger`
- Blazor: `https://localhost:7200`

## Usuarios demo

- Administrador: `admin@salesbilling.local` / `Admin123*`
- Vendedor: `vendedor@salesbilling.local` / `Vendedor123*`

## Prueba basica

Con la API corriendo en `http://localhost:5100`:

```powershell
.\scripts\test-smoke.ps1
```

Valida login y endpoints principales: dashboard, clientes, productos, categorias, ventas, facturas, reportes e inventario.

## Migraciones manuales

```powershell
$ef = "$env:USERPROFILE\.dotnet\tools\dotnet-ef.exe"
& $ef migrations add NombreMigracion --project SalesBilling.Infrastructure --startup-project SalesBilling.Api --output-dir Data/Migrations
& $ef database update --project SalesBilling.Infrastructure --startup-project SalesBilling.Api
```

## Publicacion

```powershell
.\scripts\publish.ps1
```

Genera salida en `artifacts/api` y `artifacts/client`.

## Subir a GitHub

Si ya creaste un repositorio vacio en GitHub, copia su URL y ejecuta:

```powershell
git remote add origin https://github.com/TU_USUARIO/TU_REPOSITORIO.git
git branch -M main
git push -u origin main
```

Si GitHub te pide autenticacion, usa tu cuenta y un token personal.

## Capturas

Ver `docs/CAPTURAS.md` para la lista sugerida de pantallas a documentar.
