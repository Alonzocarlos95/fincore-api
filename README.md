# FinCore API

API REST para gestión de transferencias entre cuentas. Backend en **.NET 8** con **Clean Architecture**, **PostgreSQL**, **EF Core 8** y autenticación **JWT**.

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://www.docker.com/) (para PostgreSQL)

## Estructura del proyecto

```
src/
├── FinCore.Domain/          # Entidades, enums, interfaces de repositorio
├── FinCore.Application/     # Casos de uso, DTOs, validaciones
├── FinCore.Infrastructure/  # EF Core, repositorios, JWT, bcrypt
└── FinCore.WebAPI/          # Controllers, middleware, Program.cs
```

## Inicio rápido

### 1. Levantar PostgreSQL

```bash
docker compose up -d
```

### 2. Configurar la aplicación

La configuración por defecto está en `src/FinCore.WebAPI/appsettings.json`:

- **Base de datos:** `Host=localhost;Port=5432;Database=fincore;Username=fincore;Password=fincore123`
- **Frontend CORS:** `http://localhost:5173`
- **JWT:** clave de desarrollo incluida (cambiar en producción)

### 3. Ejecutar la API

```bash
export PATH="$HOME/.dotnet:$PATH"   # si .NET 8 no está en el PATH global
dotnet run --project src/FinCore.WebAPI
```

La API estará disponible en `http://localhost:5010` y Swagger en `http://localhost:5010/swagger`.

Al iniciar, se aplican migraciones automáticamente y se crean datos iniciales:

| Recurso | Valor |
|---------|-------|
| Usuario | `admin` |
| Contraseña | `Admin123!` |
| Cuentas | ACC-001, ACC-002 (USD), ACC-003 (EUR) |

## Endpoints principales

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/auth/login` | Obtener token JWT |
| GET | `/api/accounts` | Listado paginado con búsqueda |
| POST | `/api/accounts` | Crear cuenta |
| PUT | `/api/accounts/{id}` | Editar cuenta |
| PATCH | `/api/accounts/{id}/deactivate` | Desactivar cuenta |
| GET | `/api/transactions` | Listado paginado con filtros |
| POST | `/api/transactions` | Registrar transacción (Pendiente) |
| GET | `/api/transactions/{id}` | Detalle con auditoría |
| PATCH | `/api/transactions/{id}/approve` | Aprobar transacción |
| PATCH | `/api/transactions/{id}/reject` | Rechazar transacción |

Todos los endpoints excepto `/api/auth/login` requieren header `Authorization: Bearer {token}`.

## Migraciones EF Core

```bash
export PATH="$HOME/.dotnet:$HOME/.dotnet/tools:$PATH"
dotnet ef migrations add NombreMigracion \
  --project src/FinCore.Infrastructure \
  --startup-project src/FinCore.WebAPI \
  --output-dir Persistence/Migrations
```

## Reglas de negocio

- El número de cuenta debe ser único.
- Las cuentas inactivas no pueden usarse en nuevas transacciones.
- Al registrar una transacción se valida saldo y cuenta origen activa.
- Los saldos solo se actualizan al **aprobar** (estado Completada).
- Cada cambio de estado genera un registro de auditoría.

## Frontend

El frontend vive en un repositorio separado: [fincore-web](../fincore-web).
