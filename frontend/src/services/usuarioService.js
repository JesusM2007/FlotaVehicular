import { httpClient } from "@/api/httpClient"

export const usuarioService = {
  async getAll(params, options) {
    const result = await httpClient.get("Usuarios", { ...options, params })
    return result.data
  },

  async getRoles(options) {
    const result = await httpClient.get("Usuarios/roles", options)
    return result.data
  },

  async save(id, body) {
    const result = id == null
      ? await httpClient.post("Usuarios", body)
      : await httpClient.put(`Usuarios/${id}`, body)
    return result.data
  },

  async cambiarEstado(id, activo) {
    const accion = activo ? "activar" : "desactivar"
    const result = await httpClient.put(`Usuarios/${id}/${accion}`)
    return result.data
  },
}
