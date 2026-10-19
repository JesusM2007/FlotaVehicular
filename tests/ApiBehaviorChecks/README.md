# Comprobaciones del contrato HTTP

Ejecutar desde la raíz del repositorio:

```powershell
dotnet run --project tests/ApiBehaviorChecks/ApiBehaviorChecks.csproj
```

Levanta un host local en un puerto libre con los controladores, servicios, mapeos y middleware reales, y repositorios simulados. No ejecuta el arranque de producción, no registra AppDbContext y no aplica migraciones ni modifica SQL Server.

Comprueba las 127 consultas y las 4 acciones de escritura existentes, listas vacías, detalle encontrado/ausente, validación de parámetros, desbordamiento de paginación, totales, respuestas 400/404/405/409/500, correlación de logs, ocultamiento de excepciones internas y el documento OpenAPI. Termina con código distinto de cero si falla una comprobación. Incluye altas, actualizaciones y bajas de categorías; descripción obligatoria, duplicados, conteos, estado de activos, conservación de relaciones y creación de órdenes con estado inicial impuesto por el servidor. La persistencia es simulada: no verifica la ejecución de SQL Server.
