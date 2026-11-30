# Sistema de gestión de flota vehicular

Proyecto del Avance 2 de ISW-621, Programación en Ambiente Web II. El contexto elegido es el mantenimiento de una flota vehicular institucional. El sistema gestiona vehículos, técnicos, repuestos, proveedores y órdenes de mantenimiento.

Los vehículos manejan código interno, placa, VIN, año, combustible, ubicación, criticidad y mantenimiento preventivo por kilometraje. La base de datos predeterminada es `ProyectoWeb2VehicularDB`.

## Integrantes

- Esteban Guillermo Bogantes Quesada
- Jesús Madrigal
- Joshua Calero Jiménez

## Organización del proyecto

- `backend/`: API ASP.NET Core, capas Application, Domain, Infraestructure y Shared, y pruebas.
- `frontend/`: aplicación web con React y Vite.

## Ejecutar el sistema desde cero

Se necesita el SDK de .NET 10, SQL Server y Node.js 20.19.x o 22.12 en adelante. Para una instalación limpia, usa una base nueva y ejecuta los comandos desde la raíz del repositorio.

### Backend

Configura la conexión, la clave JWT y las contraseñas de demostración con User Secrets. Ajusta el servidor y el nombre de la base si tu instalación de SQL Server lo requiere.

```powershell
$apiProject = "backend/ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.csproj"
$flotaJwtKey = [guid]::NewGuid().ToString("N") + [guid]::NewGuid().ToString("N")
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=ProyectoWeb2VehicularDB;Encrypt=false;Trusted_Connection=True" --project $apiProject
dotnet user-secrets set "Jwt:Key" $flotaJwtKey --project $apiProject
dotnet user-secrets set "Seed:AdminPassword" "FlotaAdminDemo2026!" --project $apiProject
dotnet user-secrets set "Seed:DemoPassword" "FlotaUsuarioDemo2026!" --project $apiProject
dotnet run --project $apiProject --launch-profile http
```

El perfil `http` inicia la API en Development. La API aplica las migraciones y ejecuta los seeders al arrancar. Abre [Scalar](http://localhost:5017/scalar) para consultar y probar la API.

### Frontend

En otra terminal, desde la raíz del repositorio, instala las dependencias, copia la plantilla de variables de entorno y ejecuta Vite.

```powershell
Set-Location frontend
npm ci
Copy-Item .env.example .env
npm run dev
```

La plantilla configura `VITE_API_URL=http://localhost:5017/api`. Abre [la aplicación](http://localhost:5173). Si cambias el origen del frontend, actualiza `Cors:AllowedOrigins` en el backend. Si cambias `VITE_API_URL`, reinicia Vite.

### Cuentas de prueba

Estas credenciales son ejemplos para la base local. Los seeders asignan las contraseñas configuradas al crear los usuarios por primera vez. Cambiar User Secrets después de haber sembrado una base no cambia las contraseñas de esa base.

| Rol | Usuario | Contraseña con la configuración anterior |
| --- | --- | --- |
| Administrador | `admin` | `FlotaAdminDemo2026!` |
| Coordinador/Técnico | `abogantes` | `FlotaUsuarioDemo2026!` |
| Solicitante/Consulta | `cmendez` | `FlotaUsuarioDemo2026!` |

### Pruebas del backend

```powershell
dotnet build backend/ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.slnx -m:1
dotnet run --project backend/tests/ApiBehaviorChecks/ApiBehaviorChecks.csproj
```

El host de pruebas HTTP usa repositorios simulados. Para la demostración con SQL Server y Scalar, usa las solicitudes y cuerpos JSON de [ProyectoMaquinaIndustrial.http](backend/ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.http). La carga de imagen utiliza `multipart/form-data`.

## Reportes escogidos

- **Familia A — Dashboard general.** Muestra los conteos por estado de las órdenes y las alertas de mantenimiento preventivo y stock bajo.
- **Familia B — Historial de un activo.** Muestra el resumen de órdenes y una línea de tiempo con las órdenes y los cambios de estado del vehículo, con filtro opcional por fechas.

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

Al cancelar una orden, los repuestos ya consumidos quedan registrados en el detalle y no se devuelven al inventario. Los repuestos pendientes no se descuentan, porque el descuento ocurre al consumirlos.

## Mantenimiento preventivo

La variable de control es el kilometraje. La distancia recorrida refleja el uso de la unidad y ayuda a programar revisiones de componentes que se desgastan con la circulación, como frenos y llantas. El uso acumulado es la diferencia entre la última lectura y el kilometraje del último mantenimiento preventivo.

Se usa el intervalo propio del vehículo cuando es mayor que cero y, en los demás casos, el de su categoría. El margen de aviso de la categoría se resta del intervalo efectivo para definir cuándo el vehículo pasa a **Próximo**. Por ejemplo, con un intervalo de 8 000 km y un margen de 800 km, el aviso comienza a los 7 200 km (90 %). Al alcanzar el intervalo, el estado pasa a **Vencido**. Si no hay lecturas, se muestra **Sin lecturas**. Al completar una orden preventiva, la lectura actual disponible se guarda como nueva base.

## Selección de proveedor y costo de repuestos

Para cada repuesto se normalizan el precio y el plazo de entrega de sus proveedores con la fórmula `(valor - mínimo) / (máximo - mínimo)`. Si todos los valores de un criterio son iguales, ese criterio aporta cero puntos. El puntaje es 60 % precio y 40 % tiempo de entrega. Se recomienda la opción de menor puntaje. Los empates se resuelven por menor precio, menor tiempo de entrega y menor identificador de proveedor.

Al consumir un repuesto se guarda en el detalle el precio ofrecido por el proveedor recomendado como costo unitario. Así se conserva el costo histórico cuando cambian los precios. Si el stock es insuficiente, la cantidad completa queda pendiente y la orden pasa automáticamente a **En Espera de Repuesto** sin descontar existencias.

## Paleta de colores

El tema definido en `frontend/src/index.css` usa tonos tierra para el contexto de flota y taller. El marrón oscuro se aplica en la navegación y las acciones principales. El beige se usa en superficies y controles secundarios, y el ocre resalta elementos puntuales. El fondo marfil y el texto oscuro mantienen legibles los formularios y las tablas.
