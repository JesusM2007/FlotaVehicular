import { httpClient } from "@/api/httpClient"

export const reporteService = {
  dashboard(params, options) {
    return httpClient.get("Reportes/dashboard", { ...options, params })
  },
  historialActivo({ id, ...params }, options) {
    return httpClient.get(`Reportes/activos/${id}/historial`, { ...options, params })
  },
}
