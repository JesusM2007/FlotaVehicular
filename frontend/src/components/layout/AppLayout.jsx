import { useState } from "react"
import { NavLink, Outlet, useLocation, useNavigate } from "react-router"
import {
  Car, ClipboardList, FolderOpen, History, House, LayoutDashboard,
  LogIn, LogOut, Menu, Package, Users, Wrench,
} from "lucide-react"
import { Button } from "@/components/ui/button"
import { ROLES_CATALOGOS } from "@/features/catalogos/catalogos"
import { useAuth } from "@/hooks/useAuth"
import { cn } from "@/lib/utils"
import { ROL_ADMINISTRADOR, ROL_COORDINADOR_TECNICO, ROL_SOLICITANTE } from "@/schemas/usuarioSchema"

const admin = [ROL_ADMINISTRADOR]
const menu = [
  { titulo: "Inicio", enlaces: [
    { to: "/", label: "Inicio", icon: House, end: true, roles: [ROL_SOLICITANTE, ROL_COORDINADOR_TECNICO] },
    { to: "/dashboard", label: "Dashboard", icon: LayoutDashboard, roles: admin },
  ] },
  { titulo: "Operación", enlaces: [
    { to: "/ordenes", label: "Órdenes", icon: ClipboardList },
    { to: "/preventivo", label: "Preventivo", icon: Wrench, roles: ROLES_CATALOGOS },
  ] },
  { titulo: "Inventario", enlaces: [
    { to: "/activos", label: "Vehículos", icon: Car, end: true },
    { to: "/catalogos/repuestos", label: "Repuestos", icon: Package, roles: ROLES_CATALOGOS },
  ] },
  { titulo: "Catálogos", enlaces: [
    { to: "/catalogos/categorias", label: "Categorías", icon: FolderOpen, roles: ROLES_CATALOGOS },
    { to: "/catalogos/tecnicos", label: "Técnicos", icon: Users, roles: ROLES_CATALOGOS },
    { to: "/catalogos/especialidades", label: "Especialidades", icon: ClipboardList, roles: ROLES_CATALOGOS },
    { to: "/catalogos/proveedores", label: "Proveedores", icon: Package, roles: ROLES_CATALOGOS },
  ] },
  { titulo: "Reportes", enlaces: [
    { to: "/reportes/historial", label: "Historial de vehículos", icon: History, roles: ROLES_CATALOGOS },
  ] },
  { titulo: "Administración", enlaces: [
    { to: "/usuarios", label: "Usuarios", icon: Users, roles: admin },
  ] },
]

export default function AppLayout() {
  const { usuario, cargando, logout } = useAuth()
  const [menuAbierto, setMenuAbierto] = useState(false)
  const navigate = useNavigate()
  return (
    <div className="min-h-svh bg-muted/40">
      <header className="sticky top-0 z-10 border-b border-primary-foreground/10 bg-primary text-primary-foreground shadow-sm">
        <div className="mx-auto flex min-h-14 max-w-screen-2xl items-center gap-3 px-4 py-2">
          {usuario && <Button type="button" variant="secondary" size="sm" className="lg:hidden"
            aria-controls="navegacion-principal" aria-expanded={menuAbierto}
            onClick={() => setMenuAbierto((abierto) => !abierto)}>
            <Menu aria-hidden="true" /> Menú
          </Button>}
          <span className="flex min-w-0 flex-1 items-center gap-2 font-semibold">
            <Car className="size-5 shrink-0" aria-hidden="true" />
            <span className="truncate">Flota Vehicular</span>
          </span>

          {usuario ? (
            <div className="flex min-w-0 items-center gap-3">
              <div className="min-w-0 text-right text-sm">
                <p className="truncate font-medium">{usuario.nombreCompleto}</p>
                <p className="truncate text-primary-foreground/80">{usuario.rol}</p>
              </div>
              <Button variant="secondary" size="sm" aria-label="Cerrar sesión" onClick={() => {
                setMenuAbierto(false)
                logout()
                navigate("/login", { replace: true })
              }}>
                <LogOut aria-hidden="true" />
                <span className="hidden md:inline">Cerrar sesión</span>
              </Button>
            </div>
          ) : !cargando && <Button asChild variant="secondary" size="sm">
            <NavLink to="/login"><LogIn aria-hidden="true" /> Iniciar sesión</NavLink>
          </Button>}
        </div>
      </header>

      <div className={cn("mx-auto grid max-w-screen-2xl grid-cols-[minmax(0,1fr)]",
        usuario && "lg:grid-cols-[14rem_minmax(0,1fr)]")}>
        {usuario && <MenuPrincipal rol={usuario.rol} abierto={menuAbierto} cerrar={() => setMenuAbierto(false)} />}
        <main className="mx-auto w-full min-w-0 max-w-6xl p-4 md:p-6">
          <Outlet />
        </main>
      </div>
    </div>
  )
}

function MenuPrincipal({ rol, abierto, cerrar }) {
  const { pathname } = useLocation()
  return (
    <nav id="navegacion-principal" aria-label="Navegación principal"
      className={cn("border-b bg-sidebar p-3 text-sidebar-foreground lg:sticky lg:top-14 lg:block lg:max-h-[calc(100svh-3.5rem)] lg:self-start lg:overflow-y-auto lg:border-r lg:border-b-0",
        !abierto && "hidden")}>
      <div className="grid gap-4 md:grid-cols-3 lg:grid-cols-1">
        {menu.map(({ titulo, enlaces }) => {
          const permitidos = enlaces.filter(({ roles }) => !roles || roles.includes(rol))
          if (!permitidos.length) return null

          return (
            <section key={titulo} aria-label={titulo}>
              <h2 className="px-2 text-sm font-semibold text-muted-foreground">{titulo}</h2>
              <ul className="mt-1 grid gap-1">
                {permitidos.map(({ to, label, end, icon: Icono }) => {
                  const nombre = to === "/ordenes" && rol === ROL_SOLICITANTE ? "Mis solicitudes" : label
                  const historial = pathname.startsWith("/activos/") && pathname.endsWith("/historial")
                  const activo = to === "/activos" && pathname.startsWith("/activos/") && (!historial || rol === ROL_SOLICITANTE)
                  const reporte = to === "/reportes/historial" && historial

                  return (
                    <li key={to}>
                      <NavLink to={to} end={end} onClick={cerrar}
                        aria-current={activo || reporte ? "location" : undefined}
                        className={({ isActive }) => cn(
                          "flex items-center gap-2 rounded-md px-2 py-2 text-sm hover:bg-sidebar-accent focus-visible:outline-2",
                          (isActive || activo || reporte) && "bg-sidebar-accent font-semibold text-sidebar-accent-foreground",
                        )}>
                        <Icono className="size-4 shrink-0" aria-hidden="true" />
                        {nombre}
                      </NavLink>
                    </li>
                  )
                })}
              </ul>
            </section>
          )
        })}
      </div>
    </nav>
  )
}
