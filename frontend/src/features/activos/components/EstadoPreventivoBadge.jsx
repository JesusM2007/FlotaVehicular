import { Badge } from "@/components/ui/badge"
import { Clock3, TriangleAlert } from "lucide-react"

const colores = {
  "Vencido": "border-red-400/50 bg-red-500/10 text-red-700 dark:text-red-300",
  "Próximo": "border-amber-400/50 bg-amber-500/10 text-amber-800 dark:text-amber-300",
  "Al día": "border-emerald-400/50 bg-emerald-500/10 text-emerald-800 dark:text-emerald-300",
}

export default function EstadoPreventivoBadge({ estado, conIcono = false }) {
  return <Badge variant="outline" className={colores[estado]}>
    {conIcono && estado === "Vencido" && <TriangleAlert aria-hidden="true" />}
    {conIcono && estado === "Próximo" && <Clock3 aria-hidden="true" />}
    {estado || "Sin lecturas"}
  </Badge>
}
