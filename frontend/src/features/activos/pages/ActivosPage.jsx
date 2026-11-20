import { useSearchParams } from "react-router"
import EstadoError from "@/components/shared/EstadoError"
import EstadoVacio from "@/components/shared/EstadoVacio"
import Paginacion from "@/components/shared/Paginacion"
import ActivosTabla from "@/features/activos/components/ActivosTabla"
import { useActivos } from "@/hooks/useActivos"

const PAGE_SIZE = 10

// Página contenedora: lee la página desde la URL, llama al hook y decide
// cuál de los cuatro estados de la interfaz debe mostrar.
export default function ActivosPage() {
  const [searchParams, setSearchParams] = useSearchParams()
  const pagination = {
    page: Number(searchParams.get("page") ?? 1),
    pageSize: PAGE_SIZE,
  }

  const { data, loading, error, reload } = useActivos(pagination)
  const activos = data?.items ?? []

  function changePage(page) {
    const next = new URLSearchParams(searchParams)
    if (page <= 1) next.delete("page")
    else next.set("page", String(page))
    setSearchParams(next)
  }

  return (
    <div className="grid gap-6">
      <div>
        <h1 className="text-2xl font-semibold tracking-tight">Vehículos</h1>
        <p className="text-muted-foreground">Consulta de la flota vehicular institucional.</p>
      </div>

      {error ? (
        <EstadoError error={error} onRetry={reload} />
      ) : !loading && activos.length === 0 ? (
        <EstadoVacio mensaje="No hay vehículos registrados en esta página." />
      ) : (
        <>
          <ActivosTabla activos={activos} loading={loading} />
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
    </div>
  )
}
