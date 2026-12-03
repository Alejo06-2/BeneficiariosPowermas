# Gestión de Beneficiarios

Sistema de registro de beneficiarios para un programa social multipaís.

## Estructura

| Ruta | Responsabilidad |
| --- | --- |
| `Beneficiarios/Beneficiarios.Domain` | Entidades y reglas de negocio independientes de ASP.NET y SQL Server. |
| `Beneficiarios/Beneficiarios.Application` | Casos de uso y contratos de persistencia. |
| `Beneficiarios/Beneficiarios.Infrastructure` | Adaptadores de persistencia para Dapper y SQL Server. |
| `Beneficiarios/Beneficiarios` | API ASP.NET Core y punto de configuración de dependencias. |
| `Beneficiarios/Beneficiarios.Tests` | Pruebas unitarias del backend. |
| `BeneficiariosFront/src` | Configuración de la app, funcionalidades y código compartido. |
| `database/` | Esquema de SQL Server, catálogo de documentos de ejemplo y procedimientos almacenados. |

Application depende de Domain. Infrastructure implementa los contratos de Application. La API compone las dependencias al iniciar.

## Preparar la base de datos

Si usas `sqlcmd`, puedes crear la base, cargar el catálogo e instalar los procedimientos en un paso. Ejecuta este comando desde la raíz del proyecto y ajusta el nombre de la instancia si es distinto.

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -b -f i:65001 -i 'database/00_inicializar.sql'
```

También puedes preparar la base desde tu cliente SQL:

1. Crea una base de SQL Server llamada `BeneficiariosPowermas` y selecciónala en tu cliente SQL.
2. Ejecuta `database/01_esquema.sql` para crear las tablas, claves y restricciones.
3. Ejecuta `database/02_documentos_ejemplo.sql` para cargar el catálogo inicial de cuatro tipos de documento de tres países.
4. Ejecuta `database/03_procedimientos.sql` para instalar el CRUD y las consultas del catálogo.

El catálogo define formatos de ejemplo para el ejercicio. Puedes volver a ejecutar los scripts para conservar las tablas y los tipos de documento existentes.

## Ejecutar la estructura inicial

Requiere el SDK de .NET 8 y Node.js 22.12 o posterior.

Backend, desde `Beneficiarios/`:

```powershell
dotnet run --project Beneficiarios/Beneficiarios.csproj --launch-profile http
```

La API usa `http://localhost:5264`. Swagger está en `/swagger` y `/api/health` permite comprobar que el proceso está disponible.

`GET /api/documentos-identidad` lista los tipos activos. La configuración de desarrollo usa `localhost\SQLEXPRESS` con autenticación de Windows. Para otra instancia o entorno, configura `ConnectionStrings__Beneficiarios` con la cadena correspondiente.

El CRUD de beneficiarios está en Swagger. `GET /api/beneficiarios` lista registros y `POST /api/beneficiarios` crea uno. `GET`, `PUT` y `DELETE` operan sobre `/api/beneficiarios/{id}`. La API devuelve `400` si la validación falla, `404` para registros inexistentes y `409` si ya existe el documento.

Frontend, desde `BeneficiariosFront/`:

```powershell
npm ci
npm run dev
```

Vite redirige las peticiones `/api` al backend local. Ejecuta `npm run build` para comprobar TypeScript y compilar el frontend.

Para ejecutar las pruebas, usa `dotnet test Beneficiarios.sln` desde la carpeta del backend.
