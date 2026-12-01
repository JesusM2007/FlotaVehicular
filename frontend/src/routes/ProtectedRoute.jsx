import { Link, Navigate, Outlet, useLocation } from "react-router"
import { useAuth } from "@/hooks/useAuth"
import { Button } from "@/components/ui/button"
import Cargando from "@/components/shared/Cargando"
import EstadoError from "@/components/shared/EstadoError"

export default function ProtectedRoute() {
  const { usuario, cargando, error, reintentar, logout } = useAuth()
  const desde = useLocation()

  if (cargando) return <Cargando>Verificando sesión…</Cargando>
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
