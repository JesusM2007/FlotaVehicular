import { useState } from "react"
import { Link, useLocation, useParams } from "react-router"
import { toast } from "sonner"
import EstadoError from "@/components/shared/EstadoError"
import EstadoVacio from "@/components/shared/EstadoVacio"
import NotFound from "@/components/shared/NotFound"
import Paginacion from "@/components/shared/Paginacion"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Table, TableBody, TableCell, TableFooter, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import { useAuth } from "@/context/authSession"
import { cantidad } from "@/features/catalogos/catalogos"
import CatalogoDialog from "@/features/catalogos/components/CatalogoDialog"
import { accionesOrden } from "@/features/ordenes/accionesOrden"
import OperacionOrdenDialog from "@/features/ordenes/components/OperacionOrdenDialog"
import { useConsultaCatalogo } from "@/hooks/useConsultaCatalogo"
import { ROL_COORDINADOR_TECNICO } from "@/schemas/usuarioSchema"
import { ordenService } from "@/services/ordenService"
import { formatCurrency, formatDate } from "@/utils/format"

const fechaHora = new Intl.DateTimeFormat("es-CR", { dateStyle: "medium", timeStyle: "short" })
const pasosOrden = ["Solicitada", "Diagnosticada", "Aprobada", "En Ejecución", "Completada"]

export default function OrdenDetallePage() {
  const { id } = useParams()
  const { state } = useLocation()
  if (!/^[1-9]\d*$/.test(id) || Number(id) > 2147483647) return <NotFound />

  const filtros = typeof state?.filtros === "string" ? state.filtros : ""
  const historial = state?.historialVehiculo
  const vieneDelHistorial = /^[1-9]\d*$/.test(historial?.idActivo)
  const vehiculo = vieneDelHistorial ? historial : state?.vehiculo
  let regreso = { to: filtros ? `/ordenes?${filtros}` : "/ordenes", texto: "Volver al listado" }
  if (/^[1-9]\d*$/.test(vehiculo?.idActivo)) {
    regreso = {
      to: vieneDelHistorial
        ? { pathname: `/activos/${vehiculo.idActivo}/historial`, search: vehiculo.search }
        : `/activos/${vehiculo.idActivo}`,
      state: { from: vehiculo.desdeActivos },
      texto: vieneDelHistorial ? "Volver al historial" : "Volver al vehículo",
    }
  }
  return <Detalle key={id} id={id} regreso={regreso} />
}

