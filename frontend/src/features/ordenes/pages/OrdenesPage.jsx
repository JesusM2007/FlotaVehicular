import EstadoBadge from "@/components/shared/EstadoBadge"
import { useState } from "react"
import { Link, useNavigate, useSearchParams } from "react-router"
import { Plus } from "lucide-react"
import { toast } from "sonner"
import EstadoError from "@/components/shared/EstadoError"
import EstadoVacio from "@/components/shared/EstadoVacio"
import FiltroPeriodo from "@/components/shared/FiltroPeriodo"
import Paginacion from "@/components/shared/Paginacion"
import { Button } from "@/components/ui/button"
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import { useAuth } from "@/hooks/useAuth"
import NuevaOrdenDialog from "@/features/ordenes/components/NuevaOrdenDialog"
import { useConsulta } from "@/hooks/useConsulta"
import { activoService } from "@/services/activoService"
import { catalogoService } from "@/services/catalogoService"
import { ordenService } from "@/services/ordenService"
import { ROL_ADMINISTRADOR, ROL_COORDINADOR_TECNICO, ROL_SOLICITANTE } from "@/schemas/usuarioSchema"
import Cargando from "@/components/shared/Cargando"
import { formatDate } from "@/utils/format"

const PAGE_SIZE = 10
const columnas = ["Código", "Vehículo", "Tipo", "Prioridad", "Solicitud", "Estado", "Días en el estado actual", "Acciones"]

function parametroPositivo(valor, maximo = 2147483647) {
  const numero = Number(valor)
  return /^[1-9]\d*$/.test(valor ?? "") && numero <= maximo ? numero : undefined
}

