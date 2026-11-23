# Sistema de gestión de flota vehicular

API ASP.NET Core 10 para el Avance 1 de ISW-621, contextualizada para el mantenimiento de una flota vehicular. Incluye vehículos registrados como activos, categorías vehiculares, técnicos, especialidades automotrices, repuestos, proveedores y solicitudes de orden de mantenimiento. Las rutas conservan los nombres genéricos `/api/Activos`, `/api/CategoriasActivo` y demás recursos existentes. Scalar está disponible en `/scalar` durante Development.

Los vehículos manejan código interno, placa, VIN, año, combustible, ubicación, criticidad y mantenimiento preventivo por kilometraje. La base de datos predeterminada es `ProyectoWeb2VehicularDB`.

## Organización del proyecto

- `backend/`: API ASP.NET Core, capas Application, Domain, Infraestructure y Shared, y pruebas.
- `frontend/`: aplicación web con React y Vite.

Ejecuta los comandos de este documento desde la raíz del repositorio.

La cadena de conexión y las contraseñas de los datos iniciales no se guardan en `appsettings.json`. En Development, configúralas con User Secrets (sustituye los valores de ejemplo por los de tu equipo):

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=ProyectoWeb2VehicularDB;Encrypt=false;Trusted_Connection=True" --project backend/ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.csproj
dotnet user-secrets set "Seed:AdminPassword" "TU_CLAVE_ADMIN" --project backend/ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.csproj
dotnet user-secrets set "Seed:DemoPassword" "TU_CLAVE_DEMO" --project backend/ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.csproj
```

El origen permitido para el FrontEnd se configura en `Cors:AllowedOrigins`. El valor de desarrollo es `http://localhost:5173`; para otro puerto o para producción debe sobrescribirse en la configuración del ambiente.

Al iniciar, la API aplica migraciones y datos iniciales automáticamente. Para compilar y comprobar el contrato HTTP:

```powershell
dotnet build backend/ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.slnx -m:1
dotnet run --project backend/tests/ApiBehaviorChecks/ApiBehaviorChecks.csproj
dotnet run --project backend/ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.csproj
```

El host de pruebas HTTP usa repositorios simulados. Para la demostración con SQL Server y Scalar, usa las solicitudes y cuerpos JSON de [ProyectoMaquinaIndustrial.http](backend/ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.http). La carga de imagen utiliza `multipart/form-data`.

## Flujo de las órdenes de mantenimiento

| Estado actual | Acción | Rol | Estado siguiente |
| --- | --- | --- | --- |
| Solicitada | Diagnosticar | Coordinador/Técnico | Diagnosticada |
| Solicitada | Cancelar | Administrador o Coordinador/Técnico | Cancelada |
| Diagnosticada | Aprobar | Administrador | Aprobada |
| Diagnosticada | Rechazar | Administrador | Rechazada |
| Diagnosticada | Cancelar | Administrador o Coordinador/Técnico | Cancelada |
| Aprobada | Iniciar ejecución | Coordinador/Técnico | En Ejecución |
| Aprobada | Cancelar | Administrador o Coordinador/Técnico | Cancelada |
| En Ejecución | Stock insuficiente | Sistema | En Espera de Repuesto |
| En Ejecución | Completar | Coordinador/Técnico | Completada |
| En Ejecución | Cancelar | Administrador o Coordinador/Técnico | Cancelada |
| En Espera de Repuesto | Reanudar | Coordinador/Técnico | En Ejecución |
| En Espera de Repuesto | Cancelar | Administrador o Coordinador/Técnico | Cancelada |

Las transiciones se validan en Domain/Application. Los controladores únicamente reciben la solicitud y devuelven el resultado. Cada cambio de estado se registra en el historial dentro de la misma transacción que sus efectos sobre la orden, el vehículo o el inventario.

Al consumir un repuesto, el costo unitario aplicado es el precio ofrecido por el proveedor recomendado según el puntaje existente: 60 % precio y 40 % tiempo de entrega; gana el menor puntaje. Los empates se resuelven por menor precio, menor tiempo de entrega e identificador de proveedor. El precio queda almacenado en el detalle para que cambios posteriores no alteren el costo histórico. Si el stock es insuficiente no se descuenta ninguna unidad: se registra la cantidad completa como pendiente y la orden pasa automáticamente a `En Espera de Repuesto`.
