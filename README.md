# FinCore API

API REST para gestión de transferencias entre cuentas. Backend en **.NET 8** con **Clean Architecture**, **PostgreSQL**, **EF Core 8** y autenticación **JWT**.

Repositorio hermano del frontend: **[fincore-web](https://github.com/TU_USUARIO/fincore-web)** (actualiza el enlace al publicar).

---

## Requisitos previos

Instala esto **antes** de continuar:

| Herramienta | Versión mínima | Verificar |
|-------------|----------------|-----------|
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | 8.0 | `dotnet --version` |
| [Docker Desktop](https://www.docker.com/products/docker-desktop/) | Cualquiera reciente | `docker --version` |
| Git | Cualquiera reciente | `git --version` |

> **macOS:** Si `dotnet --version` muestra 7.x, instala .NET 8 y usa:
> `export PATH="$HOME/.dotnet:$PATH"`

---

## Inicio rápido (desde cero)

### 1. Clonar el repositorio

```bash
git clone https://github.com/TU_USUARIO/fincore-api.git
cd fincore-api
```

### 2. Levantar PostgreSQL con Docker

Asegúrate de que **Docker Desktop esté abierto y en ejecución**.

```bash
docker compose up -d
```

Verifica que el contenedor esté healthy:

```bash
docker compose ps
```

Debes ver `fincore-postgres` con estado `Up (healthy)` y puerto `5432`.

### 3. Configurar variables de entorno (opcional)

Los valores por defecto en `src/FinCore.WebAPI/appsettings.json` ya funcionan para desarrollo local. Si prefieres variables de entorno:

```bash
cp .env.example .env
set -a && source .env && set +a   # macOS/Linux
```

En Windows PowerShell, define las variables del archivo `.env.example` manualmente.

### 4. Ejecutar la API

```bash
dotnet run --project src/FinCore.WebAPI --launch-profile http
```

Espera el mensaje:

```
Now listening on: http://localhost:5010
```

La API aplica **migraciones EF Core** y **datos de ejemplo** automáticamente al iniciar.

### 5. Verificar que funciona

Abre en el navegador: **http://localhost:5010/swagger**

Prueba login en Swagger (`POST /api/auth/login`):

```json
{
  "username": "admin",
  "password": "Admin123!"
}
```

---

## Datos de ejemplo incluidos

Al primer arranque con base de datos vacía se crean:

### Usuario

| Usuario | Contraseña |
|---------|------------|
| `admin` | `Admin123!` |

### 5 cuentas

| Número | Titular | Moneda | Saldo | Estado |
|--------|---------|--------|-------|--------|
| ACC-001 | María González | USD | 9,700.00 | Activa |
| ACC-002 | Carlos Ruiz | USD | 5,300.00 | Activa |
| ACC-003 | Ana Pérez | EUR | 7,500.00 | Activa |
| ACC-004 | Luis Martínez | EUR | 3,500.00 | Activa |
| ACC-005 | Empresa FinCore | USD | 15,000.00 | Inactiva |

### 10 transacciones

| Estado | Cantidad |
|--------|----------|
| Completada | 4 |
| Pendiente | 3 |
| Rechazada | 3 |

Las transacciones completadas y rechazadas incluyen registros de auditoría.

> Para reiniciar los datos de ejemplo:
> `docker compose down -v && docker compose up -d` y vuelve a ejecutar la API.

---

## Estructura Clean Architecture

```
src/
├── FinCore.Domain/          # Entidades, enums, interfaces (sin dependencias externas)
├── FinCore.Application/     # Casos de uso, DTOs, validaciones
├── FinCore.Infrastructure/  # EF Core, repositorios, JWT, bcrypt, migraciones
└── FinCore.WebAPI/          # Controllers, middleware, Swagger, Program.cs
```

---

## Variables de entorno

| Variable | Descripción | Valor por defecto (dev) |
|----------|-------------|-------------------------|
| `ASPNETCORE_ENVIRONMENT` | Entorno (`Development` activa Swagger) | `Development` |
| `ASPNETCORE_URLS` | URL de la API | `http://localhost:5010` |
| `ConnectionStrings__DefaultConnection` | Cadena de conexión PostgreSQL | ver `appsettings.json` |
| `Jwt__Secret` | Clave secreta JWT (mín. 32 chars) | incluida en dev |
| `Jwt__Issuer` | Emisor del token | `FinCore` |
| `Jwt__Audience` | Audiencia del token | `FinCore.Web` |
| `Jwt__ExpirationHours` | Horas de expiración | `8` |
| `Frontend__Url` | Origen CORS del frontend | `http://localhost:5173` |

Ver plantilla completa en [`.env.example`](.env.example).

---

## Migraciones EF Core

Las migraciones se aplican automáticamente al iniciar la API. Ubicación:

```
src/FinCore.Infrastructure/Persistence/Migrations/
```

Para crear una nueva migración:

```bash
export PATH="$HOME/.dotnet:$HOME/.dotnet/tools:$PATH"
dotnet ef migrations add NombreMigracion \
  --project src/FinCore.Infrastructure \
  --startup-project src/FinCore.WebAPI \
  --output-dir Persistence/Migrations
```

Script SQL de referencia: [`scripts/seed-data.sql`](scripts/seed-data.sql).

---

## Endpoints principales

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/auth/login` | Obtener token JWT (público) |
| GET | `/api/accounts` | Listado paginado con búsqueda |
| GET | `/api/accounts/active` | Cuentas activas (para formularios) |
| POST | `/api/accounts` | Crear cuenta |
| PUT | `/api/accounts/{id}` | Editar cuenta |
| PATCH | `/api/accounts/{id}/deactivate` | Desactivar cuenta |
| GET | `/api/transactions` | Listado paginado con filtros |
| POST | `/api/transactions` | Registrar transacción (Pendiente) |
| GET | `/api/transactions/{id}` | Detalle con historial de auditoría |
| PATCH | `/api/transactions/{id}/approve` | Aprobar transacción |
| PATCH | `/api/transactions/{id}/reject` | Rechazar transacción |

Todos los endpoints excepto `/api/auth/login` requieren header:

```
Authorization: Bearer {token}
```

---

## Solución de problemas

### `Cannot connect to Docker daemon`

Abre Docker Desktop y espera a que inicie completamente.

### `Connection refused` en puerto 5010

La API no está corriendo. Ejecuta `dotnet run --project src/FinCore.WebAPI --launch-profile http`.

### Error de conexión a PostgreSQL

```bash
docker compose ps          # debe estar healthy
docker compose logs postgres
```

### Puerto 5432 ocupado

Detén otro PostgreSQL local o cambia el puerto en `docker-compose.yml` y en la connection string.

### `dotnet` no es versión 8

```bash
export PATH="$HOME/.dotnet:$PATH"
dotnet --version
```

---

## Frontend

El frontend es un repositorio separado. Una vez que esta API esté en `http://localhost:5010`, levanta el frontend siguiendo el README de **fincore-web**.
