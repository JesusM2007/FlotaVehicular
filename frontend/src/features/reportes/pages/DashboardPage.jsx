import { useState } from "react"
import { Link, useSearchParams } from "react-router"
import { ArrowRight } from "lucide-react"
import EstadoError from "@/components/shared/EstadoError"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader } from "@/components/ui/card"
import EstadoBadge from "@/components/shared/EstadoBadge"
import { cantidad } from "@/features/catalogos/catalogos"
import FiltroPeriodo from "@/components/shared/FiltroPeriodo"
import { useConsulta } from "@/hooks/useConsulta"
import Cargando from "@/components/shared/Cargando"
import { reporteService } from "@/services/reporteService"

export default function DashboardPage() {
  const [params, setParams] = useSearchParams()
  const [revision, setRevision] = useState(0)
  const fechaDesde = params.get("fechaDesde") ?? ""
  const fechaHasta = params.get("fechaHasta") ?? ""
  const { result, error, loading } = useConsulta(reporteService.dashboard, { fechaDesde, fechaHasta }, revision)
  const dashboard = result?.data

  function aplicar(desde, hasta) {
    const nuevos = new URLSearchParams()
    if (desde) nuevos.set("fechaDesde", desde)
    if (hasta) nuevos.set("fechaHasta", hasta)
    setParams(nuevos)
  }

  function verOrdenes(idEstado) {
    const filtros = new URLSearchParams({ estado: idEstado })
    if (fechaDesde) filtros.set("fechaDesde", fechaDesde)
    if (fechaHasta) filtros.set("fechaHasta", fechaHasta)
    return `/ordenes?${filtros}`
  }

  return (
    <section className="grid grid-cols-1 gap-5">
      <h1 className="text-2xl font-semibold">Dashboard general</h1>
      <FiltroPeriodo key={`${fechaDesde}/${fechaHasta}`} fechaDesde={fechaDesde} fechaHasta={fechaHasta} onAplicar={aplicar}
        nota="El período filtra las órdenes por fecha de solicitud. Las alertas muestran la situación actual." />
      {loading && <Cargando>Cargando dashboard…</Cargando>}
      {error && <EstadoError error={error} onRetry={() => setRevision((n) => n + 1)} />}
      {dashboard && <>
        <section aria-labelledby="ordenes-estado" className="grid gap-3">
          <div className="flex flex-wrap items-baseline justify-between gap-2">
            <h2 id="ordenes-estado" className="text-lg font-semibold">Órdenes por estado</h2>
            <p className="text-sm text-muted-foreground">{cantidad(dashboard.totalOrdenes)} órdenes en total</p>
          </div>
          <div className="grid grid-cols-2 gap-2 sm:grid-cols-4">
            {dashboard.ordenesPorEstado.map((estado) => (
              <Link key={estado.idEstadoOrden} to={verOrdenes(estado.idEstadoOrden)}
                className="grid gap-2 rounded-lg border bg-card px-3 py-2.5 hover:border-primary hover:bg-muted/40 focus-visible:outline-2 focus-visible:outline-ring">
                <EstadoBadge estado={estado.nombre} />
                <span className="text-xl font-semibold tabular-nums">{cantidad(estado.cantidad)}</span>
              </Link>
            ))}
          </div>
          {dashboard.totalOrdenes === 0 && <p className="text-sm text-muted-foreground">No hay órdenes en el período consultado.</p>}
        </section>
        <div className="grid gap-4 md:grid-cols-2">
          <AlertasPreventivo alertas={dashboard.alertasPreventivo} />
          <AlertasStock alertas={dashboard.alertasStockBajo} />
        </div>
      </>}
    </section>
  )
}

function AlertasPreventivo({ alertas }) {
  return <Card className="min-w-0">
    <CardHeader className="flex flex-wrap items-center justify-between gap-2">
      <h2 className="font-semibold">Alertas de mantenimiento</h2>
      <Button asChild variant="ghost" size="sm">
        <Link to="/preventivo" aria-label="Ver todas las alertas de mantenimiento">Ver todos <ArrowRight /></Link>
      </Button>
    </CardHeader>
    <CardContent>
      {alertas.length === 0 ? <p className="text-sm text-muted-foreground">No hay vehículos próximos ni vencidos.</p> : (
        <ul className="max-h-96 divide-y overflow-y-auto">
          {alertas.map((item) => <li key={item.idActivo} className="flex flex-wrap items-start justify-between gap-x-3 gap-y-1 py-2 first:pt-0">
            <div className="min-w-0">
              <Link to={`/activos/${item.idActivo}`} className="text-sm font-medium hover:underline">{item.codigo} · {item.nombre}</Link>
              <p className="text-sm text-muted-foreground">{item.categoria}{item.porcentajeConsumido != null && ` · ${cantidad(item.porcentajeConsumido)} % consumido`}</p>
            </div>
            <EstadoBadge estado={item.estadoPreventivo} />
          </li>)}
        </ul>
      )}
    </CardContent>
  </Card>
}

function AlertasStock({ alertas }) {
  return <Card className="min-w-0">
    <CardHeader className="flex flex-wrap items-center justify-between gap-2">
      <h2 className="font-semibold">Alertas de stock bajo</h2>
      <Button asChild variant="ghost" size="sm">
        <Link to="/catalogos/repuestos?stock=bajo" aria-label="Ver todos los repuestos con stock bajo">Ver todos <ArrowRight /></Link>
      </Button>
    </CardHeader>
    <CardContent>
      {alertas.length === 0 ? <p className="text-sm text-muted-foreground">No hay repuestos bajo el mínimo.</p> : (
        <ul className="max-h-96 divide-y overflow-y-auto">
          {alertas.map((item) => <li key={item.idRepuesto} className="grid gap-1 py-2 first:pt-0">
            <Link to={`/catalogos/repuestos/${item.idRepuesto}`} state={{ filtros: "stock=bajo" }}
              className="text-sm font-medium hover:underline">{item.codigo} · {item.nombre}</Link>
            <p className="flex flex-wrap gap-x-3 text-sm text-muted-foreground">
              <span>Actual {cantidad(item.stockActual)}</span>
              <span>Mínimo {cantidad(item.stockMinimo)}</span>
              <span className="font-medium text-destructive">Faltante {cantidad(item.cantidadFaltante)}</span>
            </p>
            <p className="text-sm text-muted-foreground">Proveedor recomendado {item.proveedorRecomendado?.nombreProveedor ?? "—"}</p>
          </li>)}
        </ul>
      )}
    </CardContent>
  </Card>
}
