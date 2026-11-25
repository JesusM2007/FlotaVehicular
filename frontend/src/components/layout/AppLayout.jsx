import { NavLink, Outlet, useNavigate } from "react-router"
import { Car, House, LogIn, LogOut, Package, Users } from "lucide-react"
import { Button } from "@/components/ui/button"
import { useAuth } from "@/context/authSession"
import { cn } from "@/lib/utils"
import { ROL_ADMINISTRADOR } from "@/schemas/usuarioSchema"
import { ROLES_CATALOGOS } from "@/features/catalogos/catalogos"

const menu = [
  { to: "/", label: "Inicio", icon: House, end: true },
  { to: "/activos", label: "Vehículos", icon: Car },
  { to: "/catalogos", label: "Catálogos", icon: Package, roles: ROLES_CATALOGOS },
  { to: "/usuarios", label: "Usuarios", icon: Users, roles: [ROL_ADMINISTRADOR] },
]

export default function AppLayout() {
  const { usuario, cargando, logout } = useAuth()
  const navigate = useNavigate()
  return (
    <div className="flex min-h-svh flex-col bg-muted/40">
      <header className="sticky top-0 z-10 border-b border-primary-foreground/10 bg-primary text-primary-foreground shadow-sm">
        <div className="mx-auto flex h-14 max-w-6xl items-center gap-6 px-4">
          <span className="flex items-center gap-2 font-semibold">
            <span className="flex size-8 items-center justify-center rounded-lg bg-primary-foreground/10">
              <Car className="size-4" />
            </span>
            <span className="hidden md:inline">Flota Vehicular</span>
          </span>

          <nav className="flex flex-1 items-center gap-1">
            {menu.filter(({ roles }) => !roles || roles.includes(usuario?.rol)).map(({ to, label, icon: Icon, end }) => (
              <NavLink
                key={to}
                to={to}
                end={end}
                aria-label={label}
                className={({ isActive }) =>
                  cn(
                    "flex items-center gap-2 rounded-md px-3 py-2 text-sm text-primary-foreground/70 transition-colors hover:bg-primary-foreground/10 hover:text-primary-foreground",
                    isActive && "bg-primary-foreground/15 font-medium text-primary-foreground"
                  )
                }
              >
                <Icon className="size-4" />
                <span className="hidden sm:inline">{label}</span>
              </NavLink>
            ))}
          </nav>

          {usuario ? (
            <div className="flex min-w-0 items-center gap-3">
              <div className="hidden min-w-0 text-right text-xs md:block">
                <p className="truncate font-medium">{usuario.nombreCompleto}</p>
                <p className="truncate text-primary-foreground/80">{usuario.rol}</p>
              </div>
              <Button variant="secondary" size="sm" onClick={() => {
                logout()
                navigate("/login", { replace: true })
              }}>
                <LogOut />
                <span>Cerrar sesión</span>
              </Button>
            </div>
          ) : !cargando && <Button asChild variant="secondary" size="sm">
            <NavLink to="/login">
              <LogIn />
              Iniciar sesión
            </NavLink>
          </Button>}
        </div>
      </header>

      <main className="mx-auto w-full max-w-6xl flex-1 p-4 md:p-6">
        <Outlet />
      </main>
    </div>
  )
}
