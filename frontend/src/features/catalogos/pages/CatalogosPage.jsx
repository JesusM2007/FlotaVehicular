import { useCallback, useState } from "react"
import { Link, NavLink, Navigate, useParams, useSearchParams } from "react-router"
import { Plus } from "lucide-react"
import { toast } from "sonner"
import EstadoError from "@/components/shared/EstadoError"
import EstadoVacio from "@/components/shared/EstadoVacio"
import NotFound from "@/components/shared/NotFound"
import Paginacion from "@/components/shared/Paginacion"
import { Badge } from "@/components/ui/badge"
import { Button, buttonVariants } from "@/components/ui/button"
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import { useAuth } from "@/context/authSession"
import { catalogos } from "@/features/catalogos/catalogos"
import CatalogoConfirmar from "@/features/catalogos/components/CatalogoConfirmar"
import CatalogoDialog from "@/features/catalogos/components/CatalogoDialog"
import StockBadge from "@/features/catalogos/components/StockBadge"
import { useConsultaCatalogo } from "@/hooks/useConsultaCatalogo"
import { useAlertasStock } from "@/hooks/useAlertasStock"
import { ROL_ADMINISTRADOR } from "@/schemas/usuarioSchema"
import { catalogoService } from "@/services/catalogoService"

const TAMANO = 10

export default function CatalogosPage() {
  const { catalogo } = useParams()
  if (!catalogo) return <Navigate to="/catalogos/categorias" replace />
  if (!Object.hasOwn(catalogos, catalogo)) return <NotFound />
  return <Listado key={catalogo} tipo={catalogo} />
}

