import { z } from "zod"

export const combustibles = ["Gasolina", "Diésel", "Híbrido", "Eléctrico", "GLP"]
export const criticidades = ["Baja", "Media", "Alta", "Critica"]

const texto = (max, min = 1) => z.string().trim().min(min, "Complete este campo.")
  .max(max, `Máximo ${max} caracteres.`).regex(/^[^<>]*$/, "No use < ni >.")

const numero = (min, max = Number.MAX_SAFE_INTEGER, entero = false) =>
  z.string().trim().min(1, "Complete este campo.").transform(Number)
    .pipe((entero ? z.number().int("Ingrese un número entero.") : z.number())
      .min(min, `El mínimo es ${min}.`).max(max, `El máximo es ${max}.`))

export const activoSchema = z.object({
  codigo: texto(50).toUpperCase().regex(/^[A-Z]{2,5}(?:-[0-9]{2})?-[0-9]{3,6}$/, "Use un código como VEH-001."),
  nombre: texto(100, 2),
  descripcion: texto(500),
  idCategoriaActivo: numero(1, 2147483647, true),
  fechaAdquisicion: z.iso.date("Indique la fecha de adquisición."),
  costoReferencia: numero(0),
  marca: texto(80),
  modelo: texto(80),
  placa: texto(20, 3).toUpperCase().regex(/^[A-Z0-9-]+$/, "Use letras, números y guiones."),
  vin: texto(17, 11),
  anio: numero(1950, 2100, true),
  tipoCombustible: z.enum(combustibles, "Seleccione el tipo de combustible."),
  ubicacion: texto(200),
  criticidad: z.enum(criticidades, "Seleccione la criticidad."),
  kilometrajeUltimoPreventivo: numero(0),
  intervaloMantenimientoKilometros: numero(0.01),
})

export function valoresActivo(activo) {
  const iniciales = { costoReferencia: "0", kilometrajeUltimoPreventivo: "0" }
  return Object.fromEntries(Object.keys(activoSchema.shape).map((campo) => [
    campo, campo === "fechaAdquisicion"
      ? activo?.fechaAdquisicion?.slice(0, 10) ?? ""
      : String(activo?.[campo] ?? iniciales[campo] ?? ""),
  ]))
}
