import { Link, Outlet } from "react-router"
import { useAuth } from "@/context/authSession"
import { Button } from "@/components/ui/button"

export default function RoleRoute({ roles }) {
  const { usuario } = useAuth()
  if (roles.includes(usuario?.rol)) return <Outlet />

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
