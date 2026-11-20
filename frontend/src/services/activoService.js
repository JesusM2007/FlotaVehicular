import { httpClient } from "@/api/httpClient"

// Servicio de Activo: traduce la respuesta de la API al formato de la pantalla.
export const activoService = {
  // GET /api/Activos/pagination/{pageNumber}/{pageSize}
  async getAll({ page, pageSize }, options) {
    const result = await httpClient.get(`Activos/pagination/${page}/${pageSize}`, options)

    return {
      items: result.data ?? [],
      page: result.pageNumber ?? page,
      pageSize: result.pageSize ?? pageSize,
      totalCount: result.totalRecords ?? 0,
      totalPages: result.totalPages ?? 0,
    }
  },

  // GET /api/Activos/{idActivo}
  async getById(id, options) {
    const result = await httpClient.get(`Activos/${id}`, options)
    return result.data
  },
}
