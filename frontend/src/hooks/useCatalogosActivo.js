import { useEffect, useState } from "react"
import { activoService } from "@/services/activoService"

export function useCatalogosActivo(rol) {
  const puedeConsultar = rol === "Administrador" || rol === "Coordinador/Técnico"
  const [resultado, setResultado] = useState(null)
  const [intento, setIntento] = useState(0)
  const clave = `${rol}/${intento}`

  useEffect(() => {
    const controller = new AbortController()
    const options = { signal: controller.signal }
    Promise.all([activoService.getCategorias(puedeConsultar, options), activoService.getEstados(options)])
      .then(([categorias, estados]) => {
        if (!controller.signal.aborted) setResultado({ clave, categorias, estados })
      })
      .catch((error) => {
        if (!controller.signal.aborted) setResultado({ clave, error })
      })
    return () => controller.abort()
  }, [clave, puedeConsultar])

  const actual = resultado?.clave === clave ? resultado : null
  return { ...actual, loading: !actual, retry: () => setIntento((previo) => previo + 1) }
}
