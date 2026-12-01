import { categoriaService, especialidadService, proveedorService, repuestoService, tecnicoService } from "@/services/catalogoService"
import { formatCurrency, formatKilometraje } from "@/utils/format"

export const ROLES_CATALOGOS = ["Administrador", "Coordinador/Técnico"]

export const formCampo = (key, label, options = {}) => ({ key, label, ...options })
export const campoNumero = (key, label, min = 0, max, step = "0.01") =>
  formCampo(key, label, { type: "number", min, max, step })

const texto = (key, label, maxLength, minLength) => formCampo(key, label, { maxLength, minLength })
const descripcion = formCampo("descripcion", "Descripción", { type: "textarea", maxLength: 500 })
const contacto = [
  formCampo("telefono", "Teléfono", { type: "tel", maxLength: 20 }),
  formCampo("correo", "Correo", { type: "email", maxLength: 100 }),
]

export const cantidad = (valor) => new Intl.NumberFormat("es-CR", { maximumFractionDigits: 2 }).format(valor)

export const catalogos = {
  categorias: {
    titulo: "Categorías", entidad: "categoría", servicio: categoriaService, id: "idCategoriaActivo", nombre: "nombre",
    campos: [texto("nombre", "Nombre", 100, 2), descripcion],
    seccion: {
      titulo: "Regla de mantenimiento preventivo",
      campos: [
        formCampo("variableControl", "Variable de control", {
          type: "select", valorTexto: true, inicial: "Kilometraje", opciones: [["Kilometraje", "Kilometraje (km)"]],
        }),
        campoNumero("intervaloMantenimientoKilometros", "Umbral preventivo (km)", 1, 10000),
        campoNumero("margenAvisoKilometros", "Margen de aviso (km)", 0, 1000),
      ],
    },
    columnas: [["nombre", "Nombre"], ["descripcion", "Descripción"], ["variableControl", "Variable de control"],
      ["intervaloMantenimientoKilometros", "Umbral", formatKilometraje],
      ["margenAvisoKilometros", "Margen de aviso", formatKilometraje], ["cantidadActivos", "Vehículos"]],
  },
  tecnicos: {
    titulo: "Técnicos", entidad: "técnico", servicio: tecnicoService, id: "idTecnico", nombre: "nombreCompleto", detalle: true,
    campos: [texto("identificacion", "Identificación", 30, 2), texto("nombreCompleto", "Nombre completo", 150, 2),
      ...contacto, campoNumero("tarifaHora", "Tarifa por hora"),
      formCampo("disponible", "Disponible", { type: "checkbox", inicial: true }),
      formCampo("activo", "Activo", { type: "checkbox", inicial: true })],
    columnas: [["nombreCompleto", "Nombre completo"], ["identificacion", "Identificación"],
      ["disponible", "Disponibilidad", (v, fila) => !fila.activo ? "Inactivo" : v ? "Disponible" : "No disponible"],
      ["tarifaHora", "Tarifa por hora", formatCurrency], ["cantidadEspecialidades", "Especialidades"]],
  },
  especialidades: {
    titulo: "Especialidades", entidad: "especialidad", servicio: especialidadService, id: "idEspecialidad", nombre: "nombre",
    campos: [texto("nombre", "Nombre", 100, 2), descripcion],
    columnas: [["nombre", "Nombre"], ["descripcion", "Descripción"]],
  },
  repuestos: {
    titulo: "Repuestos", entidad: "repuesto", servicio: repuestoService, id: "idRepuesto", nombre: "nombre", detalle: true,
    campos: [texto("codigo", "Código", 50, 2), texto("nombre", "Nombre", 100, 2),
      descripcion, texto("unidadMedida", "Unidad de medida", 30),
      campoNumero("stockActual", "Stock actual"), campoNumero("stockMinimo", "Stock mínimo")],
    columnas: [["codigo", "Código"], ["nombre", "Nombre"], ["unidadMedida", "Unidad"],
      ["stockActual", "Stock actual", cantidad], ["stockMinimo", "Stock mínimo", cantidad],
      ["cantidadFaltante", "Faltante", cantidad], ["stockStatus", "Estado de stock"]],
  },
  proveedores: {
    titulo: "Proveedores", entidad: "proveedor", servicio: proveedorService, id: "idProveedor", nombre: "nombre",
    campos: [texto("nombre", "Nombre", 150, 2), texto("contacto", "Contacto", 150), ...contacto,
      texto("direccion", "Dirección", 250), formCampo("condicionesGenerales", "Condiciones generales", { type: "textarea", maxLength: 1000 })],
    columnas: [["nombre", "Nombre"], ["contacto", "Contacto"], ["telefono", "Teléfono"], ["correo", "Correo"]],
  },
}
