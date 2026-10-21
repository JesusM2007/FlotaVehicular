# Técnicos y Especialidades: Avance 1

El Enunciado Proyecto ISW-621, sección 7.3 (páginas impresas 9–10; páginas 10–11 del PDF), pide registrar, consultar y actualizar técnicos y especialidades; asociar y desasociar especialidades, con nivel de certificación y fecha; consultar técnicos disponibles por especialidad y evitar asociaciones duplicadas. La asignación de técnicos a órdenes en ejecución se desarrolla en la sección 7.7 y se reserva para el proceso del Avance 2.

La sección 3 (página impresa 5) usa la expresión general «CRUD completo». Como se acordó conservar solo DELETE de Técnico dentro de los borrados de este módulo, no se publica DELETE de Especialidad. El alcance implementado cubre las acciones expresas de 7.3; esta diferencia con el CRUD general debe confirmarse con el docente o con la rúbrica específica del Avance 1.

## Operaciones nuevas

| Método y ruta | Resultado |
|---|---|
| `POST /api/Tecnico` | Registra técnico, devuelve 201 y Location al detalle. |
| `PUT /api/Tecnico/{idTecnico}` | Actualiza datos, disponibilidad, tarifa y estado Activo; conserva especialidades y órdenes. |
| `DELETE /api/Tecnico/{idTecnico}` | Elimina al técnico y sus vínculos de especialidades; devuelve 409 si tiene órdenes asociadas. |
| `POST /api/Especialidad` | Registra especialidad, devuelve 201 y Location al detalle. |
| `PUT /api/Especialidad/{idEspecialidad}` | Actualiza nombre y descripción; conserva asociaciones. |
| `POST /api/Tecnico/{idTecnico}/especialidades` | Asocia la especialidad y devuelve 201 con el detalle del técnico y Location. |
| `DELETE /api/Tecnico/{idTecnico}/especialidades/{idEspecialidad}` | Quita únicamente el vínculo; conserva el técnico, la especialidad y las asociaciones de otros técnicos. |
| `GET /api/Tecnico/disponibles/by-especialidad/{idEspecialidad}` | Lista técnicos activos y disponibles que poseen la especialidad. Sin coincidencias devuelve 200 con `data: []`. |

Las rutas GET anteriores se conservan. `GET /api/Tecnico` también acepta los filtros combinables `idEspecialidad` y `disponible`. Las listas y el detalle incluyen `CantidadEspecialidades`, calculada mediante un conteo agrupado en SQL. El detalle de una especialidad incluye sus técnicos con disponibilidad y nivel de certificación; el detalle de un técnico incluye la antigüedad de cada certificación.

## Entradas de ejemplo para Scalar

Registrar o actualizar técnico (`TecnicoCreateDto` / `TecnicoUpdateDto`, con validaciones compartidas en `TecnicoGuardarDto`):

```json
{
  "identificacion": "TEC-013",
  "nombreCompleto": "Ana Técnica",
  "telefono": "8811-2233",
  "correo": "ana@example.com",
  "disponible": true,
  "tarifaHora": 4500,
  "activo": true
}
```

Registrar o actualizar especialidad (`EspecialidadCreateDto` / `EspecialidadUpdateDto`, con validaciones compartidas en `EspecialidadGuardarDto`):

```json
{
  "nombre": "Instrumentación industrial",
  "descripcion": "Calibración de sensores y equipos de medición"
}
```

Asociar especialidad (`TecnicoEspecialidadCreateDto`); sustituir el identificador por uno existente:

```json
{
  "idEspecialidad": 1,
  "nivelCertificacion": "Avanzado",
  "fechaObtencion": "2020-03-12"
}
```

Los DTO de entrada no aceptan identificadores de técnico, grafos de entidades ni listas de órdenes/especialidades para modificarlas durante un PUT. Las relaciones se gestionan por sus endpoints propios.

## Validaciones y persistencia

- HTTP 400: texto requerido o fuera de los límites de la base, teléfono/correo inválidos, tarifa negativa o fuera de precisión, identificadores no positivos, asociación sin nivel/fecha o con fecha futura. Las mismas reglas del DTO se ejecutan en Application para llamadas que no pasan por MVC.
- HTTP 404: técnico/especialidad inexistente al operar sobre ellos; desasociación de un vínculo inexistente.
- HTTP 409: identificación de técnico o nombre de especialidad duplicados, asociación repetida, eliminación de un técnico con órdenes.
- Éxitos y errores conservan `Result<T>`, `traceId` y logging de la API. Los textos de entrada se recortan antes de guardar.
- El filtro usa `Activo && Disponible` y la relación N:N; los técnicos ocupados, inactivos o sin la especialidad no aparecen.
- Se usan las tablas y claves existentes. Los identificadores se generan con el patrón Max + 1 ya utilizado por los otros registros del proyecto. No se modifican migraciones ni las FK Restrict.
- El repositorio elimina los vínculos y el técnico dentro de un único `SaveChangesAsync`; SQL Server aplica esa escritura transaccionalmente. No se eliminan especialidades ni órdenes.

## Recorrido de demostración

1. Registrar especialidad y técnico; consultar los Location devueltos.
2. Actualizar ambos y consultar los cambios.
3. Asociar con nivel y fecha; consultar el técnico y ver los datos anidados.
4. Repetir la asociación para obtener 409; usar un ID ausente para 404 y datos inválidos para 400.
5. Filtrar técnicos disponibles por especialidad y comprobar cómo cambia al actualizar Disponible o Activo.
6. Desasociar y volver a consultar: el vínculo desaparece y la especialidad sigue en su catálogo.
7. Si se demuestra el borrado de técnico acordado, comprobar que conserva la especialidad. Un técnico con órdenes devuelve 409.

## Verificación

```powershell
dotnet run --project tests/ApiBehaviorChecks/ApiBehaviorChecks.csproj --no-restore
```

El host ejecuta controladores, servicios, validaciones, Mapster y middleware reales contra repositorios simulados. Comprueba éxitos, errores, Location, lectura posterior, conservación de relaciones, duplicados, disponibilidad y eliminación. No arranca la API de producción, no aplica migraciones ni comprueba persistencia con SQL Server real; ese ensayo queda pendiente antes de grabar.
