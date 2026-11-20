import * as z from "zod"

// Esquema de validación del formulario de inicio de sesión.
// La validación del cliente mejora la experiencia, pero no reemplaza
// las validaciones que ya existen en el backend.
export const loginSchema = z.object({
  login: z.string().trim().min(1, "El usuario es requerido."),
  password: z.string().min(1, "La contraseña es requerida."),
})
