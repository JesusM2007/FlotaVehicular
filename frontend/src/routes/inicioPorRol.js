import { ROL_ADMINISTRADOR, ROL_COORDINADOR_TECNICO } from "@/schemas/usuarioSchema"

export function inicioPorRol(rol) {
  if (rol === ROL_ADMINISTRADOR) return "/dashboard"
  if (rol === ROL_COORDINADOR_TECNICO) return "/ordenes?estado=pendientes"
  return "/ordenes"
}
