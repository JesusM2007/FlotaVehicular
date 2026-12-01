import { createBrowserRouter } from "react-router"
import AppLayout from "@/components/layout/AppLayout"
import NotFound from "@/components/shared/NotFound"
import HomePage from "@/features/home/pages/HomePage"
import LoginPage from "@/features/auth/pages/LoginPage"
import ProtectedRoute from "@/routes/ProtectedRoute"
import RoleRoute from "@/routes/RoleRoute"
import RootLayout from "@/routes/RootLayout"
import SinPermisosPage from "@/features/auth/pages/SinPermisosPage"
import { ROL_ADMINISTRADOR } from "@/schemas/usuarioSchema"
import Cargando from "@/components/shared/Cargando"
import { ROLES_CATALOGOS } from "@/features/catalogos/catalogos"

const cargarCatalogos = async () => ({ Component: (await import("@/features/catalogos/pages/CatalogosPage")).default })

// Definición central de rutas.
// - /login queda FUERA del layout (pantalla completa, sin menú).
// - El resto vive dentro de AppLayout (menú + contenido).
export const router = createBrowserRouter([{
  element: <RootLayout />,
  hydrateFallbackElement: <Cargando className="p-4">Cargando página…</Cargando>,
  children: [
    { path: "/login", element: <LoginPage /> },
    {
      path: "/",
      element: <AppLayout />,
      children: [
        { index: true, element: <HomePage /> },
        { path: "sin-permisos", element: <SinPermisosPage /> },
        {
          element: <ProtectedRoute />,
          children: [
            {
              path: "activos",
              lazy: async () => ({ Component: (await import("@/features/activos/pages/ActivosPage")).default }),
            },
            {
              path: "activos/:id",
              lazy: async () => ({ Component: (await import("@/features/activos/pages/ActivoDetallePage")).default }),
            },
            {
              path: "activos/:id/historial",
              lazy: async () => ({ Component: (await import("@/features/reportes/pages/HistorialVehiculoPage")).default }),
            },
            {
              path: "ordenes",
              lazy: async () => ({ Component: (await import("@/features/ordenes/pages/OrdenesPage")).default }),
            },
            {
              path: "ordenes/:id",
              lazy: async () => ({ Component: (await import("@/features/ordenes/pages/OrdenDetallePage")).default }),
            },
            {
              element: <RoleRoute roles={ROLES_CATALOGOS} />,
              children: [
                {
                  path: "reportes/historial",
                  lazy: async () => {
                    const { default: ActivosPage } = await import("@/features/activos/pages/ActivosPage")
                    return { element: <ActivosPage paraHistorial /> }
                  },
                },
                {
                  path: "preventivo",
                  lazy: async () => ({ Component: (await import("@/features/preventivo/pages/PreventivoPage")).default }),
                },
                { path: "catalogos", lazy: cargarCatalogos },
                { path: "catalogos/:catalogo", lazy: cargarCatalogos },
                {
                  path: "catalogos/:catalogo/:id",
                  lazy: async () => ({ Component: (await import("@/features/catalogos/pages/CatalogoDetallePage")).default }),
                },
              ],
            },
            {
              element: <RoleRoute roles={[ROL_ADMINISTRADOR]} />,
              children: [
                {
                  path: "dashboard",
                  lazy: async () => ({ Component: (await import("@/features/reportes/pages/DashboardPage")).default }),
                },
                {
                  path: "usuarios",
                  lazy: async () => ({ Component: (await import("@/features/usuarios/pages/UsuariosPage")).default }),
                },
              ],
            },
          ],
        },
      ],
    },
    { path: "*", element: <NotFound /> },
  ],
}])