function Detalle({ id, regreso }) {
  const { usuario } = useAuth()
  const [revision, setRevision] = useState(0)
  const [accion, setAccion] = useState(null)
  const [operacion, setOperacion] = useState(null)
  const ruta = `OrdenesMantenimiento/${id}`
  const consulta = useConsultaCatalogo(ruta, null, revision)
  const orden = consulta.result?.data
  const disponibles = (orden?.accionesDisponibles ?? []).filter((nombre) => accionesOrden.has(nombre))
  const puedeEjecutar = usuario.rol === ROL_COORDINADOR_TECNICO && orden?.nombreEstadoOrden === "En Ejecución"
  const recargar = () => setRevision((n) => n + 1)

  function alGuardarOperacion(resultado) {
    if (operacion.tipo === "repuesto" && resultado.estado === "Pendiente") {
      toast.warning(`Stock insuficiente de ${resultado.codigoRepuesto}`, {
        description: `Disponible: ${cantidad(resultado.stockDisponible)}. Requerido: ${cantidad(resultado.cantidad)}. La orden pasó a ${resultado.nombreEstadoOrden}.`,
      })
    } else {
      const mensajes = { tecnico: "Técnico asignado.", horas: "Horas registradas.", repuesto: "Repuesto consumido." }
      toast.success(mensajes[operacion.tipo])
    }
    setOperacion(null)
    recargar()
  }

  return (
    <section className="grid grid-cols-1 gap-5">
      <Button asChild variant="outline" className="justify-self-start">
        <Link to={regreso.to} state={regreso.state}>
          {regreso.texto}
        </Link>
      </Button>
      {consulta.loading && <p role="status">Cargando orden…</p>}
      {consulta.error && <EstadoError error={consulta.error}
        onRetry={consulta.error.status === 404 || consulta.error.status === 403 ? undefined : recargar} />}
      {orden && (
        <>
          <div className="flex flex-wrap items-center gap-3">
            <h1 className="text-2xl font-semibold">{orden.codigo}</h1>
            <Badge variant="secondary">{orden.nombreEstadoOrden}</Badge>
          </div>
          <ProgresoOrden estado={orden.nombreEstadoOrden} />
          {disponibles.length > 0 && (
            <div className="flex flex-wrap gap-2" role="group" aria-label="Acciones de la orden">
              {disponibles.map((nombre) => (
                <Button key={nombre} variant={nombre === "Cancelar" || nombre === "Rechazar" ? "destructive" : "default"}
                  onClick={() => setAccion(nombre)}>{nombre}</Button>
              ))}
            </div>
          )}
          <div className="grid gap-4 md:grid-cols-2">
            <DatosOrden titulo="Datos de la orden" datos={[
              ["Tipo", orden.nombreTipoMantenimiento], ["Prioridad", orden.prioridad],
              ["Solicitante", orden.nombreUsuarioSolicitante], ["Días en el estado actual", orden.diasEnEstadoActual],
              ["Fecha de solicitud", formatDate(orden.fechaSolicitud)], ["Fecha programada", formatDate(orden.fechaProgramada)],
              ["Fecha de cierre", formatDate(orden.fechaCierre)],
            ]} />
            <DatosOrden titulo="Vehículo" datos={[
              ["Código", orden.codigoActivo], ["Nombre", orden.nombreActivo], ["Categoría", orden.categoriaActivo],
              ["Estado actual", orden.estadoActivo],
            ]}>
              <Button asChild variant="outline" size="sm" className="mt-4"><Link to={`/activos/${orden.idActivo}`}>Ver vehículo</Link></Button>
            </DatosOrden>
          </div>
          <DatosOrden titulo="Motivo y diagnóstico" datos={[["Motivo", orden.motivo], ["Diagnóstico", orden.diagnostico]]} />
          <TablaDetalle titulo="Técnicos y horas"
            columnas={["Técnico", "Especialidad", "Horas", "Tarifa por hora", "Mano de obra", ...(puedeEjecutar ? ["Acciones"] : [])]}
            accion={puedeEjecutar && <Button size="sm" onClick={() => setOperacion({ tipo: "tecnico" })}>Asignar técnico</Button>}
            filas={(orden.tecnicos ?? []).map((item) => ({ id: item.idTecnico, celdas: [
              item.nombreCompleto, item.nombreEspecialidad, cantidad(item.horasTrabajadas),
              formatCurrency(item.tarifaHoraAplicada), formatCurrency(item.costoManoObra),
              ...(puedeEjecutar ? [<Button key="horas" variant="outline" size="sm" aria-label={`Registrar horas de ${item.nombreCompleto}`}
                onClick={() => setOperacion({ tipo: "horas", tecnico: item })}>Registrar horas</Button>] : []),
            ] }))} vacio="No hay técnicos asignados."
            resumen={{ etiqueta: "Total", colSpan: 2, valores: [cantidad(orden.totalHoras), "", formatCurrency(orden.costoManoObra)] }} />
          <TablaDetalle titulo="Repuestos" columnas={["Código", "Repuesto", "Cantidad", "Stock disponible", "Costo unitario", "Subtotal", "Estado"]}
            accion={puedeEjecutar && <Button size="sm" onClick={() => setOperacion({ tipo: "repuesto" })}>Agregar repuesto</Button>}
            filas={[...(orden.repuestosPendientes ?? []), ...(orden.repuestosConsumidos ?? [])].map((item, indice) => {
              const pendiente = item.estado === "Pendiente"
              return { id: `${item.idRepuesto}-${indice}`, celdas: [
                item.codigo, item.nombre, cantidad(item.cantidad), cantidad(item.stockDisponible),
                item.costoUnitarioAplicado == null ? "—" : formatCurrency(item.costoUnitarioAplicado),
                pendiente ? "—" : formatCurrency(item.subtotal),
                <Badge key="estado" variant={pendiente ? "outline" : "secondary"}
                  className={pendiente ? "border-amber-300 bg-amber-50 text-amber-950" : undefined}>{item.estado}</Badge>,
              ] }
            })} vacio="No hay repuestos en esta orden."
            resumen={{ etiqueta: "Subtotal de repuestos", colSpan: 5, valores: [formatCurrency(orden.subtotalRepuestos)] }} />
          <DatosOrden titulo="Costos" datos={[
            ["Subtotal de repuestos", formatCurrency(orden.subtotalRepuestos)],
            ["Mano de obra", formatCurrency(orden.costoManoObra)], ["Costo total", formatCurrency(orden.costoTotal)],
          ]} />
          <HistorialOrden ruta={`${ruta}/historial`} />
          {accion && <AccionOrdenDialog orden={orden} accion={accion} onClose={() => setAccion(null)}
            onSaved={(actualizada) => {
              setAccion(null)
              toast.success(`${orden.codigo} · ${actualizada.nombreEstadoOrden}`)
              recargar()
            }} />}
          {operacion && <OperacionOrdenDialog id={id} operacion={operacion} onClose={() => setOperacion(null)} onSaved={alGuardarOperacion} />}
        </>
      )}
    </section>
  )
}

function ProgresoOrden({ estado }) {
  const actual = pasosOrden.indexOf(estado)
  const requiereRepuesto = estado === "En Espera de Repuesto"
  return (
    <div className="grid gap-2 rounded-lg border bg-card p-3">
      <ol aria-label="Progreso de la orden" className="grid grid-cols-2 gap-2 text-sm sm:grid-cols-5">
        {pasosOrden.map((paso, indice) => (
          <li key={paso} aria-current={paso === estado ? "step" : undefined}
            className={indice <= actual ? "rounded-md bg-primary/10 px-2 py-1 font-medium" : "rounded-md bg-muted px-2 py-1 text-muted-foreground"}>
            {paso}
          </li>
        ))}
      </ol>
      {actual < 0 && estado && <Badge variant={requiereRepuesto ? "outline" : "destructive"}
        className={requiereRepuesto ? "border-amber-300 bg-amber-50 text-amber-950" : undefined}>{estado}</Badge>}
    </div>
  )
}

