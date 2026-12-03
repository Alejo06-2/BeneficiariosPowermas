# Gestión de Beneficiarios

Aplicación para registrar, consultar, editar y eliminar beneficiarios de un programa social multipaís. El catálogo de documentos determina el formato del número de identificación según el país y el tipo elegido.

## Requisitos

- SDK de .NET 8.
- Node.js 22.12 o posterior y npm.
- SQL Server. La configuración local incluida usa SQL Server Express y autenticación de Windows.
- `sqlcmd` o un cliente de SQL Server para ejecutar los scripts.

## Estructura

| Ruta | Responsabilidad |
| --- | --- |
| `Beneficiarios/Beneficiarios.Domain` | Entidades y reglas de negocio independientes de ASP.NET y SQL Server. |
| `Beneficiarios/Beneficiarios.Application` | Casos de uso y contratos de persistencia. |
| `Beneficiarios/Beneficiarios.Infrastructure` | Adaptadores de persistencia para Dapper y SQL Server. |
| `Beneficiarios/Beneficiarios` | API ASP.NET Core y punto de configuración de dependencias. |
| `Beneficiarios/Beneficiarios.Tests` | Pruebas unitarias del backend. |
| `BeneficiariosFront/src` | Interfaz con React 19, TypeScript, Tailwind CSS y TanStack Query. |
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

## Ejecutar la aplicación

En una terminal, desde la raíz del repositorio, inicia la API:

```powershell
Set-Location .\Beneficiarios
dotnet run --project Beneficiarios/Beneficiarios.csproj --launch-profile http
```

Swagger está disponible en `http://localhost:5264/swagger`. `GET /api/health` comprueba que la API está en ejecución y `GET /api/documentos-identidad` comprueba que puede consultar el catálogo activo en SQL Server.

La configuración de desarrollo usa `localhost\SQLEXPRESS` con autenticación de Windows. Para otra instancia, configura `ConnectionStrings__Beneficiarios` en la terminal del backend antes de iniciar la API.

En una segunda terminal, también desde la raíz, inicia el frontend:

```powershell
Set-Location .\BeneficiariosFront
npm.cmd ci
npm.cmd run dev
```

Abre `http://localhost:5173`. Vite envía las peticiones `/api` a `http://localhost:5264`.

## Probar el sistema

1. En la web, registra un beneficiario ficticio. Selecciona **DNI · Perú** y prueba con un número de ocho dígitos que empiece en cero, como `01234567`.
2. Intenta registrar el mismo tipo y número de documento. La API devuelve `409` y la interfaz muestra el motivo. Un DNI con letras o una fecha futura debe generar un error de validación (`400` al enviar el dato directamente a la API).
3. Edita el nombre, comprueba que cambió en el listado y elimina el registro de prueba. Al consultar su ID en Swagger, la API devuelve `404`.

Ejecuta `dotnet test Beneficiarios.sln` desde `Beneficiarios/` para correr las pruebas unitarias. Desde `BeneficiariosFront/`, ejecuta `npm.cmd run build` para comprobar TypeScript y compilar la web.

## Consultar beneficiarios por páginas

`GET /api/beneficiarios?limite=50` devuelve hasta 50 registros ordenados de mayor a menor ID. Para la siguiente página, pasa el último ID recibido en `antesDeId`, por ejemplo `GET /api/beneficiarios?limite=50&antesDeId=42`. Una respuesta vacía indica que ya no hay más resultados.

`limite` admite valores de 1 a 100 y toma el valor 50 cuando solo se indica `antesDeId`. La web muestra 50 registros por página y solicita un registro adicional para saber si puede avanzar. Las llamadas a la API sin parámetros conservan el listado completo. Si ya tienes una base local, vuelve a ejecutar `database/03_procedimientos.sql` o el inicializador antes de ejecutar el frontend actualizado.

Para probar con volumen, ejecuta `database/04_datos_prueba.sql` en la base local. Agrega hasta 1.000 beneficiarios ficticios con documentos que empiezan por `DEMO`. Repetir el script conserva los registros existentes. La instalación normal carga únicamente el catálogo.

## Decisión técnica

El catálogo guarda la longitud y el formato de cada documento. React usa esos datos para orientar al usuario, la API vuelve a validar antes de guardar y SQL Server protege la combinación de tipo y número mediante una restricción única. La API traduce un conflicto de unicidad a `409`, incluso si dos solicitudes intentan registrar el mismo documento al mismo tiempo.
