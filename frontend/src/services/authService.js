import { httpClient } from "@/api/httpClient"
import { tokenStorage } from "@/utils/tokenStorage"

// Servicio de autenticación: conoce el endpoint de login de la API.
// No usa React: recibe datos, llama a httpClient y devuelve la respuesta.
export const authService = {
  // POST /api/Auth/login con cuerpo { login, password }.
  // La API devuelve el Result Pattern y los datos vienen dentro de data.
  async login(login, password) {
    const result = await httpClient.post("Auth/login", { login, password })
    const auth = result?.data

    if (!auth?.token) {
      throw new Error(result?.detail || "La API no devolvió un token.")
    }

    tokenStorage.set(auth.token)
    const { idUsuario, nombreCompleto, rol } = auth
    return { idUsuario, nombreCompleto, rol, login: auth.login }
  },

  async me(options) {
    const result = await httpClient.get("Auth/me", options)
    return result.data
  },

  logout() {
    tokenStorage.clear()
  },

  isAuthenticated() {
    return Boolean(tokenStorage.get())
  },
}
