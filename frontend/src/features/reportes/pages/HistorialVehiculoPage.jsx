import EstadoBadge from "@/components/shared/EstadoBadge"
import { useState } from "react"
import { Link, useLocation, useParams, useSearchParams } from "react-router"
import { ArrowLeft, ArrowRight, ClipboardList, History } from "lucide-react"
import EstadoError from "@/components/shared/EstadoError"
import EstadoVacio from "@/components/shared/EstadoVacio"
import NotFound from "@/components/shared/NotFound"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader } from "@/components/ui/card"
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import { cantidad } from "@/features/catalogos/catalogos"
import FiltroPeriodo from "@/features/reportes/components/FiltroPeriodo"
import { useConsulta } from "@/hooks/useConsulta"
import { reporteService } from "@/services/reporteService"
import Cargando from "@/components/shared/Cargando"
import { formatDate } from "@/utils/format"

const fechaHora = new Intl.DateTimeFormat("es-CR", { dateStyle: "medium", timeStyle: "short" })

export default function HistorialVehiculoPage() {
  const { id } = useParams()
  const { state } = useLocation()
  if (!/^[1-9]\d*$/.test(id) || Number(id) > 2147483647) return <NotFound />

  return <Reporte key={id} id={id} desdeActivos={state?.from} desdeReportes={state?.desdeReportes} />
}

function Reporte({ id, desdeActivos, desdeReportes }) {
  const [params, setParams] = useSearchParams()
  const [revision, setRevision] = useState(0)
  const fechaDesde = params.get("fechaDesde") ?? ""
  const fechaHasta = params.get("fechaHasta") ?? ""
  const { result, error, loading } = useConsulta(reporteService.historialActivo, { id, fechaDesde, fechaHasta }, revision)
  const reporte = result?.data

  function aplicar(desde, hasta) {
    const nuevos = new URLSearchParams()
    if (desde) nuevos.set("fechaDesde", desde)
    if (hasta) nuevos.set("fechaHasta", hasta)
    setParams(nuevos, { state: { from: desdeActivos, desdeReportes } })
  }

  return <section className="grid grid-cols-1 gap-5">
    <Button asChild variant="outline" className="justify-self-start">
      <Link to={desdeReportes === undefined ? `/activos/${id}` : `/reportes/historial${desdeReportes}`}
        state={{ from: desdeActivos }}><ArrowLeft /> {desdeReportes === undefined ? "Volver al vehículo" : "Volver a reportes"}</Link>
    </Button>
    <h1 className="text-2xl font-semibold">Historial completo del vehículo</h1>
    <FiltroPeriodo key={`${fechaDesde}/${fechaHasta}`} fechaDesde={fechaDesde} fechaHasta={fechaHasta} onAplicar={aplicar}
      nota="El período filtra las órdenes por fecha de solicitud y los cambios de estado por fecha de cambio." />
    {loading && <Cargando>Cargando historial del vehículo…</Cargando>}
    {error && <EstadoError error={error} onRetry={error.status === 403 || error.status === 404
      ? undefined : () => setRevision((n) => n + 1)} />}
    {reporte && <>
      <Card>
        <CardHeader className="flex flex-wrap items-center justify-between gap-2">
          <h2 className="text-lg font-semibold">{reporte.vehiculo.codigo} · {reporte.vehiculo.nombre}</h2>
          <EstadoBadge estado={reporte.vehiculo.estadoActual} />
        </CardHeader>
        <CardContent>
          <dl className="grid gap-3 text-sm sm:grid-cols-3">
            <Dato etiqueta="Categoría" valor={reporte.vehiculo.categoria} />
            <Dato etiqueta="Fecha de adquisición" valor={formatDate(reporte.vehiculo.fechaAdquisicion)} />
            <Dato etiqueta="Fecha de registro" valor={reporte.vehiculo.fechaRegistro ? formatDate(reporte.vehiculo.fechaRegistro) : "Sin registro"} />
          </dl>
        </CardContent>
      </Card>
      <Resumen resumen={reporte.resumen} />
      <Card>
        <CardHeader><h2 className="font-semibold">Línea de tiempo</h2></CardHeader>
        <CardContent>
          {reporte.lineaTiempo.length === 0 ? <EstadoVacio mensaje="No hay órdenes ni cambios de estado en el período consultado." /> : (
            <ol className="grid gap-4 border-l pl-4">
              {reporte.lineaTiempo.map((evento) => (
                <Evento key={evento.tipoEvento === "OrdenMantenimiento" ? `orden-${evento.idOrdenMantenimiento}` : `estado-${evento.idHistorialEstadoActivo}`}
                  evento={evento} historial={{ idActivo: id, search: params.toString(), desdeActivos, desdeReportes }} />
              ))}
            </ol>
          )}
        </CardContent>
      </Card>
    </>}
  </section>
}

