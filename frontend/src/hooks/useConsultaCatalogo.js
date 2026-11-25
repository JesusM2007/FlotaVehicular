import { useEffect, useState } from "react"
import { catalogoService } from "@/services/catalogoService"

export function useConsultaCatalogo(ruta, params, revision = 0) {
  const [respuesta, setRespuesta] = useState(null)
  const claveParametros = JSON.stringify(params ?? {})
  const clave = JSON.stringify([ruta, claveParametros, revision])

  useEffect(() => {
    if (!ruta) return
    const controller = new AbortController()
    catalogoService.get(ruta, { params: JSON.parse(claveParametros), signal: controller.signal })
      .then((result) => {
        if (!controller.signal.aborted) setRespuesta({ clave, result })
      })
      .catch((error) => {
        if (!controller.signal.aborted) setRespuesta({ clave, error })
      })
    return () => controller.abort()
  }, [ruta, claveParametros, clave])

  const actual = respuesta?.clave === clave ? respuesta : null
  return { ...actual, loading: Boolean(ruta) && !actual }
}
