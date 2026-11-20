import { Link, useLocation, useParams } from "react-router"
import { ArrowLeft, Car } from "lucide-react"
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
import { useActivo } from "@/hooks/useActivo"
import {
  formatCurrency,
  formatDate,
  formatKilometraje,
  resolveImageUrl,
} from "@/utils/format"

export default function ActivoDetallePage() {
  const { id } = useParams()
  const location = useLocation()
  const { activo, loading, error } = useActivo(id)
  const backTo = `/activos${location.state?.from ?? ""}`

  return (
    <div className="grid gap-6">
      <Button asChild variant="ghost" className="w-fit">
        <Link to={backTo}>
          <ArrowLeft />
          Volver al listado
        </Link>
      </Button>

      {loading && <DetalleSkeleton />}
      {error && <EstadoError error={error} />}

      {activo && !loading && !error && (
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
          </CardHeader>

          <CardContent className="grid gap-6 md:grid-cols-[260px_1fr]">
            {activo.imagenUrl ? (
              <img
                src={resolveImageUrl(activo.imagenUrl)}
                alt={activo.nombre}
                className="aspect-square w-full rounded-lg border object-cover"
              />
            ) : (
              <div className="flex aspect-square w-full items-center justify-center rounded-lg border bg-muted">
                <Car className="size-16 text-muted-foreground" />
              </div>
            )}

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
                <Dato
                  label="Último preventivo"
                  value={formatKilometraje(activo.kilometrajeUltimoPreventivo)}
                />
                <Dato
                  label="Intervalo de mantenimiento"
                  value={formatKilometraje(activo.intervaloMantenimientoKilometros)}
                />
                <Dato label="Antigüedad" value={`${activo.antiguedadAnios} años`} />
                <Dato label="Órdenes asociadas" value={activo.cantidadOrdenes} />
              </dl>

              {activo.ordenes?.length > 0 && (
                <>
                  <Separator />
                  <div className="grid gap-2 text-sm">
                    <p className="text-muted-foreground">Órdenes de mantenimiento</p>
                    <div className="flex flex-wrap gap-2">
                      {activo.ordenes.map((orden) => (
                        <Badge key={orden.codigo} variant="outline">
                          {orden.codigo} · {orden.estado}
                        </Badge>
                      ))}
                    </div>
                  </div>
                </>
              )}
            </div>
          </CardContent>
        </Card>
      )}
    </div>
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
