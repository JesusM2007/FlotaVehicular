import { httpClient } from "@/api/httpClient"

export const preventivoService = {
  alertas(_params, options) {
    return httpClient.get("MantenimientoPreventivo/alertas", options)
  },

  async evaluar() {
    return (await httpClient.post("MantenimientoPreventivo/evaluar")).data
  },
  async generarOrden(idActivo, datos) {
    return (await httpClient.post(`MantenimientoPreventivo/${idActivo}/ordenes`, datos)).data
  },
}
