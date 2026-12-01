import { useState } from "react"
import { Car } from "lucide-react"
import { cn } from "@/lib/utils"
import { resolveImageUrl } from "@/utils/format"

export default function ImagenVehiculo({ activo, miniatura = false }) {
  const src = resolveImageUrl(activo.imagenUrl)
  const [imagenFallida, setImagenFallida] = useState(null)
  const marco = miniatura ? "size-10 rounded-md" : "aspect-square w-full rounded-lg"

  if (src && imagenFallida !== src) {
    return <img src={src} alt={activo.nombre} className={cn(marco, "border object-cover")}
      onError={() => setImagenFallida(src)} />
  }

  return <div className={cn(marco, "flex flex-col items-center justify-center gap-2 border bg-muted text-muted-foreground")}>
    <Car aria-hidden="true" className={miniatura ? "size-4" : "size-16"} />
    {miniatura ? <span className="sr-only">Sin foto</span> : <span className="text-sm">Sin foto</span>}
  </div>
}