function AccionOrdenDialog({ orden, accion, onClose, onSaved }) {
  const [fechaMinima] = useState(() => new Date().toISOString().slice(0, 10))
  const configuracion = accionesOrden.get(accion)
  const campos = accion === "Aprobar"
    ? configuracion.campos.map((campo) => ({ ...campo, min: fechaMinima }))
    : configuracion.campos
  const descripcion = accion === "Completar"
    ? `Confirme el cierre de la orden ${orden.codigo}. El costo total es ${formatCurrency(orden.costoTotal)}.`
    : `Confirme la acción para la orden ${orden.codigo}.`

  return <CatalogoDialog titulo={`${accion} · ${orden.codigo}`} descripcion={descripcion} campos={campos}
    inicial={{ prioridad: orden.prioridad }}
    guardar={(datos) => ordenService.ejecutar(orden.idOrdenMantenimiento, configuracion.ruta, campos.length ? datos : undefined)}
    onClose={onClose} onSaved={onSaved} textoGuardar="Confirmar" />
}

function DatosOrden({ titulo, datos, children }) {
  return (
    <Card>
      <CardHeader><CardTitle>{titulo}</CardTitle></CardHeader>
      <CardContent>
        <dl className="grid gap-3 text-sm sm:grid-cols-2">
          {datos.map(([etiqueta, valor]) => (
            <div key={etiqueta}>
              <dt className="text-muted-foreground">{etiqueta}</dt>
              <dd className="whitespace-pre-wrap break-words">{valor ?? "—"}</dd>
            </div>
          ))}
        </dl>
        {children}
      </CardContent>
    </Card>
  )
}

function TablaDetalle({ titulo, columnas, filas, vacio, accion, resumen }) {
  return (
    <Card>
      <CardHeader className="flex flex-wrap items-center justify-between gap-2"><CardTitle>{titulo}</CardTitle>{accion}</CardHeader>
      <CardContent>
        {filas.length === 0 ? <p className="text-sm text-muted-foreground">{vacio}</p> : (
          <Table>
            <TableHeader><TableRow>{columnas.map((nombre) => <TableHead key={nombre}>{nombre}</TableHead>)}</TableRow></TableHeader>
            <TableBody>{filas.map(({ id, celdas }) => (
              <TableRow key={id}>{columnas.map((nombre, indice) => <TableCell key={nombre}>{celdas[indice] ?? "—"}</TableCell>)}</TableRow>
            ))}</TableBody>
            <TableFooter>
              <TableRow>
                <TableCell colSpan={resumen.colSpan} className="font-medium">{resumen.etiqueta}</TableCell>
                {columnas.slice(resumen.colSpan).map((nombre, indice) => <TableCell key={nombre}>{resumen.valores[indice]}</TableCell>)}
              </TableRow>
            </TableFooter>
          </Table>
        )}
      </CardContent>
    </Card>
  )
}

function HistorialOrden({ ruta }) {
  const [pagina, setPagina] = useState(1)
  const [revision, setRevision] = useState(0)
  const { result, loading, error } = useConsultaCatalogo(ruta, { pageNumber: pagina, pageSize: 10 }, revision)
  return (
    <Card>
      <CardHeader><CardTitle>Historial de estados</CardTitle></CardHeader>
      <CardContent className="grid gap-4">
        {loading && <p role="status">Cargando historial…</p>}
        {error && <EstadoError error={error} onRetry={() => setRevision((n) => n + 1)} />}
        {result?.data.length === 0 && <EstadoVacio mensaje="No hay cambios de estado registrados." />}
        {result?.data.length > 0 && (
          <ol className="grid gap-3">
            {result.data.map((evento) => (
              <li key={evento.idHistorialEstadoOrden} className="grid gap-2 rounded-md border p-3 text-sm">
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <div className="flex flex-wrap items-center gap-2">
                    {evento.estadoAnterior && <><Badge variant="outline">{evento.estadoAnterior}</Badge><span aria-label="a">→</span></>}
                    <Badge variant="secondary">{evento.estadoNuevo}</Badge>
                  </div>
                  <time dateTime={evento.fechaCambio} className="text-muted-foreground">
                    {fechaHora.format(new Date(/(?:Z|[+-]\d\d:\d\d)$/i.test(evento.fechaCambio) ? evento.fechaCambio : evento.fechaCambio + "Z"))}
                  </time>
                </div>
                <p>{evento.usuario}</p>
                {evento.observacion && <p className="whitespace-pre-wrap break-words text-muted-foreground">{evento.observacion}</p>}
              </li>
            ))}
          </ol>
        )}
        {result && <Paginacion page={pagina} totalPages={result.totalPages} totalCount={result.totalRecords} onPageChange={setPagina} />}
      </CardContent>
    </Card>
  )
}