function Listado({ tipo }) {
  const config = catalogos[tipo]
  const { usuario } = useAuth()
  const admin = usuario.rol === ROL_ADMINISTRADOR
  const [params, setParams] = useSearchParams()
  const [revision, setRevision] = useState(0)
  const [formulario, setFormulario] = useState(null)
  const [eliminar, setEliminar] = useState(null)
  const pagina = Number(params.get("page")) || 1
  const page = Number.isInteger(pagina) && pagina >= 1 && pagina <= 214748365 ? pagina : 1
  const esTecnico = tipo === "tecnicos"
  const stockBajo = tipo === "repuestos" && params.get("stock") === "bajo"
  const especialidad = params.get("especialidad") ?? ""
  const disponible = params.get("disponible") ?? ""
  const ruta = esTecnico ? "Tecnicos/search" : stockBajo ? "Repuestos/stock-bajo"
    : `${config.ruta}/pagination/${page}/${TAMANO}`
  const consulta = useConsultaCatalogo(ruta, esTecnico ? {
    pageNumber: page, pageSize: TAMANO, idEspecialidad: especialidad, disponible,
  } : null, revision)
  const opciones = useConsultaCatalogo(esTecnico ? "Especialidades" : null, null, revision)
  const datos = consulta.result?.data ?? []
  const lista = stockBajo ? datos.slice((page - 1) * TAMANO, page * TAMANO) : datos
  const total = stockBajo ? datos.length : consulta.result?.totalRecords ?? 0
  const paginas = stockBajo ? Math.ceil(total / TAMANO) : consulta.result?.totalPages ?? 0
  const recargar = useCallback(() => setRevision((prev) => prev + 1), [])
  const { estado: estadoAlertas, avisos, cerrarAvisos } = useAlertasStock(admin && tipo === "repuestos", recargar)

  function cambiarParametro(campo, valor) {
    const siguiente = new URLSearchParams(params)
    if (campo !== "page") siguiente.delete("page")
    if (valor) siguiente.set(campo, valor)
    else siguiente.delete(campo)
    setParams(siguiente)
  }

  return (
    <section className="grid gap-5">
      <nav aria-label="Catálogos" className="flex flex-wrap gap-2">
        {Object.entries(catalogos).map(([clave, opcion]) => (
          <NavLink key={clave} to={`/catalogos/${clave}`}
            className={({ isActive }) => buttonVariants({ variant: isActive ? "default" : "outline", size: "sm" })}>
            {opcion.titulo}
          </NavLink>
        ))}
      </nav>
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-2xl font-semibold">{config.titulo}</h1>
        {admin && <Button onClick={() => setFormulario({ fila: null })}><Plus /> Agregar {config.entidad}</Button>}
      </div>
      {esTecnico && (
        <div className="grid gap-3">
          {opciones.error && <EstadoError error={opciones.error} onRetry={recargar} />}
          <div className="flex flex-wrap gap-3">
            <Filtro id="especialidad" label="Especialidad" value={especialidad} onChange={cambiarParametro}
              opciones={(opciones.result?.data ?? []).map((e) => [e.idEspecialidad, e.nombre])} />
            <Filtro id="disponible" label="Disponibilidad" value={disponible} onChange={cambiarParametro}
              opciones={[["true", "Disponible"], ["false", "No disponible"]]} />
          </div>
        </div>
      )}
      {tipo === "repuestos" && (
        <div className="flex flex-wrap items-end justify-between gap-3">
          <Filtro id="stock" label="Estado del stock" value={stockBajo ? "bajo" : ""} onChange={cambiarParametro}
            opciones={[["bajo", "Stock bajo el mínimo"]]} />
          {estadoAlertas && <p role="status" className="text-sm text-muted-foreground">{estadoAlertas}</p>}
        </div>
      )}
      {estadoAlertas && avisos.length > 0 && (
        <div className="flex flex-wrap items-start justify-between gap-3 rounded-lg border border-amber-300 bg-amber-50 p-4 text-sm text-amber-950 dark:border-amber-800 dark:bg-amber-950 dark:text-amber-100">
          <div role="alert">
            <h2 className="font-semibold">Alertas de stock bajo</h2>
            <ul className="mt-1 grid gap-1">
              {avisos.map(({ codigo, nombre, actual, minimo }) => (
                <li key={codigo}>{codigo} · {nombre}. Existencias: {actual}. Mínimo: {minimo}.</li>
              ))}
            </ul>
          </div>
          <Button type="button" variant="outline" size="sm" onClick={cerrarAvisos}>Cerrar alertas</Button>
        </div>
      )}
      {consulta.loading ? <p role="status">Cargando {config.titulo.toLowerCase()}…</p>
        : consulta.error ? <EstadoError error={consulta.error} onRetry={recargar} />
        : lista.length === 0 ? (
          <EstadoVacio mensaje="No hay registros para esta página.">
            {page > 1 && <Button variant="outline" onClick={() => cambiarParametro("page", "")}>Volver a la primera página</Button>}
          </EstadoVacio>
        ) : (
          <div className="rounded-lg border bg-card">
            <Table>
              <TableHeader>
                <TableRow>
                  {config.columnas.map(([key, label]) => <TableHead key={key}>{label}</TableHead>)}
                  {(config.detalle || admin) && <TableHead>Acciones</TableHead>}
                </TableRow>
              </TableHeader>
              <TableBody>
                {lista.map((fila) => (
                  <TableRow key={fila[config.id]}>
                    {config.columnas.map(([key, , render]) => (
                      <TableCell key={key} className="max-w-80 whitespace-normal">
                        {key === "stockStatus" ? <StockBadge faltante={fila.cantidadFaltante} />
                          : key === "disponible" ? <Badge variant="secondary">{render(fila[key], fila)}</Badge>
                            : render ? render(fila[key], fila) : fila[key] ?? "—"}
                      </TableCell>
                    ))}
                    {(config.detalle || admin) && (
                      <TableCell>
                        <div className="flex flex-wrap gap-2">
                          {config.detalle && <Button asChild variant="outline" size="sm">
                            <Link to={`/catalogos/${tipo}/${fila[config.id]}`} state={{ filtros: params.toString() }}>Ver detalle</Link>
                          </Button>}
                          {admin && <Button variant="outline" size="sm" onClick={() => setFormulario({ fila })}>Editar</Button>}
                          {admin && <Button variant="ghost" size="sm" onClick={() => setEliminar(fila)}>Eliminar</Button>}
                        </div>
                      </TableCell>
                    )}
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </div>
        )}
      {!consulta.loading && !consulta.error && <Paginacion page={page} totalPages={paginas} totalCount={total}
        onPageChange={(valor) => cambiarParametro("page", valor === 1 ? "" : String(valor))} />}
      {formulario && (
        <CatalogoDialog titulo={formulario.fila ? `Editar ${config.entidad}` : `Agregar ${config.entidad}`}
          descripcion="Complete los campos del registro."
          campos={config.campos} inicial={formulario.fila}
          guardar={(body) => catalogoService.guardar(
            formulario.fila ? `${config.ruta}/${formulario.fila[config.id]}` : config.ruta, body, Boolean(formulario.fila))}
          onClose={() => setFormulario(null)}
          onSaved={() => {
            setFormulario(null)
            toast.success("Registro guardado.")
            recargar()
          }} />
      )}
      {eliminar && (
        <CatalogoConfirmar titulo={`Eliminar ${config.entidad}`} descripcion={`Se eliminará «${eliminar[config.nombre]}».`}
          accion={() => catalogoService.eliminar(`${config.ruta}/${eliminar[config.id]}`)}
          onClose={() => setEliminar(null)}
          onSaved={() => {
            setEliminar(null)
            toast.success("Registro eliminado.")
            if (lista.length === 1 && page > 1) cambiarParametro("page", page === 2 ? "" : String(page - 1))
            recargar()
          }} />
      )}
    </section>
  )
}

function Filtro({ id, label, value, onChange, opciones }) {
  return (
    <div className="grid w-fit gap-1 text-sm">
      <label htmlFor={`filtro-${id}`}>{label}</label>
      <select id={`filtro-${id}`} value={value} onChange={(event) => onChange(id, event.target.value)}
        className="h-9 rounded-md border border-input bg-background px-3">
        <option value="">Todos</option>
        {opciones.map(([key, nombre]) => <option key={key} value={key}>{nombre}</option>)}
      </select>
    </div>
  )
}
