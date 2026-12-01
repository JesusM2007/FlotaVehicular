import { httpClient } from "@/api/httpClient"

// Servicio de Activo: traduce la respuesta de la API al formato de la pantalla.
export const activoService = {
  listar(_params, options) {
    return httpClient.get("Activos", options)
  },
  lecturas({ id, ...params }, options) {
    return httpClient.get(`Activos/${id}/lecturas`, { ...options, params })
  },

  // GET /api/Activos/pagination/{pageNumber}/{pageSize}
  async getAll({ page, pageSize, categoria, estado }, options) {
    const result = await httpClient.get(`Activos/pagination/${page}/${pageSize}`, {
      ...options,
      params: { idCategoriaActivo: categoria, idEstadoActivo: estado },
    })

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

  async getCategorias(puedeConsultarCatalogo, options) {
    const ruta = puedeConsultarCatalogo ? "CategoriasActivo" : "Activos/categorias"
    return (await httpClient.get(ruta, options)).data
  },

  async getEstados(options) {
    return (await httpClient.get("EstadosActivo", options)).data
  },

  async save(id, body) {
    const result = id ? await httpClient.put(`Activos/${id}`, body) : await httpClient.post("Activos", body)
    return result.data
  },

  async uploadImage(id, file) {
    const body = new FormData()
    body.append("file", file)
    return (await httpClient.post(`Activos/${id}/image`, body)).data
  },

  async cambiarEstado(id, estado, observacion) {
    return (await httpClient.put(`Activos/${id}/estado`, { estado, observacion })).data
  },

  async registrarLectura(id, body) {
    return (await httpClient.post(`Activos/${id}/lecturas`, body)).data
  },

  async getHistorial(id, pageNumber, options) {
    return httpClient.get(`Activos/${id}/historial`, { ...options, params: { pageNumber, pageSize: 10 } })
  },
}
