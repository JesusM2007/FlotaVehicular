import { Link, Navigate, Outlet, useLocation } from "react-router"
import { useAuth } from "@/context/authSession"
import { Button } from "@/components/ui/button"
import EstadoError from "@/components/shared/EstadoError"

export default function ProtectedRoute() {
  const { usuario, cargando, error, reintentar, logout } = useAuth()
  const desde = useLocation()

  if (cargando) return <p role="status">Verificando sesión…</p>
  if (error) return (
    <div className="grid gap-3">
      <EstadoError error={error} onRetry={reintentar} />
      <Button asChild variant="outline" className="justify-self-start" onClick={logout}>
        <Link to="/login" state={{ desde }}>Ingresar con otra cuenta</Link>
      </Button>
    </div>
  )
  return usuario ? <Outlet /> : <Navigate to="/login" replace state={{ desde }} />
}
