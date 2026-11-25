import { Link, useLocation } from "react-router"
import { Car, Eye, ImageOff } from "lucide-react"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Skeleton } from "@/components/ui/skeleton"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { resolveImageUrl } from "@/utils/format"
import EstadoPreventivoBadge from "@/features/activos/components/EstadoPreventivoBadge"

// Componente de presentación: recibe los activos y los dibuja.
export default function ActivosTabla({ activos, loading, rows = 5 }) {
  const location = useLocation()

  return (
    <div className="rounded-lg border bg-background">
      <Table>
        <TableHeader>
          <TableRow>
            <TableHead className="w-14" />
            <TableHead>Vehículo</TableHead>
            <TableHead>Placa</TableHead>
            <TableHead className="hidden md:table-cell">Marca y modelo</TableHead>
            <TableHead className="hidden lg:table-cell">Categoría</TableHead>
            <TableHead className="hidden text-right lg:table-cell">
              Preventivo
            </TableHead>
            <TableHead>Estado</TableHead>
            <TableHead className="w-12" />
          </TableRow>
        </TableHeader>
        <TableBody>
          {loading
            ? Array.from({ length: rows }).map((_, index) => (
                <TableRow key={index}>
                  <TableCell colSpan={8}>
                    <Skeleton className="h-8 w-full" />
                  </TableCell>
                </TableRow>
              ))
            : activos.map((activo) => (
                <TableRow key={activo.idActivo}>
                  <TableCell>
                    {activo.imagenUrl ? (
                      <img
                        src={resolveImageUrl(activo.imagenUrl)}
                        alt={activo.nombre}
                        className="size-10 rounded-md border object-cover"
                      />
                    ) : (
                      <div className="flex size-10 items-center justify-center rounded-md border bg-muted">
                        {activo.tipoCombustible ? (
                          <Car className="size-4 text-muted-foreground" />
                        ) : (
                          <ImageOff className="size-4 text-muted-foreground" />
                        )}
                      </div>
                    )}
                  </TableCell>
                  <TableCell>
                    <div className="font-medium">{activo.nombre}</div>
                    <div className="text-xs text-muted-foreground">{activo.codigo}</div>
                  </TableCell>
                  <TableCell>{activo.placa}</TableCell>
                  <TableCell className="hidden md:table-cell">
                    {activo.marca} {activo.modelo}
                  </TableCell>
                  <TableCell className="hidden lg:table-cell">{activo.nombreCategoria}</TableCell>
                  <TableCell className="hidden text-right lg:table-cell">
                    <EstadoPreventivoBadge estado={activo.estadoPreventivo} />
                  </TableCell>
                  <TableCell>
                    <Badge variant="secondary">{activo.nombreEstado}</Badge>
                  </TableCell>
                  <TableCell>
                    <Button asChild variant="ghost" size="icon-sm">
                      <Link
                        to={`/activos/${activo.idActivo}`}
                        state={{ from: location.search }}
                        aria-label={`Ver ${activo.nombre}`}
                      >
                        <Eye />
                      </Link>
                    </Button>
                  </TableCell>
                </TableRow>
              ))}
        </TableBody>
      </Table>
    </div>
  )
}
