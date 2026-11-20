// Formatos de presentación reutilizables.

const moneda = new Intl.NumberFormat("es-CR", {
  style: "currency",
  currency: "CRC",
})

const numero = new Intl.NumberFormat("es-CR", {
  maximumFractionDigits: 0,
})

const fecha = new Intl.DateTimeFormat("es-CR", {
  dateStyle: "medium",
})

export function formatCurrency(value) {
  return moneda.format(Number(value ?? 0))
}

export function formatKilometraje(value) {
  return `${numero.format(Number(value ?? 0))} km`
}

export function formatDate(value) {
  if (!value) return "—"
  return fecha.format(new Date(value))
}

// Completa las rutas relativas de imágenes con el origen de la API.
const API_ORIGIN = new URL(import.meta.env.VITE_API_URL ?? "http://localhost").origin

export function resolveImageUrl(path) {
  if (!path) return null
  if (/^https?:\/\//i.test(path)) return path
  return `${API_ORIGIN}/${path.replace(/^\/+/, "")}`
}
