# Comprobaciones del contrato HTTP

Ejecutar desde la raíz del repositorio:

```powershell
dotnet run --project tests/ApiBehaviorChecks/ApiBehaviorChecks.csproj
```

Levanta un host local en un puerto libre con los controladores, servicios, mapeos y middleware reales, y repositorios simulados. No ejecuta el arranque de producción, no registra AppDbContext y no aplica migraciones ni modifica SQL Server.

Comprueba las 130 consultas y las 24 acciones de escritura existentes, listas vacías, detalle encontrado/ausente, validación de parámetros, desbordamiento de paginación, totales, respuestas 400/404/405/409/500, correlación de logs, ocultamiento de excepciones internas y el documento OpenAPI. Termina con código distinto de cero si falla una comprobación. Incluye altas, actualizaciones y bajas de categorías; descripción obligatoria, duplicados, conteos, conservación de relaciones y creación de órdenes con estado inicial impuesto por el servidor.

Activos: antigüedad, categoría con su intervalo, resumen y conteo de órdenes; bloqueo del cambio administrativo con órdenes abiertas y de la baja lógica con cualquier orden. Prueba la carga multipart, validación de archivos, URL pública, reemplazo, conservación al editar y limpieza cuando falla la persistencia o se cancela una escritura. Las imágenes de prueba se guardan en una carpeta temporal propia y se eliminan al finalizar. La persistencia es simulada: no verifica la ejecución de SQL Server.

Técnicos y Especialidades: registrar y actualizar ambos catálogos, identificación/nombre únicos, validaciones de contacto y tarifa, asociación con nivel y fecha, rechazo de duplicados y fechas futuras, desasociación sin borrar entidades ni afectar otros técnicos, filtro por especialidad solo para técnicos activos y disponibles, conservación de relaciones al editar y eliminación del técnico sin órdenes. Véase `docs/TecnicosEspecialidadesAvance1.md` para el alcance frente al enunciado.

La batería integrada conserva los casos de ambas ramas: filtros combinados (incluido `disponible=false`), conteo de especialidades, antigüedad de certificación, detalles inversos de especialidad y proveedor, faltante fraccionario y conteo de proveedores. Los DTO HTTP de creación y edición comparten las validaciones de sus contratos `GuardarDto`. Las altas de asociaciones responden 201 con Location; se conservan los DELETE protegidos de Técnico, Repuesto y Proveedor. Los repositorios simulados duplicados de las ramas se consolidaron en `FakePersonalRepository.cs` y `FakeInventarioRepository.cs`.

Repuestos y Proveedores: CRUD, código único, stocks/precio/plazo obligatorios y no negativos, asociación y actualización de condiciones, separación entre condiciones generales y por repuesto, filtro estricto de stock bajo, comparación ponderada con valores esperados calculados a mano y casos de empate/cero. Comprueba borrados sin huérfanos, conservación de entidades relacionadas y rechazo de borrado con usos o pendientes en órdenes. Véase `docs/RepuestosProveedoresAvance1.md`.
