import { createBrowserRouter } from "react-router"
import AppLayout from "@/components/layout/AppLayout"
import NotFound from "@/components/shared/NotFound"
import HomePage from "@/features/home/pages/HomePage"
import LoginPage from "@/features/auth/pages/LoginPage"
import ActivosPage from "@/features/activos/pages/ActivosPage"
import ActivoDetallePage from "@/features/activos/pages/ActivoDetallePage"
import ProtectedRoute from "@/routes/ProtectedRoute"
import RoleRoute from "@/routes/RoleRoute"
import { ROL_ADMINISTRADOR } from "@/schemas/usuarioSchema"
import { ROLES_CATALOGOS } from "@/features/catalogos/catalogos"

const cargarCatalogos = async () => ({ Component: (await import("@/features/catalogos/pages/CatalogosPage")).default })

// Definición central de rutas.
// - /login queda FUERA del layout (pantalla completa, sin menú).
// - El resto vive dentro de AppLayout (menú + contenido).
export const router = createBrowserRouter([
  { path: "/login", element: <LoginPage /> },
  {
    path: "/",
    element: <AppLayout />,
    children: [
      { index: true, element: <HomePage /> },
      {
        element: <ProtectedRoute />,
        children: [
          { path: "activos", element: <ActivosPage /> },
          { path: "activos/:id", element: <ActivoDetallePage /> },
          {
            element: <RoleRoute roles={ROLES_CATALOGOS} />,
            children: [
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
            children: [{
              path: "usuarios",
              lazy: async () => ({ Component: (await import("@/features/usuarios/pages/UsuariosPage")).default }),
            }],
          },
        ],
      },
    ],
  },
  { path: "*", element: <NotFound /> },
])
