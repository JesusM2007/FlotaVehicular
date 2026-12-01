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
    if (categoria || estado) {
      const ruta = categoria ? `Activos/by-categoria-activo/${categoria}` : `Activos/by-estado-activo/${estado}`
      const result = await httpClient.get(ruta, options)
      const filtrados = (result.data ?? []).filter((activo) =>
        !estado || activo.idEstadoActivo === estado)
      return {
        items: filtrados.slice((page - 1) * pageSize, page * pageSize),
        page, pageSize, totalCount: filtrados.length, totalPages: Math.ceil(filtrados.length / pageSize),
      }
    }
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

  async getCategorias(puedeConsultarCatalogo, options) {
    if (puedeConsultarCatalogo) return (await httpClient.get("CategoriasActivo", options)).data
    const { data } = await httpClient.get("Activos", options)
    return Array.from(new Map(data.map((a) => [a.idCategoriaActivo, {
      idCategoriaActivo: a.idCategoriaActivo, nombre: a.nombreCategoria,
    }])).values()).sort((a, b) => a.nombre.localeCompare(b.nombre, "es"))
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
