import { useEffect, useState } from "react"
import { usuarioService } from "@/services/usuarioService"

export function useUsuarios(idRol, activo) {
  const [revision, setRevision] = useState(0)
  const [lista, setLista] = useState(null)
  const [roles, setRoles] = useState([])
  const clave = `${idRol}/${activo}/${revision}`
  const resultado = lista?.clave === clave ? lista : null

  useEffect(() => {
    const controller = new AbortController()
    const options = { signal: controller.signal }
    Promise.all([usuarioService.getAll({ idRol, activo }, options), usuarioService.getRoles(options)])
      .then(([usuarios, roles]) => {
        if (controller.signal.aborted) return
        setRoles(roles)
        setLista({ clave, usuarios })
      })
      .catch((error) => {
        if (!controller.signal.aborted) setLista({ clave, error })
      })
    return () => controller.abort()
  }, [activo, clave, idRol])

  function recargar() {
    setRevision((anterior) => anterior + 1)
  }

  return { resultado, roles, recargar }
}
