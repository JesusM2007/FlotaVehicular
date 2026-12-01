import { useState } from "react"
import EstadoError from "@/components/shared/EstadoError"
import CatalogoDialog from "@/features/catalogos/components/CatalogoDialog"
import { prioridadOrden } from "@/features/ordenes/accionesOrden"
import { useConsulta } from "@/hooks/useConsulta"
import { catalogoService } from "@/services/catalogoService"
import Cargando from "@/components/shared/Cargando"
import { ordenService } from "@/services/ordenService"

export default function NuevaOrdenDialog({ activos, reintentarActivos, onClose, onSaved }) {
  const [revision, setRevision] = useState(0)
  const [idActivo, setIdActivo] = useState("")
  const tipos = useConsulta(catalogoService.tiposMantenimiento, null, revision)
  const vehiculos = (activos.result?.data ?? []).filter((item) => item.nombreEstado !== "Dado de Baja")
  const seleccionado = vehiculos.find((item) => String(item.idActivo) === idActivo)
  const modalidades = (tipos.result?.data ?? []).filter((tipo) => tipo.modalidad !== "Preventivo")

  return (
    <CatalogoDialog titulo="Nueva solicitud" descripcion="Indique el vehículo y el mantenimiento requerido."
      campos={[
        { key: "idActivo", label: "Vehículo *", type: "select", onChange: (event) => setIdActivo(event.target.value),
          opciones: vehiculos.map((item) => [item.idActivo, `${item.codigo} · ${item.nombre} · ${item.nombreEstado}`]) },
        { key: "idTipoMantenimiento", label: "Tipo de mantenimiento *", type: "select",
          opciones: modalidades.map((tipo) => [tipo.idTipoMantenimiento, tipo.nombre]) },
        prioridadOrden,
        { key: "motivo", label: "Motivo *", type: "textarea", minLength: 10, maxLength: 2000 },
      ]} guardar={ordenService.crear} onClose={onClose} onSaved={onSaved}
      deshabilitado={!vehiculos.length || !modalidades.length} textoGuardar="Crear solicitud">
      {(activos.loading || tipos.loading) && <Cargando>Cargando opciones…</Cargando>}
      {activos.error && <EstadoError error={activos.error} onRetry={reintentarActivos} />}
      {tipos.error && <EstadoError error={tipos.error} onRetry={() => setRevision((n) => n + 1)} />}
      {activos.result && !vehiculos.length && <p>No hay vehículos disponibles para la solicitud.</p>}
      {tipos.result && !modalidades.length && <p>No hay tipos de mantenimiento para solicitudes manuales.</p>}
      {seleccionado?.nombreEstado === "En Mantenimiento" && (
        <p role="status" className="rounded-md border border-amber-300 bg-amber-50 p-3 text-amber-950">
          Este activo está en mantenimiento; solo se permiten órdenes de emergencia.
        </p>
      )}
    </CatalogoDialog>
  )
}