export default function OrdenesPage() {
  const { usuario } = useAuth()
  const navigate = useNavigate()
  const [params, setParams] = useSearchParams()
  const [revision, setRevision] = useState(0)
  const [nuevaOrden, setNuevaOrden] = useState(false)
  const solicitante = usuario.rol === ROL_SOLICITANTE
  const coordinador = usuario.rol === ROL_COORDINADOR_TECNICO
  const puedeCrear = solicitante || usuario.rol === ROL_ADMINISTRADOR
  const page = parametroPositivo(params.get("page"), 214748365) ?? 1
  const filtroEstado = params.get("estado")
  const estado = parametroPositivo(filtroEstado)
  const pendientesGestion = coordinador && !estado && filtroEstado !== "todos"
  const activo = parametroPositivo(params.get("activo"))
  const fechaDesde = params.get("fechaDesde") ?? ""
  const fechaHasta = params.get("fechaHasta") ?? ""
  const ordenes = useConsulta(ordenService.buscar, {
    pageNumber: page, pageSize: PAGE_SIZE, idEstadoOrden: estado, idActivo: activo, fechaDesde, fechaHasta,
    pendientesGestion: pendientesGestion || undefined,
  }, revision)
  const estados = useConsulta(catalogoService.estadosOrden, null, revision)
  const activos = useConsulta(activoService.listar, null, revision)
  const reintentar = () => setRevision((anterior) => anterior + 1)
  const filas = ordenes.result?.data ?? []

  function actualizar(campo, valor) {
    const siguientes = new URLSearchParams(params)
    if (campo !== "page") siguientes.delete("page")
    if (valor) siguientes.set(campo, valor)
    else siguientes.delete(campo)
    setParams(siguientes)
  }

  function aplicarPeriodo(desde, hasta) {
    const siguientes = new URLSearchParams(params)
    siguientes.delete("page")
    if (desde) siguientes.set("fechaDesde", desde)
    else siguientes.delete("fechaDesde")
    if (hasta) siguientes.set("fechaHasta", hasta)
    else siguientes.delete("fechaHasta")
    setParams(siguientes)
  }

  function cambiarEstado(campo, valor) {
    actualizar(campo, coordinador && valor === "" ? "todos" : valor)
  }

  return (
    <section className="grid grid-cols-1 gap-5">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-2xl font-semibold">{solicitante ? "Mis solicitudes" : "Órdenes de mantenimiento"}</h1>
        {puedeCrear && <Button onClick={() => setNuevaOrden(true)}><Plus /> Nueva solicitud</Button>}
      </div>
      <div className="flex flex-wrap items-end gap-3">
        <Filtro id="estado" etiqueta="Estado" valor={pendientesGestion ? "pendientes" : estado}
          consulta={estados} cambiar={cambiarEstado}
          opcionInicial={coordinador ? ["pendientes", "Pendientes de gestión"] : undefined}
          opciones={(estados.result?.data ?? []).map((item) => [item.idEstadoOrden, item.nombre])} />
        <Filtro id="activo" etiqueta="Vehículo" valor={activo} consulta={activos} cambiar={actualizar}
          opciones={(activos.result?.data ?? []).map((item) => [item.idActivo, `${item.codigo} · ${item.nombre}`])} />
        {(estado || activo || fechaDesde || fechaHasta || (coordinador && filtroEstado === "todos")) &&
          <Button variant="outline" onClick={() => setParams({})}>Restablecer filtros</Button>}
      </div>
      <FiltroPeriodo key={`${fechaDesde}/${fechaHasta}`} fechaDesde={fechaDesde} fechaHasta={fechaHasta}
        onAplicar={aplicarPeriodo} nota="Período de la fecha de solicitud." />
      {(estados.error || activos.error) && <EstadoError error={estados.error ?? activos.error} onRetry={reintentar} />}
      {ordenes.loading && <Cargando>Cargando órdenes…</Cargando>}
      {ordenes.error && <EstadoError error={ordenes.error} onRetry={reintentar} />}
      {ordenes.result && (filas.length === 0 ? (
        <EstadoVacio mensaje="No hay órdenes para esta consulta.">
          {page > 1 && <Button variant="outline" onClick={() => actualizar("page", "")}>Volver a la primera página</Button>}
        </EstadoVacio>
      ) : (
        <>
          <div className="rounded-lg border bg-card">
            <Table>
              <TableHeader><TableRow>{columnas.map((columna) => <TableHead key={columna}>{columna}</TableHead>)}</TableRow></TableHeader>
              <TableBody>
                {filas.map((orden) => (
                  <TableRow key={orden.idOrdenMantenimiento}>
                    <TableCell className="font-medium">{orden.codigo}</TableCell>
                    <TableCell className="whitespace-normal">{orden.codigoActivo} · {orden.nombreActivo}</TableCell>
                    <TableCell className="whitespace-normal">{orden.nombreTipoMantenimiento}</TableCell>
                    <TableCell>{orden.prioridad}</TableCell>
                    <TableCell>{formatDate(orden.fechaSolicitud)}</TableCell>
                    <TableCell><EstadoBadge estado={orden.nombreEstadoOrden} /></TableCell>
                    <TableCell>{orden.diasEnEstadoActual}</TableCell>
                    <TableCell><Button variant="outline" size="sm" asChild>
                      <Link to={`/ordenes/${orden.idOrdenMantenimiento}`} state={{ filtros: params.toString() }}
                        aria-label={`Ver detalle de ${orden.codigo}`}>Ver detalle</Link>
                    </Button></TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </div>
          <Paginacion page={page} totalPages={ordenes.result.totalPages} totalCount={ordenes.result.totalRecords}
            onPageChange={(valor) => actualizar("page", valor === 1 ? "" : String(valor))} />
        </>
      ))}
      {puedeCrear && nuevaOrden && <NuevaOrdenDialog activos={activos} reintentarActivos={reintentar}
        onClose={() => setNuevaOrden(false)} onSaved={(orden) => {
          setNuevaOrden(false)
          toast.success(`Solicitud ${orden.codigo} registrada.`)
          navigate(`/ordenes/${orden.idOrdenMantenimiento}`, { state: { filtros: params.toString() } })
        }} />}
    </section>
  )
}

function Filtro({ id, etiqueta, valor, consulta, cambiar, opciones, opcionInicial }) {
  const seleccionado = opcionInicial?.[0] === valor || opciones.some(([clave]) => clave === valor)
  return (
    <div className="grid gap-1 text-sm">
      <label htmlFor={`ordenes-${id}`}>{etiqueta}</label>
      <select id={`ordenes-${id}`} value={valor ?? ""} disabled={consulta.loading || Boolean(consulta.error)}
        onChange={(event) => cambiar(id, event.target.value)}
        className="h-9 max-w-72 rounded-md border border-input bg-background px-3 disabled:opacity-60">
        <option value="">{consulta.loading ? "Cargando…" : "Todos"}</option>
        {opcionInicial && <option value={opcionInicial[0]}>{opcionInicial[1]}</option>}
        {valor && !seleccionado && <option value={valor}>ID {valor}</option>}
        {opciones.map(([clave, nombre]) => <option key={clave} value={clave}>{nombre}</option>)}
      </select>
    </div>
  )
}
