import { z } from "zod"

export const ROL_ADMINISTRADOR = "Administrador"
export const ROL_COORDINADOR_TECNICO = "Coordinador/Técnico"
export const ROL_SOLICITANTE = "Solicitante/Consulta"

export function usuarioSchema(esEdicion) {
  return z.object({
    nombreCompleto: z.string().trim().min(2, "Ingrese el nombre completo.")
      .max(150, "El nombre no puede superar 150 caracteres.")
      .regex(/^[^<>\p{Cc}]*$/u, "El nombre contiene caracteres no permitidos."),
    login: z.string().trim().min(1, "Ingrese el usuario.")
      .max(50, "El usuario no puede superar 50 caracteres.")
      .regex(/^[\p{L}\p{N}._-]+$/u, "Use letras, números, puntos, guiones o guiones bajos."),
    idRol: z.string().regex(/^[1-9]\d*$/, "Seleccione un rol."),
    password: z.string().min(esEdicion ? 0 : 1, "Ingrese una contraseña.")
      .max(100, "La contraseña no puede superar 100 caracteres."),
  })
}
