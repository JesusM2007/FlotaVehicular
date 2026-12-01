import { LoaderCircle } from "lucide-react"
import { cn } from "@/lib/utils"

export default function Cargando({ children, className }) {
  return (
    <p role="status" className={cn("flex items-center gap-2 text-sm text-muted-foreground", className)}>
      <LoaderCircle aria-hidden="true" className="size-4 shrink-0 animate-spin motion-reduce:animate-none" />
      {children}
    </p>
  )
}
