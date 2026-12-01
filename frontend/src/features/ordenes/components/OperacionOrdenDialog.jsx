import { useState } from "react"
import EstadoError from "@/components/shared/EstadoError"
import { campoNumero, cantidad } from "@/features/catalogos/catalogos"
import CatalogoDialog from "@/features/catalogos/components/CatalogoDialog"
import { useConsulta } from "@/hooks/useConsulta"
import { repuestoService } from "@/services/catalogoService"
import { ordenService } from "@/services/ordenService"
import Cargando from "@/components/shared/Cargando"
import { formatCurrency } from "@/utils/format"

export default function OperacionOrdenDialog({ id, operacion, onClose, onSaved }) {
  const [revision, setRevision] = useState(0)
  const asignar = operacion.tipo === "tecnico"
  const agregar = operacion.tipo === "repuesto"
  const consulta = useConsulta(asignar ? ordenService.tecnicosElegibles : agregar ? repuestoService.listar : null,
    { id }, revision)
  const opciones = consulta.result?.data ?? []

  if (!asignar && !agregar) {
    const tecnico = operacion.tecnico
    return <CatalogoDialog titulo="Registrar horas" descripcion={`Horas trabajadas por ${tecnico.nombreCompleto}.`}
      campos={[campoNumero("horas", "Horas *", 0.01, 24)]} textoGuardar="Registrar horas"
      guardar={(datos) => ordenService.registrarHoras(id, tecnico.idTecnico, datos)}
      onClose={onClose} onSaved={onSaved} />
  }

  const campos = asignar ? [{
    key: "idTecnico", label: "Técnico *", type: "select",
    opciones: opciones.map((item) => [item.idTecnico, [item.nombreCompleto, item.nivelCertificacion,
      `${formatCurrency(item.tarifaHora)} por hora`].filter(Boolean).join(" · ")]),
  }] : [{
    key: "idRepuesto", label: "Repuesto *", type: "select",
    opciones: opciones.map((item) => [item.idRepuesto,
      `${item.codigo} · ${item.nombre} · Disponible: ${cantidad(item.stockActual)} ${item.unidadMedida ?? ""}`.trim()]),
  }, campoNumero("cantidad", "Cantidad *", 0.01, 999999.99)]

  return <CatalogoDialog titulo={asignar ? "Asignar técnico" : "Agregar repuesto"}
    descripcion={asignar ? "Seleccione un técnico disponible con la especialidad requerida."
      : "Seleccione un repuesto e indique la cantidad. Si no hay existencias suficientes, el repuesto quedará pendiente."}
    campos={campos} deshabilitado={opciones.length === 0} textoGuardar={asignar ? "Asignar" : "Agregar repuesto"}
    guardar={(datos) => ordenService.ejecutar(id, asignar ? "tecnicos" : "repuestos", datos)}
    onClose={onClose} onSaved={onSaved}>
    {consulta.loading && <Cargando>Cargando opciones…</Cargando>}
    {consulta.error && <EstadoError error={consulta.error} onRetry={() => setRevision((n) => n + 1)} />}
    {consulta.result && opciones.length === 0 && <p>{asignar ? "No hay técnicos elegibles para esta orden." : "No hay repuestos en el catálogo."}</p>}
  </CatalogoDialog>
}
