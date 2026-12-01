import { useEffect, useState } from "react"

export function useConsulta(consultar, params, revision = 0) {
  const [respuesta, setRespuesta] = useState(null)
  const claveParametros = JSON.stringify(params ?? {})
  const clave = JSON.stringify([claveParametros, revision])

  useEffect(() => {
    if (!consultar) return
    const controller = new AbortController()
    consultar(JSON.parse(claveParametros), { signal: controller.signal })
      .then((result) => {
        if (!controller.signal.aborted) setRespuesta({ consultar, clave, result })
      })
      .catch((error) => {
        if (!controller.signal.aborted) setRespuesta({ consultar, clave, error })
      })
    return () => controller.abort()
  }, [consultar, claveParametros, clave])

  const actual = respuesta?.consultar === consultar && respuesta?.clave === clave ? respuesta : null
  return { ...actual, loading: Boolean(consultar) && !actual }
}
