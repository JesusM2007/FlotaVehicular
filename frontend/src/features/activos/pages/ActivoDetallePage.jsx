import { lazy, Suspense, useState } from "react"
import { Link, useLocation, useParams } from "react-router"
import { ArrowLeft, Gauge, History, Pencil } from "lucide-react"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card"
import { Separator } from "@/components/ui/separator"
import { Skeleton } from "@/components/ui/skeleton"
import EstadoError from "@/components/shared/EstadoError"
import ActivoHistorial from "@/features/activos/components/ActivoHistorial"
import ActivoLecturas from "@/features/activos/components/ActivoLecturas"
import ActivoOperacionDialog from "@/features/activos/components/ActivoOperacionDialog"
import EstadoPreventivoBadge from "@/features/activos/components/EstadoPreventivoBadge"
import ImagenVehiculo from "@/features/activos/components/ImagenVehiculo"
import { useAuth } from "@/context/authSession"
import { useActivo } from "@/hooks/useActivo"
import { useCatalogosActivo } from "@/hooks/useCatalogosActivo"
import { ROL_ADMINISTRADOR, ROL_SOLICITANTE } from "@/schemas/usuarioSchema"
import {
  formatCurrency,
  formatDate,
  formatKilometraje,
} from "@/utils/format"

const ActivoFormDialog = lazy(() => import("@/features/activos/components/ActivoFormDialog"))

function kilometrajeOpcional(valor) {
  return valor == null ? "—" : formatKilometraje(valor)
}

export default function ActivoDetallePage() {
  const { id } = useParams()
  const location = useLocation()
  const { activo, loading, error, reload } = useActivo(id)
  const { usuario } = useAuth()
  const [accion, setAccion] = useState(null)
  const esAdmin = usuario.rol === ROL_ADMINISTRADOR
  const backTo = `/activos${location.state?.from ?? ""}`

  function alGuardar() {
    setAccion(null)
    reload()
  }

  return (
    <div className="grid gap-6">
      <Button asChild variant="ghost" className="w-fit">
        <Link to={backTo}>
          <ArrowLeft />
          Volver al listado
        </Link>
      </Button>

      {loading && <DetalleSkeleton />}
      {error && <EstadoError error={error} onRetry={reload} />}

      {activo && !loading && !error && (
        <>
        {esAdmin && activo.nombreEstado !== "Dado de Baja" && (
          <div className="flex flex-wrap gap-2">
            <Button variant="outline" onClick={() => setAccion("editar")}><Pencil /> Editar vehículo</Button>
            <Button variant="outline" onClick={() => setAccion("lectura")}><Gauge /> Registrar kilometraje</Button>
            {activo.nombreEstado !== "Fuera de Servicio" && (
              <Button variant="outline" onClick={() => setAccion("Fuera de Servicio")}>Poner fuera de servicio</Button>
            )}
            <Button variant="outline" onClick={() => setAccion("Dado de Baja")}>Dar de baja</Button>
          </div>
        )}
        <Card>
          <CardHeader>
            <div className="flex flex-wrap items-center gap-2">
              <CardTitle className="text-2xl">{activo.nombre}</CardTitle>
              <Badge variant="secondary">{activo.nombreEstado}</Badge>
              {activo.criticidad && <Badge variant="outline">{activo.criticidad}</Badge>}
            </div>
            <CardDescription>
              {activo.codigo} · Placa {activo.placa}
            </CardDescription>
            {(usuario.rol !== ROL_SOLICITANTE || activo.cantidadOrdenes > 0) && (
              <Button asChild variant="outline" size="sm" className="w-fit">
                <Link to={`/activos/${activo.idActivo}/historial`} state={{ from: location.state?.from }}><History /> Historial completo</Link>
              </Button>
            )}
          </CardHeader>

          <CardContent className="grid gap-6 md:grid-cols-[260px_1fr]">
            <ImagenVehiculo activo={activo} />

            <div className="grid content-start gap-5">
              <p className="text-muted-foreground">{activo.descripcion}</p>
              <Separator />

              <dl className="grid gap-4 text-sm sm:grid-cols-2 lg:grid-cols-3">
                <Dato label="Marca y modelo" value={`${activo.marca} ${activo.modelo}`} />
                <Dato label="Año" value={activo.anio} />
                <Dato label="VIN" value={activo.vin} />
                <Dato label="Categoría" value={activo.nombreCategoria} />
                <Dato label="Combustible" value={activo.tipoCombustible} />
                <Dato label="Ubicación" value={activo.ubicacion} />
                <Dato label="Fecha de adquisición" value={formatDate(activo.fechaAdquisicion)} />
                <Dato label="Costo de referencia" value={formatCurrency(activo.costoReferencia)} />
                <Dato label="Antigüedad" value={`${activo.antiguedadAnios} años`} />
                <Dato label="Órdenes asociadas" value={activo.cantidadOrdenes} />
              </dl>

              {activo.ordenes?.length > 0 && (
                <>
                  <Separator />
                  <div className="grid gap-2 text-sm">
                    <p className="text-muted-foreground">Órdenes de mantenimiento</p>
                    <ul className="grid divide-y rounded-md border">
                      {activo.ordenes.map((orden) => (
                        <li key={orden.idOrdenMantenimiento} className="flex flex-wrap items-center gap-x-3 gap-y-1 p-2">
                          <Link className="font-medium text-primary underline-offset-4 hover:underline"
                            to={`/ordenes/${orden.idOrdenMantenimiento}`}
                            state={{ vehiculo: { idActivo: id, desdeActivos: location.state?.from } }}>
                            {orden.codigo}
                          </Link>
                          <span className="text-muted-foreground">{formatDate(orden.fechaSolicitud)}</span>
                          <span>{orden.tipoMantenimiento}</span>
                          <span>{orden.prioridad}</span>
                          <Badge variant="outline">{orden.estado}</Badge>
                        </li>
                      ))}
                    </ul>
                  </div>
                </>
              )}
            </div>
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="flex flex-wrap items-center justify-between gap-2">
            <CardTitle>Uso y mantenimiento preventivo</CardTitle>
            <EstadoPreventivoBadge estado={activo.estadoPreventivo} />
          </CardHeader>
          <CardContent>
            <dl className="grid gap-4 text-sm sm:grid-cols-2 lg:grid-cols-3">
              <Dato label="Última lectura" value={kilometrajeOpcional(activo.lecturaActual)} />
              <Dato label="Kilometraje del último preventivo" value={kilometrajeOpcional(activo.kilometrajeUltimoPreventivo)} />
              <Dato label="Uso desde el último preventivo" value={kilometrajeOpcional(activo.kilometrajeAcumulado)} />
              <Dato label="Intervalo preventivo" value={kilometrajeOpcional(activo.intervaloMantenimientoKilometros)} />
              <Dato label="Intervalo consumido" value={activo.porcentajeConsumido == null
                ? "—" : `${activo.porcentajeConsumido.toLocaleString("es-CR", { maximumFractionDigits: 2 })} %`} />
            </dl>
          </CardContent>
        </Card>
        <ActivoLecturas key={`lecturas-${id}`} id={id} />
        <ActivoHistorial key={id} id={id} />
        {esAdmin && accion === "editar" && (
          <EditarActivo activo={activo} rol={usuario.rol} onClose={() => setAccion(null)} onSaved={alGuardar} />
        )}
        {esAdmin && accion && accion !== "editar" && (
          <ActivoOperacionDialog activo={activo} accion={accion} onClose={() => setAccion(null)} onSaved={alGuardar} />
        )}
        </>
      )}
    </div>
  )
}

