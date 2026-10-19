# Respuestas y validaciones de la API

Las consultas siguen el patrón `BaseResult` / `Result<T>` de ERP9: el servicio devuelve el resultado y el controlador utiliza su `Status` como código HTTP. Las rutas existentes se mantienen.

## Cambio para los consumidores

Los DTO, listas, contadores y booleanos ahora se encuentran en `data`; ya no son el cuerpo completo de la respuesta. Un listado sin resultados responde HTTP 200 con `data: []`. Buscar un registro individual inexistente responde HTTP 404.

Todas las respuestas incluyen `isSuccess`, `status`, `title`, `detail`, `codigo`, `mensaje`, `timestamp`, `traceId`, `errores` y `data`. `mensaje` refleja `detail` para mantener los campos del manejo de errores anterior. La fecha es UTC y `traceId` permite localizar los logs de la solicitud. `errores` contiene mensajes por campo en fallos de validación y es `null` cuando no aplica.

Las consultas paginadas agregan `pageNumber`, `pageSize`, `totalRecords` y `totalPages`. El total se obtiene mediante la consulta de conteo del repositorio. Una página fuera del conjunto de resultados devuelve una lista vacía con los totales.

## Validación y errores

- DataAnnotations valida identificadores positivos, textos requeridos, importes no negativos y paginación antes de ejecutar la acción.
- `PaginationDto` comprueba también que el desplazamiento no exceda `int.MaxValue`. Los servicios reutilizan esta validación para llamadas que no pasan por HTTP.
- La validación automática devuelve HTTP 400 con el mismo `Result<object>` y errores por campo.
- `BusinessValidationException`, `ResourceNotFoundException` y `ConflictException` permiten que las reglas de los siguientes módulos produzcan HTTP 400, 404 y 409.
- El middleware registra las excepciones de negocio como Warning y los fallos inesperados como Error. El cliente recibe un mensaje genérico en HTTP 500, sin el detalle interno de la excepción.
- Las rutas inexistentes y los verbos no admitidos también utilizan el contrato común.

Cada controlador recibe `ILogger<TController>`. La clase base registra inicio y resultado con la operación, identificadores del recurso y `traceId`; no registra cuerpos ni textos de búsqueda. Las excepciones se registran en el middleware.

Además de las consultas, el contrato se utiliza en las escrituras de categorías y en la creación de solicitudes de mantenimiento. Los métodos usan AddAsync, UpdateAsync y DeleteAsync, con DTO Create/Update, como ERP9. Las rutas HTTP existentes se conservan.

Las categorías requieren descripción tanto al crear como al actualizar. Sus conteos de activos se calculan en SQL; el detalle carga los activos con su estado. El servicio valida y mapea con Mapster, y el repositorio guarda los cambios.

## Verificación sin base de datos

```powershell
dotnet run --project tests/ApiBehaviorChecks/ApiBehaviorChecks.csproj
```

La comprobación usa controladores, servicios, Mapster y middleware reales con repositorios simulados. No ejecuta el arranque que aplica migraciones. Véase `tests/ApiBehaviorChecks/README.md`.
