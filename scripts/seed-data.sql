-- Datos de ejemplo para FinCore (referencia).
-- Uso recomendado: dejar que la API aplique migraciones y seed automático al iniciar.
-- Este script documenta los datos insertados por DatabaseSeeder.cs.
--
-- Para reiniciar desde cero:
--   docker compose down -v
--   docker compose up -d
--   dotnet run --project src/FinCore.WebAPI --launch-profile http

-- Cuentas (5): 4 activas, 1 inactiva
-- ACC-001 USD  9700  Activa
-- ACC-002 USD  5300  Activa
-- ACC-003 EUR  7500  Activa
-- ACC-004 EUR  3500  Activa
-- ACC-005 USD 15000  Inactiva

-- Transacciones (10):
-- 4 Completadas (con auditoría y saldos ya reflejados en las cuentas)
-- 3 Pendientes
-- 3 Rechazadas (con auditoría, saldos sin cambio por el rechazo)

-- Usuario de acceso (creado por la API con bcrypt):
--   admin / Admin123!