function Dato({ etiqueta, valor }) {
  return <div><dt className="text-muted-foreground">{etiqueta}</dt><dd className="font-medium">{valor}</dd></div>
}

function Resumen({ resumen }) {
  return <Card>
    <CardHeader><h2 className="font-semibold">Resumen de órdenes</h2></CardHeader>
    <CardContent className="grid gap-4">
      <dl className="grid grid-cols-2 gap-3 text-sm">
        <Dato etiqueta="Órdenes totales" valor={cantidad(resumen.totalOrdenes)} />
        <Dato etiqueta="Órdenes completadas" valor={cantidad(resumen.ordenesCompletadas)} />
      </dl>
      {resumen.ordenesPorTipo.length === 0 ? <p className="text-sm text-muted-foreground">No hay órdenes en este período.</p> : (
        <Table>
          <TableHeader><TableRow><TableHead>Tipo de mantenimiento</TableHead><TableHead>Órdenes</TableHead><TableHead>Completadas</TableHead></TableRow></TableHeader>
          <TableBody>{resumen.ordenesPorTipo.map((tipo) => (
            <TableRow key={tipo.idTipoMantenimiento}>
              <TableCell className="whitespace-normal">{tipo.tipoMantenimiento}</TableCell>
              <TableCell>{cantidad(tipo.totalOrdenes)}</TableCell>
              <TableCell>{cantidad(tipo.ordenesCompletadas)}</TableCell>
            </TableRow>
          ))}</TableBody>
        </Table>
      )}
    </CardContent>
  </Card>
}

function Evento({ evento, historial }) {
  const esOrden = evento.tipoEvento === "OrdenMantenimiento"
  const Icono = esOrden ? ClipboardList : History
  const fecha = /(?:Z|[+-]\d\d:\d\d)$/i.test(evento.fechaEvento) ? evento.fechaEvento : `${evento.fechaEvento}Z`
  return <li className="grid gap-2 rounded-lg border p-3 text-sm">
    <div className="flex flex-wrap items-center justify-between gap-2">
      <span className="flex items-center gap-2 font-medium"><Icono className="size-4 text-primary" aria-hidden="true" />
        {esOrden ? "Orden de mantenimiento" : "Cambio de estado"}</span>
      <time className="text-muted-foreground" dateTime={fecha}>{fechaHora.format(new Date(fecha))}</time>
    </div>
    {esOrden ? <>
      <div className="flex flex-wrap items-center gap-2">
        <Link to={`/ordenes/${evento.idOrdenMantenimiento}`} state={{ historialVehiculo: historial }}
          className="font-medium text-primary hover:underline">{evento.codigoOrden}</Link>
        <span>{evento.tipoMantenimiento}</span>
        <EstadoBadge estado={evento.estadoOrden} />
      </div>
      <dl className="flex flex-wrap gap-4">
        <Dato etiqueta="Fecha de solicitud" valor={formatDate(evento.fechaSolicitud)} />
        <Dato etiqueta="Fecha de cierre" valor={formatDate(evento.fechaCierre)} />
      </dl>
    </> : <>
      <div className="flex flex-wrap items-center gap-2">
        <EstadoBadge estado={evento.estadoAnterior} />
        <ArrowRight className="size-4" aria-label="a" />
        <EstadoBadge estado={evento.estadoNuevo} />
      </div>
      <p>{evento.usuario}{evento.codigoOrden && ` · Orden ${evento.codigoOrden}`}</p>
      {evento.observacion && <p className="whitespace-pre-wrap break-words text-muted-foreground">{evento.observacion}</p>}
    </>}
  </li>
}
