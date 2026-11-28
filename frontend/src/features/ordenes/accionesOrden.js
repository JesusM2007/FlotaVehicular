export const prioridadOrden = {
  key: "prioridad", label: "Prioridad *", type: "select", valorTexto: true,
  opciones: [["Baja", "Baja"], ["Media", "Media"], ["Alta", "Alta"], ["Critica", "Crítica"]],
}

const observacion = { key: "observacion", label: "Observación", type: "textarea", maxLength: 1000, opcional: true }

export const accionesOrden = new Map([
  ["Diagnosticar", { ruta: "diagnosticar", campos: [
    { key: "diagnostico", label: "Diagnóstico *", type: "textarea", minLength: 10, maxLength: 2000 },
    prioridadOrden,
  ] }],
  ["Aprobar", { ruta: "aprobar", campos: [
    { key: "fechaProgramada", label: "Fecha programada *", type: "date" },
  ] }],
  ["Rechazar", { ruta: "rechazar", campos: [observacion] }],
  ["Iniciar ejecución", { ruta: "iniciar", campos: [] }],
  ["Reanudar", { ruta: "reanudar", campos: [] }],
  ["Completar", { ruta: "completar", campos: [] }],
  ["Cancelar", { ruta: "cancelar", campos: [observacion] }],
])
