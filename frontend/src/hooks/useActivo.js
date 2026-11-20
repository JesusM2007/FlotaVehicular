import { useEffect, useState } from "react"
import { activoService } from "@/services/activoService"

// Hook para consultar el detalle de un vehículo por su identificador.
export function useActivo(id) {
  const [result, setResult] = useState({ id: null, activo: null, error: null })

  useEffect(() => {
    const controller = new AbortController()

    activoService
      .getById(id, { signal: controller.signal })
      .then((activo) => setResult({ id, activo, error: null }))
      .catch((error) => {
        if (error.name !== "AbortError") {
          setResult({ id, activo: null, error })
        }
      })

    return () => controller.abort()
  }, [id])

  const loading = result.id !== id

  return {
    activo: loading ? null : result.activo,
    error: loading ? null : result.error,
    loading,
  }
}
