import { RouterProvider } from "react-router"
import { Toaster } from "@/components/ui/sonner"
import { router } from "@/routes/AppRouter"
import { AuthProvider } from "@/context/AuthProvider"

export default function App() {
  return (
    <AuthProvider>
      <RouterProvider router={router} />
      <Toaster richColors position="top-right" />
    </AuthProvider>
  )
}
