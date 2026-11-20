import { useEffect, useState } from "react"
import { activoService } from "@/services/activoService"

// Maneja los estados de la petición del listado de vehículos.
export function useActivos(pagination) {
  const [reloadCount, setReloadCount] = useState(0)
  const [result, setResult] = useState({ key: null, data: null, error: null })

  const paginationKey = JSON.stringify(pagination)
  const requestKey = `${paginationKey}#${reloadCount}`

  useEffect(() => {
    const controller = new AbortController()

    activoService
      .getAll(JSON.parse(paginationKey), { signal: controller.signal })
      .then((data) => setResult({ key: requestKey, data, error: null }))
      .catch((error) => {
        if (error.name !== "AbortError") {
          setResult({ key: requestKey, data: null, error })
        }
      })

    return () => controller.abort()
  }, [paginationKey, requestKey])

  const loading = result.key !== requestKey

  return {
    data: loading ? null : result.data,
    error: loading ? null : result.error,
    loading,
    reload: () => setReloadCount((count) => count + 1),
  }
}
