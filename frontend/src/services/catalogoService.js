import { httpClient } from "@/api/httpClient"

export const catalogoService = {
  get(ruta, options) {
    return httpClient.get(ruta, options)
  },
  async guardar(ruta, datos, editar = false) {
    const response = editar ? await httpClient.put(ruta, datos) : await httpClient.post(ruta, datos)
    return response.data
  },
  eliminar(ruta) {
    return httpClient.delete(ruta)
  },
}
