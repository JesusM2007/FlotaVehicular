# Feature: poda-avance1 — Ajuste del proyecto al alcance del Enunciado Avance 1 (ISW-621)

Contexto del enunciado: `C:\Users\Joshua\Desktop\avance1\Enunciado Avance 1 ISW-621.pdf`

## Alcance (decisiones del usuario)
- Eliminación **solo de superficie API**: controladores, servicios, repos e interfaces de los
  módulos de Avance 2. Las entidades de Domain y las tablas/migraciones quedan intactas.
- DTOs permanecen en `P.Domain/DTO`, reorganizados en carpetas por módulo con nomenclatura
  unificada (Create/Update/List/Detail). Namespace plano `P.Domain.DTO` para no romper usings.
- EstadoOrden, TipoMantenimiento y EstadoActivo: solo lectura (GET) + seed (ya lo son).

## Módulos a eliminar (superficie API)
Usuario, Rol, HistorialEstadoActivo, HistorialEstadoOrden, LecturaUsoActivo,
RepuestoPendienteOrden.

## Ajustes de OrdenMantenimiento (contrato mínimo Avance 1)
- Mantener: listar, listar con filtro por activo, detalle por id, crear solicitud
  (estado forzado "Solicitada").
- Eliminar endpoints de superficie Avance 2: filtro `by-usuario-solicitante`.
- DTOs de Avance 2 a eliminar: EstadoOrdenCambioDto, TecnicoAsignadoDto,
  RepuestoUtilizadoDto (y pares Guardar duplicados que se consoliden con los Create).

## Tasks
1. Eliminar superficie API de módulos Avance 2 (controllers/services/repos/interfaces/DTOs).
2. Ajustar OrdenMantenimiento al contrato mínimo del Avance 1.
3. Reordenar DTOs en carpetas por módulo con nomenclatura unificada.
4. Limpiar Program.cs (DI) y verificar build.

## Estado
- [x] 1 — superficie API de Avance 2 eliminada
- [x] 2 — OrdenMantenimiento ajustado al contrato de Avance 1
- [x] 3 — DTOs reorganizados y nomenclatura Create/Update/List/Detail consolidada
- [x] 4 — DI limpiada y solución verificada con `dotnet build`

## Commits (evidencia)
- (ninguno aún — pendiente decisión del usuario)

## Nota de revisión nativa
- El intento de revisión nativa terminó en stop `lens_context_budget_exceeded`: el candidato
  completo excede el presupuesto de contexto del revisor. Opciones: partir en commits más
  chicos por módulo y revisar cada uno, o deshabilitar el switch de revisión para este clon.
