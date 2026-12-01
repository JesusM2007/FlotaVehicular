import { Outlet } from "react-router"
import { Toaster } from "@/components/ui/sonner"
import { AuthProvider } from "@/context/AuthProvider"

export default function RootLayout() {
  return (
    <AuthProvider>
      <Outlet />
      <Toaster richColors position="top-right" />
    </AuthProvider>
  )
}
