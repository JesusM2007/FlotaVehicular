import { httpClient } from "@/api/httpClient"

export const ordenService = {
  buscar(params, options) {
    return httpClient.get("OrdenesMantenimiento/buscar", { ...options, params })
  },
  detalle({ id }, options) {
    return httpClient.get(`OrdenesMantenimiento/${id}`, options)
  },
  historial({ id, ...params }, options) {
    return httpClient.get(`OrdenesMantenimiento/${id}/historial`, { ...options, params })
  },
  tecnicosElegibles({ id }, options) {
    return httpClient.get(`OrdenesMantenimiento/${id}/tecnicos-elegibles`, options)
  },
  registrarHoras(id, idTecnico, datos) {
    return ordenService.ejecutar(id, `tecnicos/${idTecnico}/horas`, datos)
  },

  async crear(datos) {
    return (await httpClient.post("OrdenesMantenimiento", datos)).data
  },
  async ejecutar(id, accion, datos) {
    return (await httpClient.post(`OrdenesMantenimiento/${id}/${accion}`, datos)).data
  },
}
