# Feature: alineacion-laboratorios — Validaciones/errores/logging/documentación según los 3 laboratorios

Referencias: `C:\Users\Joshua\Desktop\avance1\` — Lab 6-1 (Manejo de errores y Logging),
Lab 11 (REST profesional y documentación), Lab (Subir y actualizar imagen).

## Brechas detectadas (auditoría, evidencia en sesion)
1. Reemplazar ExceptionHandlingMiddleware por GlobalExceptionHandler (IExceptionHandler,
   AddExceptionHandler + AddProblemDetails + UseExceptionHandler) mapeando
   BadHttpRequestException→400, DbUpdateException/SqlException 547/2601/2627→409,
   excepciones de dominio propias→400/404/409, resto→500; Result<T> + TraceId; LogError/LogWarning.
2. Serilog: paquete Serilog.AspNetCore en WebAPI; AddSerilog con overrides
   (Microsoft→Warning, EF SQL Information en dev), consola + archivo logs/serilog-.txt rolling
   diario; UseSerilogRequestLogging como primer middleware; logs/ al .gitignore.
3. ILogger<T> en los servicios con Information al éxito (con id) y Warning en fallos de regla
   de negocio (409); nunca loguear 400/404 como Warning.
4. GenerateDocumentationFile + NoWarn 1591 en WebAPI y P.Domain; OpenAPI transformer con
   Title/Version/Description; Scalar WithTitle.
5. 400 documentado como Result<Dictionary<string,string[]>>; [Produces("application/json")];
   ProducesResponseType por acción + 500 a nivel de clase.
6. TecnicoSearchDto con patrón completo (IValidatableObject, sortBy whitelist asc|desc,
   paginación MaxPageSize=50, Result.Paged); PaginationDto max 50.

## Ya cumple (no tocar)
- InvalidModelStateResponseFactory por campo con TraceId (ApiConfiguration).
- Sin try/catch ni Console.WriteLine en controllers.
- IFileStorageService en Application, GUID, orden archivo→base→borrar anterior, rollback,
  UseStaticFiles, límite 2MB y extensiones permitidas, PUT ignora imagen.

## Tasks
1. GlobalExceptionHandler + Serilog + orden de middlewares (brechas 1-2).
2. ILogger en servicios de Avance 1 (brecha 3).
3. Documentación XML/Scalar/ProducesResponseType (brechas 4-5).
4. SearchDto completo de Técnicos + PaginationDto 50 (brecha 6).
5. Build + verificación funcional desde Scalar/curl.

## Estado
- [x] 1 — hecho: Handlers/GlobalExceptionHandler.cs (IExceptionHandler + AddProblemDetails + UseExceptionHandler, DbUpdateException/SqlException 547/2601/2627→409), Serilog.AspNetCore 10.0.0 (consola + logs/serilog-*.txt diario, EF SQL en dev), UseSerilogRequestLogging primero, middleware viejo eliminado, logs/ en .gitignore.
- [x] 2 — hecho: ILogger<T> en Activo/CategoriaActivo/Tecnico/Especialidad/Repuesto/Proveedor/OrdenMantenimiento services (Information éxito con id, Warning 409 regla negocio, sin log de 400/404).
- [x] 3 — hecho: GenerateDocumentationFile + NoWarn 1591 (WebAPI y P.Domain), transformer OpenAPI con título/versión/descripción, Scalar WithTitle + cliente JavaScript fetch, [Produces] + 500 por clase, XML /// + ProducesResponseType por acción en los 10 controladores, 400 tipado Result<Dictionary<string,string[]>>, ejemplos en DTOs de Activo y Orden.
- [x] 4 — hecho: TecnicoSearchDto completo (Name/IdEspecialidad/Disponibilidad, sortBy whitelist nombre|tarifa, asc|desc, paginación 1..50, IValidatableObject), SearchAsync una sola consulta (count antes de paginar, ThenBy desempate), GET /api/Tecnico/search con Result.Paged, sin resultados → 200 []. PaginationDto max 50.
- [x] 5 — hecho: build 0 warnings/0 errors; runtime: 201/409/400/404 verificados, search paginado 200, sortBy=color→400, pageSize=100→400, OpenAPI 85 endpoints con título.

## Commits (evidencia)
- (ninguno aún — pendiente decisión del usuario)
