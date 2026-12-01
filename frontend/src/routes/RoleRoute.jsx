import { Navigate, Outlet } from "react-router"
import { useAuth } from "@/hooks/useAuth"

export default function RoleRoute({ roles }) {
  const { usuario } = useAuth()
  return roles.includes(usuario?.rol) ? <Outlet /> : <Navigate to="/sin-permisos" replace />
}
