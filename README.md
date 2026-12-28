# CRUD Convencional

Aplicación web para registrar y consultar casas y sus partes, generar reportes y visualizar indicadores.

## Instalación

### Requisitos

- Docker Desktop instalado y en ejecución.
- Git y una terminal PowerShell.

### Preparar la aplicación

Clona el repositorio y entra en su carpeta

```powershell
git clone https://github.com/joseAO-cmd/CONVENTIONAL_CRUD.git
Set-Location CONVENTIONAL_CRUD
```

Copia el archivo de ejemplo si todavía no tienes uno local

```powershell
if (!(Test-Path .env)) { Copy-Item .env.example .env }
notepad .env
```

En el archivo .env define POSTGRES_DB, POSTGRES_USER y POSTGRES_PASSWORD. Guarda los cambios antes de continuar.

### Iniciar los servicios

```powershell
docker compose up --build -d
docker compose exec api dotnet Api.dll --migrate
docker compose ps
```

Abre la aplicación en http://localhost:4001. La API está disponible en http://localhost:4000 y PostgreSQL utiliza el puerto 5440.

Para consultar el estado de la API

```powershell
Invoke-RestMethod http://localhost:4000/api/status
```

Para ver los registros de ejecución

```powershell
docker compose logs --tail 100 api web database
```

### Detener y volver a iniciar

```powershell
docker compose down
docker compose up -d
```

Los datos se conservan en el volumen de PostgreSQL.

## Uso

El menú permite registrar casas y partes, consultar y editar registros, consultar reportes y visualizar tres gráficos. Los reportes y gráficos admiten filtros por usuario, casa y parte.

El acceso de usuarios y la visibilidad por rol siguen pendientes de tratamiento especializado. Para asignar casas se necesitan usuarios existentes en la base de datos. La aplicación todavía no está lista para publicarse.

## Desarrollo local

Se requiere .NET 11 y Node.js con npm. Para compilar y ejecutar las comprobaciones de lógica

```powershell
dotnet build CrudConvencional.sln
dotnet run --project tests/FunctionalChecks
```

Para iniciar la interfaz desde la carpeta del proyecto

```powershell
Set-Location web
npm ci
npm run dev
```

La interfaz utiliza API_URL para comunicarse con la API. Por defecto utiliza http://localhost:4000. Docker Compose configura la dirección interna del servicio.

## Verificación de la instalación

Se confirmó desde el equipo del usuario que los servicios iniciaron correctamente y que la migración de validaciones se aplicó en PostgreSQL. El usuario también confirmó el funcionamiento de las consultas.

La revisión visual detallada en escritorio y móvil y el acceso con visibilidad por rol siguen pendientes.
