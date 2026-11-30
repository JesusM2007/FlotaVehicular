import { httpClient } from "@/api/httpClient"

export const preventivoService = {
  async evaluar() {
    return (await httpClient.post("MantenimientoPreventivo/evaluar")).data
  },
  async generarOrden(idActivo, datos) {
    return (await httpClient.post(`MantenimientoPreventivo/${idActivo}/ordenes`, datos)).data
  },
}
