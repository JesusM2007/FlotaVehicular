# Revisión del Avance 1 después de integrar cambios

## Alcance y fuentes

Se contrasta el Avance 1 del Enunciado Proyecto ISW-621 (página impresa 5 y secciones 7.1 a 7.5) con la revisión HTML proporcionada y la implementación del repositorio. El HTML corresponde a una revisión anterior a las escrituras de Repuestos y Proveedores; sus cifras y faltantes no describen la versión integrada.

Se toma como alcance de trabajo el Avance 1: API ASP.NET Core 10 con SQL Server, sin frontend. No se declara completado el Avance 2. La rúbrica A–G y las instrucciones originales de entrega mencionadas por el HTML no fueron aportadas; sus condiciones deben cotejarse con esos documentos antes de entregar.

## Integración de Git

La sesión encontró una fusión pendiente con `d45a74f` y 13 archivos en conflicto. Después de resolverla, el pull de `origin/main` incorporó `5f22c96` y produjo otros 12 conflictos, relativos a Repuestos y Proveedores.

Las resoluciones conservan las capacidades de ambas ramas:

- CRUD local de Técnico, Repuesto y Proveedor, con sus restricciones de borrado.
- Filtros combinados, conteos agrupados y detalles inversos del remoto.
- Asociaciones con sus atributos propios, validaciones, rechazo de duplicados y respuestas 201 con Location.
- Comparación de proveedores por precio (60 %) y plazo (40 %), con desempates definidos.
- DTO HTTP separados para creación y edición, con validaciones compartidas en los contratos `GuardarDto` de Application.
- Casos de prueba de ambas ramas; los repositorios simulados duplicados se consolidan en las implementaciones de personal e inventario.

Las copias de los conflictos originales están en `.git/codex-conflict-backup` y `.git/codex-conflict-backup-repuestos`. Son respaldos locales, ajenos al entregable.

## Estado comprobado por módulo

| Requisito | Evidencia de código y pruebas | Estado restante |
|---|---|---|
| Activos | Alta, consulta, edición, baja lógica, imagen, estado administrativo, unicidad, referencias y protección por órdenes. `ActivoChecks.cs`. | Demostrar persistencia real y archivo de imagen en SQL Server/API de producción. |
| Categorías | CRUD; nombre único; bloqueo de borrado con activos; parámetro preventivo, detalle y conteos. `Program.cs` de ApiBehaviorChecks. | Demostración en base real. |
| Técnicos y especialidades | Alta/edición, asociación/desasociación, certificación y fecha, filtros, antigüedad, conteos y detalle inverso. `TecnicoChecks.cs` y `TecnicosChecks.cs`. | No se expone DELETE de Especialidad, conforme al alcance documentado previamente. Contrastar con la expresión general «CRUD completo» del enunciado. |
| Repuestos y proveedores | CRUD, ofertas N:N, actualización aislada de condiciones, detalle inverso, faltante, stock bajo estricto y comparación por dos criterios. `RepuestoChecks.cs` y `RepuestosChecks.cs`. | Ensayo en SQL Server y demostración; el faltante principal del HTML ya está implementado. |
| Orden básica | Creación con estado Solicitada impuesto por el servidor, validación de referencias, código generado, consulta por activo y detalle. `Program.cs` de ApiBehaviorChecks. | Demostrar la consulta posterior al alta en SQL Server. El flujo de estados completo es del Avance 2. |
| Errores, logging y Scalar | Respuestas Result, errores 400/404/405/409/500, traceId, correlación de logs, OpenAPI, Location y lectura posterior. Host HTTP automatizado. | Mostrar Scalar y los logs en el arranque de producción. |
| Persistencia y datos iniciales | Dos migraciones; `MigrateAsync` y seeders síncronos/asíncronos registrados en `Program.cs`. | No se ejecutó el arranque contra una base nueva durante esta sesión. El control automático rechazó ese intento antes de ejecutar el comando. |
| Arquitectura | Proyectos API, Application, Domain, Infrastructure y Shared con servicios y repositorios. | Application referencia Infrastructure y sus interfaces. Es una dependencia existente que debe cotejarse con la organización de capas exigida en clase; no se certifica Clean Architecture estricta. |

El código de los seeders declara 10 activos, 10 categorías, 8 técnicos, 10 especialidades, 10 repuestos, 8 proveedores y 10 órdenes, además de 16 asociaciones técnico-especialidad y 20 ofertas repuesto-proveedor. Son conteos de las definiciones, no registros comprobados en SQL Server. Los catálogos de estados y roles tienen cardinalidades propias del dominio.

## Verificación reproducible

Desde la raíz del repositorio:

```powershell
dotnet build ProyectoMaquinaIndustrial/ProyectoMaquinaIndustrial.slnx --no-restore --nologo -v quiet
dotnet run --project tests/ApiBehaviorChecks/ApiBehaviorChecks.csproj --no-restore -v quiet
git diff --check
git diff --name-only --diff-filter=U
```

Resultado de la versión integrada: compilación sin advertencias ni errores; 1.992 comprobaciones, 130 consultas y 24 escrituras. Los controladores, servicios, validaciones, Mapster y middleware son reales, con repositorios simulados. Esto comprueba el contrato HTTP; no acredita traducción de LINQ a SQL, transacciones, migraciones, seeders ni persistencia en SQL Server.

## Cierre pendiente

1. Autorizar y realizar el ensayo sobre una base nueva y aislada en `.\SQL2022`, sin alterar las bases existentes. Configurar las claves de seeders según `ConfiguracionLocal.md`. Comprobar arranque, dos migraciones, datos iniciales e idempotencia al reiniciar.
2. En esa base, ejecutar altas, ediciones, asociaciones, consultas posteriores, filtros y borrados protegidos. Verificar los detalles inversos y los conteos usando los repositorios EF reales.
3. Resolver con la rúbrica la diferencia entre «CRUD completo» y las acciones expresas de Especialidad; contrastar la dirección de dependencias con la arquitectura utilizada en clase.
4. Preparar el video de las nueve partes y la tabla oficial, con estados y evidencias completos. El HTML indica un máximo evaluado de 15 minutos y cierre el 25 de octubre de 2026 al mediodía; falta cotejar las instrucciones originales de entrega.
5. Congelar la versión verificada: commit, tag `avance-1`, ZIP sin `bin`, `obj`, `.git`, secretos ni datos locales; hash coincidente en la tabla. Durante la revisión no se encontraron tags locales ni remotos. No se creó ni publicó un tag de entrega y no se hizo push.

La API integrada y sus pruebas están disponibles. El Avance 1 no se declara completamente acreditado mientras falten el ensayo SQL Server, las decisiones de rúbrica y las evidencias de entrega.
