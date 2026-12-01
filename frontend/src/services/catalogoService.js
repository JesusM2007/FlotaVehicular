import { httpClient } from "@/api/httpClient"

function recurso(ruta) {
  return {
    listar(_params, options) {
      return httpClient.get(ruta, options)
    },
    paginar({ page, pageSize }, options) {
      return httpClient.get(`${ruta}/pagination/${page}/${pageSize}`, options)
    },
    detalle({ id }, options) {
      return httpClient.get(`${ruta}/${id}`, options)
    },
    async guardar(id, datos) {
      const response = id ? await httpClient.put(`${ruta}/${id}`, datos) : await httpClient.post(ruta, datos)
      return response.data
    },
    eliminar(id) {
      return httpClient.delete(`${ruta}/${id}`)
    },
  }
}

export const tecnicoService = {
  ...recurso("Tecnicos"),
  buscar(params, options) {
    return httpClient.get("Tecnicos/search", { ...options, params })
  },
  agregarEspecialidad(id, datos) {
    return httpClient.post(`Tecnicos/${id}/especialidades`, datos)
  },
  quitarEspecialidad(id, idEspecialidad) {
    return httpClient.delete(`Tecnicos/${id}/especialidades/${idEspecialidad}`)
  },
}

export const repuestoService = {
  ...recurso("Repuestos"),
  paginar({ page, pageSize, stockBajo }, options) {
    return httpClient.get(`Repuestos/pagination/${page}/${pageSize}`, {
      ...options,
      params: { stockBajo: stockBajo || undefined },
    })
  },
  proveedores({ id }, options) {
    return httpClient.get(`Repuestos/${id}/proveedores/comparacion`, options)
  },
  guardarProveedor(id, idProveedor, datos) {
    const ruta = `Repuestos/${id}/proveedores`
    return idProveedor ? httpClient.put(`${ruta}/${idProveedor}`, datos) : httpClient.post(ruta, datos)
  },
  registrarEntrada(id, datos) {
    return httpClient.post(`Repuestos/${id}/entrada-stock`, datos)
  },
}

export const categoriaService = recurso("CategoriasActivo")
export const especialidadService = recurso("Especialidades")
export const proveedorService = recurso("Proveedores")

export const catalogoService = {
  tiposMantenimiento(_params, options) {
    return httpClient.get("TiposMantenimiento", options)
  },
  estadosOrden(_params, options) {
    return httpClient.get("EstadosOrden", options)
  },
}
