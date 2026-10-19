# Comprobaciones del contrato HTTP

Ejecutar desde la raíz del repositorio:

```powershell
dotnet run --project tests/ApiBehaviorChecks/ApiBehaviorChecks.csproj
```

Levanta un host local en un puerto libre con los controladores, servicios, mapeos y middleware reales, y repositorios simulados. No ejecuta el arranque de producción, no registra AppDbContext y no aplica migraciones ni modifica SQL Server.

Comprueba las 129 acciones existentes, listas vacías, detalle encontrado/ausente, validación de parámetros, desbordamiento de paginación, totales, respuestas 400/404/405/409/500, correlación de logs, ocultamiento de excepciones internas y el documento OpenAPI. Termina con código distinto de cero si falla una comprobación. No verifica persistencia ni reglas de escritura de los módulos pendientes.
