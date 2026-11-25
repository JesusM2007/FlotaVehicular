import { Badge } from "@/components/ui/badge"

export default function StockBadge({ faltante }) {
  return faltante > 0
    ? <Badge variant="destructive">Stock bajo</Badge>
    : <Badge variant="secondary">Disponible</Badge>
}