function EditarActivo({ activo, rol, onClose, onSaved }) {
  const catalogos = useCatalogosActivo(rol)
  if (catalogos.error) return (
    <div>
      <EstadoError error={catalogos.error} onRetry={catalogos.retry} />
      <Button variant="ghost" onClick={onClose}>Cancelar edición</Button>
    </div>
  )
  if (catalogos.loading) return <p role="status">Cargando categorías…</p>
  return (
    <Suspense fallback={<p role="status">Cargando formulario…</p>}>
      <ActivoFormDialog activo={activo} categorias={catalogos.categorias} onClose={onClose} onSaved={onSaved} />
    </Suspense>
  )
}

function Dato({ label, value }) {
  return (
    <div>
      <dt className="text-muted-foreground">{label}</dt>
      <dd className="font-medium">{value ?? "—"}</dd>
    </div>
  )
}

function DetalleSkeleton() {
  return (
    <Card>
      <CardHeader className="gap-2">
        <Skeleton className="h-8 w-64" />
        <Skeleton className="h-4 w-40" />
      </CardHeader>
      <CardContent className="grid gap-6 md:grid-cols-[260px_1fr]">
        <Skeleton className="aspect-square w-full" />
        <div className="grid content-start gap-3">
          <Skeleton className="h-4 w-full" />
          <Skeleton className="h-4 w-5/6" />
          <Skeleton className="mt-4 h-20 w-full" />
          <Skeleton className="h-20 w-full" />
        </div>
      </CardContent>
    </Card>
  )
}
