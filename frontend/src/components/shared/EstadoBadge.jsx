import {
  Ban, CircleCheck, CircleDot, CirclePause, CircleX, ClipboardCheck, ClipboardList,
  Clock, Gauge, OctagonAlert, PackageCheck, Search, TriangleAlert, Wrench,
} from "lucide-react"
import { Badge } from "@/components/ui/badge"

const estilos = {
  Solicitada: [ClipboardList, "border-slate-300 bg-slate-50 text-slate-800"],
  Diagnosticada: [Search, "border-violet-300 bg-violet-50 text-violet-800"],
  Aprobada: [ClipboardCheck, "border-sky-300 bg-sky-50 text-sky-800"],
  "En Ejecución": [Wrench, "border-blue-300 bg-blue-50 text-blue-800"],
  "En Espera de Repuesto": [Clock, "border-amber-300 bg-amber-50 text-amber-900"],
  Completada: [CircleCheck, "border-emerald-300 bg-emerald-50 text-emerald-800"],
  Rechazada: [CircleX, "border-red-300 bg-red-50 text-red-800"],
  Cancelada: [Ban, "border-stone-300 bg-stone-50 text-stone-800"],
  Operativo: [Gauge, "border-emerald-300 bg-emerald-50 text-emerald-800"],
  "En Mantenimiento": [Wrench, "border-blue-300 bg-blue-50 text-blue-800"],
  "Fuera de Servicio": [OctagonAlert, "border-red-300 bg-red-50 text-red-800"],
  "Dado de Baja": [Ban, "border-stone-300 bg-stone-50 text-stone-800"],
  "De Baja": [Ban, "border-stone-300 bg-stone-50 text-stone-800"],
  "Al día": [CircleCheck, "border-emerald-300 bg-emerald-50 text-emerald-800"],
  Próximo: [Clock, "border-amber-300 bg-amber-50 text-amber-900"],
  Vencido: [TriangleAlert, "border-red-300 bg-red-50 text-red-800"],
  Pendiente: [CirclePause, "border-amber-300 bg-amber-50 text-amber-900"],
  Consumido: [PackageCheck, "border-emerald-300 bg-emerald-50 text-emerald-800"],
}

export default function EstadoBadge({ estado }) {
  if (!estado) return "—"
  const [Icono, clase] = Object.hasOwn(estilos, estado) ? estilos[estado] : [CircleDot, "text-muted-foreground"]

  return (
    <Badge variant="outline" className={clase}>
      <Icono aria-hidden="true" />
      {estado}
    </Badge>
  )
}
