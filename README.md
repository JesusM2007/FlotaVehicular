# Sistema de gestión de mantenimiento de activos

API ASP.NET Core 10 para el Avance 1 de ISW-621. Incluye Activos, Categorías, Técnicos, Especialidades, Repuestos, Proveedores y solicitudes básicas de Orden de Mantenimiento. Las rutas comienzan con `/api/` y utilizan recursos en plural. Scalar está disponible en `/scalar` durante Development.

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
