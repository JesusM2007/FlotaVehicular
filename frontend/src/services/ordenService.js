import { httpClient } from "@/api/httpClient"

export const ordenService = {
  async crear(datos) {
    return (await httpClient.post("OrdenesMantenimiento", datos)).data
  },
  async ejecutar(id, accion, datos) {
    return (await httpClient.post(`OrdenesMantenimiento/${id}/${accion}`, datos)).data
  },
}
