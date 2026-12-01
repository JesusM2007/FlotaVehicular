import { Link, useLocation } from "react-router"
import { Eye } from "lucide-react"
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
import ImagenVehiculo from "@/features/activos/components/ImagenVehiculo"
import EstadoBadge from "@/components/shared/EstadoBadge"

// Componente de presentación: recibe los activos y los dibuja.
export default function ActivosTabla({ activos, loading, rows = 5, paraHistorial = false }) {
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
                    <ImagenVehiculo activo={activo} miniatura />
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
                    <EstadoBadge estado={activo.estadoPreventivo} />
                  </TableCell>
                  <TableCell>
                    <EstadoBadge estado={activo.nombreEstado} />
                  </TableCell>
                  <TableCell>
                    <Button asChild variant="ghost" size="icon-sm">
                      <Link
                        to={`/activos/${activo.idActivo}${paraHistorial ? "/historial" : ""}`}
                        state={paraHistorial ? { desdeReportes: location.search } : { from: location.search }}
                        aria-label={`Ver ${paraHistorial ? "historial de " : ""}${activo.nombre}`}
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
