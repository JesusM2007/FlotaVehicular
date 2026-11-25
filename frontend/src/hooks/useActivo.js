import { useEffect, useState } from "react"
import { activoService } from "@/services/activoService"

// Hook para consultar el detalle de un vehículo por su identificador.
export function useActivo(id) {
  const [result, setResult] = useState(null)
  const [revision, setRevision] = useState(0)
  const clave = `${id}/${revision}`

  useEffect(() => {
    const controller = new AbortController()

    activoService
      .getById(id, { signal: controller.signal })
      .then((activo) => {
        if (!controller.signal.aborted) setResult({ clave, activo })
      })
      .catch((error) => {
        if (!controller.signal.aborted) {
          setResult({ clave, error })
        }
      })

    return () => controller.abort()
  }, [id, clave])

  const loading = result?.clave !== clave

  return {
    activo: loading ? null : result.activo,
    error: loading ? null : result.error,
    loading,
    reload: () => setRevision((actual) => actual + 1),
  }
}
