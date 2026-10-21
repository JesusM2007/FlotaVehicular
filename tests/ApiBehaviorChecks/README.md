# Comprobaciones del contrato HTTP

Ejecutar desde la raíz del repositorio:

```powershell
dotnet run --project tests/ApiBehaviorChecks/ApiBehaviorChecks.csproj
```

Levanta un host local en un puerto libre con los controladores, servicios, mapeos y middleware reales, y repositorios simulados. No ejecuta el arranque de producción, no registra AppDbContext y no aplica migraciones ni modifica SQL Server.

Comprueba las 128 consultas y las 21 acciones de escritura existentes, listas vacías, detalle encontrado/ausente, validación de parámetros, desbordamiento de paginación, totales, respuestas 400/404/405/409/500, correlación de logs, ocultamiento de excepciones internas y el documento OpenAPI. Termina con código distinto de cero si falla una comprobación. Incluye altas, actualizaciones y bajas de categorías; descripción obligatoria, duplicados, conteos, conservación de relaciones y creación de órdenes con estado inicial impuesto por el servidor.

Activos: antigüedad, categoría con su intervalo, resumen y conteo de órdenes; bloqueo del cambio administrativo con órdenes abiertas y de la baja lógica con cualquier orden. Prueba la carga multipart, validación de archivos, URL pública, reemplazo, conservación al editar y limpieza cuando falla la persistencia o se cancela una escritura. Las imágenes de prueba se guardan en una carpeta temporal propia y se eliminan al finalizar. La persistencia es simulada: no verifica la ejecución de SQL Server.

Técnicos y Especialidades: creación con Location, edición conservando asociaciones, identificación y nombre únicos, validación de contacto y tarifa, asociación/desasociación, duplicados, fechas inválidas, filtros combinados, conteos y antigüedad. Comprueba también el detalle inverso de una especialidad y que no se expongan bajas de técnicos ni de especialidades.

Repuestos y Proveedores: creación y edición con conservación de relaciones, código único, stocks no negativos, stock bajo con igualdad y faltantes fraccionarios, conteos, asociación de varios proveedores y actualización aislada de sus condiciones. Verifica el detalle inverso, los límites de precio/plazo y que no se expongan eliminaciones fuera del alcance.
