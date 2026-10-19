# Contraseñas de los datos iniciales

En Development, la API lee las contraseñas desde User Secrets mediante el `UserSecretsId` de su archivo de proyecto. Los valores no se incluyen en Git.

Desde la raíz del repositorio, configura tus valores locales:

```powershell
dotnet user-secrets set "Seed:AdminPassword" "TU_CLAVE_ADMIN" --project ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.csproj
dotnet user-secrets set "Seed:DemoPassword" "TU_CLAVE_DEMO" --project ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.csproj
```

Sustituye los valores de ejemplo por tus contraseñas. La primera se utiliza para crear el administrador y la segunda para los usuarios de demostración, que solo se insertan en Development.

Los seeders requieren estas claves cuando necesitan crear esos usuarios. No contienen contraseñas de respaldo. Si los registros ya existen, no cambian sus contraseñas ni sus hashes.

Para ejecutar las herramientas de EF con User Secrets, establece el entorno Development en esa consola:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
```

Fuera de Development, configura `Seed__AdminPassword` mediante una variable de entorno o un proveedor de secretos. User Secrets es almacenamiento local para desarrollo; no es un almacén cifrado para producción.
