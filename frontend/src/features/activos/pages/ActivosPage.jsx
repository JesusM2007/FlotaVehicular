import { lazy, Suspense, useState } from "react"
import { useSearchParams } from "react-router"
import { Plus } from "lucide-react"
import { useAuth } from "@/hooks/useAuth"
import { Button } from "@/components/ui/button"
import EstadoError from "@/components/shared/EstadoError"
import EstadoVacio from "@/components/shared/EstadoVacio"
import Paginacion from "@/components/shared/Paginacion"
import ActivosTabla from "@/features/activos/components/ActivosTabla"
import { useActivos } from "@/hooks/useActivos"
import { useCatalogosActivo } from "@/hooks/useCatalogosActivo"
import Cargando from "@/components/shared/Cargando"
import { ROL_ADMINISTRADOR } from "@/schemas/usuarioSchema"

const ActivoFormDialog = lazy(() => import("@/features/activos/components/ActivoFormDialog"))

const PAGE_SIZE = 10

function enteroPositivo(value) {
  const numero = Number(value)
  return Number.isInteger(numero) && numero > 0 && numero <= 2147483647 ? numero : null
}

// Página contenedora: lee la página desde la URL, llama al hook y decide
// cuál de los cuatro estados de la interfaz debe mostrar.
export default function ActivosPage({ paraHistorial = false }) {
  const [searchParams, setSearchParams] = useSearchParams()
  const [nuevo, setNuevo] = useState(false)
  const { usuario } = useAuth()
  const catalogos = useCatalogosActivo(usuario.rol)
  const categoria = enteroPositivo(searchParams.get("categoria"))
  const estado = enteroPositivo(searchParams.get("estado"))
  const pagination = {
    page: enteroPositivo(searchParams.get("page")) ?? 1,
    pageSize: PAGE_SIZE,
    categoria,
    estado,
  }

  const { data, loading, error, reload } = useActivos(pagination)
  const activos = data?.items ?? []

  function changePage(page) {
    const next = new URLSearchParams(searchParams)
    if (page <= 1) next.delete("page")
    else next.set("page", String(page))
    setSearchParams(next)
  }

  function cambiarFiltro(campo, valor) {
    const next = new URLSearchParams(searchParams)
    next.delete("page")
    if (valor) next.set(campo, valor)
    else next.delete(campo)
    setSearchParams(next)
  }

  return (
    <div className="grid gap-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-2xl font-semibold tracking-tight">{paraHistorial ? "Historial de vehículos" : "Vehículos"}</h1>
          <p className="text-muted-foreground">{paraHistorial ? "Seleccioná el vehículo que querés consultar." : "Consulta de la flota vehicular institucional."}</p>
        </div>
        {!paraHistorial && usuario.rol === ROL_ADMINISTRADOR && (
          <Button disabled={!catalogos.categorias?.length} onClick={() => setNuevo(true)}><Plus /> Nuevo vehículo</Button>
        )}
      </div>

      {catalogos.error && <EstadoError error={catalogos.error} onRetry={catalogos.retry} />}
      <div className="flex flex-wrap items-end gap-3">
        {[
          ["categoria", "Categoría", categoria, catalogos.categorias, "idCategoriaActivo"],
          ["estado", "Estado", estado, catalogos.estados, "idEstadoActivo"],
        ].map(([campo, label, valor, opciones, key]) => (
          <div key={campo} className="grid gap-1 text-sm">
            <label htmlFor={`filtro-activo-${campo}`}>{label}</label>
            <select id={`filtro-activo-${campo}`} value={valor ?? ""} disabled={!opciones}
              onChange={(event) => cambiarFiltro(campo, event.target.value)}
              className="h-9 rounded-md border border-input bg-background px-3">
              <option value="">{campo === "categoria" ? "Todas las categorías" : "Todos los estados"}</option>
              {opciones?.map((item) => <option key={item[key]} value={item[key]}>{item.nombre}</option>)}
            </select>
          </div>
        ))}
        {(categoria || estado) && <Button variant="outline" onClick={() => setSearchParams({})}>Limpiar filtros</Button>}
      </div>

      {error ? (
        <EstadoError error={error} onRetry={reload} />
      ) : !loading && activos.length === 0 ? (
        <EstadoVacio mensaje="No hay vehículos para esta página y filtros.">
          {pagination.page > 1 && <Button variant="outline" onClick={() => changePage(1)}>Volver a la primera página</Button>}
        </EstadoVacio>
      ) : (
        <>
          <ActivosTabla activos={activos} loading={loading} paraHistorial={paraHistorial} />
          {!loading && (
            <Paginacion
              page={data.page}
              totalPages={data.totalPages}
              totalCount={data.totalCount}
              onPageChange={changePage}
            />
          )}
        </>
      )}
      {nuevo && (
        <Suspense fallback={<Cargando>Cargando formulario…</Cargando>}>
          <ActivoFormDialog categorias={catalogos.categorias} onClose={() => setNuevo(false)}
            onSaved={() => {
              setNuevo(false)
              setSearchParams({})
              reload()
            }} />
        </Suspense>
      )}
    </div>
  )
}
