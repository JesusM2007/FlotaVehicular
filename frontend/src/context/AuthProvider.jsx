import { useEffect, useState } from "react"
import { AuthContext } from "@/context/authSession"
import { authService } from "@/services/authService"
import { SESSION_ENDED, tokenStorage } from "@/utils/tokenStorage"

export function AuthProvider({ children }) {
  const [usuario, setUsuario] = useState(null)
  const [cargando, setCargando] = useState(() => Boolean(tokenStorage.get()))
  const [error, setError] = useState(null)
  const [sesionFinalizada, setSesionFinalizada] = useState(false)
  const [intento, setIntento] = useState(0)

  useEffect(() => {
    function terminarSesion(event) {
      setUsuario(null)
      setCargando(false)
      setError(null)
      setSesionFinalizada(event.detail === true)
    }
    window.addEventListener(SESSION_ENDED, terminarSesion)
    return () => window.removeEventListener(SESSION_ENDED, terminarSesion)
  }, [])

  useEffect(() => {
    const token = tokenStorage.get()
    if (!token) return

    const controller = new AbortController()
    authService.me({ signal: controller.signal })
      .then((perfil) => {
        if (!controller.signal.aborted && tokenStorage.get() === token) setUsuario(perfil)
      })
      .catch((error) => {
        if (!controller.signal.aborted && tokenStorage.get() === token) setError(error)
      })
      .finally(() => {
        if (!controller.signal.aborted && tokenStorage.get() === token) setCargando(false)
      })
    return () => controller.abort()
  }, [intento])

  async function login(login, password) {
    const perfil = await authService.login(login, password)
    setUsuario(perfil)
    setError(null)
    setCargando(false)
    setSesionFinalizada(false)
    return perfil
  }

  function reintentar() {
    setError(null)
    setCargando(Boolean(tokenStorage.get()))
    setIntento((actual) => actual + 1)
  }

  return (
    <AuthContext.Provider value={{ usuario, cargando, error, sesionFinalizada, login, logout: authService.logout, reintentar }}>
      {children}
    </AuthContext.Provider>
  )
}

