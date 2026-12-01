import { Link } from "react-router"
import { Button } from "@/components/ui/button"

export default function SinPermisosPage() {
  return (
    <section className="grid gap-3 rounded-lg border bg-card p-6">
      <h1 className="text-xl font-semibold">Acceso no autorizado</h1>
      <p className="text-muted-foreground">Tu rol no tiene permiso para acceder a esta pantalla.</p>
      <Button asChild variant="outline" className="justify-self-start">
        <Link to="/">Volver al inicio</Link>
      </Button>
    </section>
  )
}
