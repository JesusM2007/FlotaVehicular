# Sistema de gestión de flota vehicular

API ASP.NET Core 10 para el Avance 1 de ISW-621, contextualizada para el mantenimiento de una flota vehicular. Incluye vehículos registrados como activos, categorías vehiculares, técnicos, especialidades automotrices, repuestos, proveedores y solicitudes de orden de mantenimiento. Las rutas conservan los nombres genéricos `/api/Activos`, `/api/CategoriasActivo` y demás recursos existentes. Scalar está disponible en `/scalar` durante Development.

Los vehículos manejan código interno, placa, VIN, año, combustible, ubicación, criticidad y mantenimiento preventivo por kilometraje. La base de datos predeterminada es `ProyectoWeb2VehicularDB`.

Configura `ConnectionStrings:DefaultConnection` para tu SQL Server. En Development, guarda las contraseñas de los datos iniciales en User Secrets (sustituye los valores de ejemplo por tus claves):

```powershell
dotnet user-secrets set "Seed:AdminPassword" "TU_CLAVE_ADMIN" --project ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.csproj
dotnet user-secrets set "Seed:DemoPassword" "TU_CLAVE_DEMO" --project ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.csproj
```

Al iniciar, la API aplica migraciones y datos iniciales automáticamente. Para compilar y comprobar el contrato HTTP:

```powershell
dotnet build ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.slnx -m:1
dotnet run --project tests/ApiBehaviorChecks/ApiBehaviorChecks.csproj
dotnet run --project ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.csproj
```

El host de pruebas HTTP usa repositorios simulados. Para la demostración con SQL Server y Scalar, usa las solicitudes y cuerpos JSON de [ProyectoMaquinaIndustrial.http](ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.http). La carga de imagen utiliza `multipart/form-data`.
