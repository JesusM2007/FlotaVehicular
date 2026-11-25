import { useEffect, useState } from "react"
import { HubConnectionBuilder, LogLevel } from "@microsoft/signalr"
import { tokenStorage } from "@/utils/tokenStorage"

export function useAlertasStock(habilitado, recargar) {
  const [estado, setEstado] = useState("Conectando…")
  const [avisos, setAvisos] = useState([])

  useEffect(() => {
    if (!habilitado) return

    const base = `${import.meta.env.VITE_API_URL.replace(/\/+$/, "")}/`
    const ruta = new URL("../hubs/stock", base)
    const conexion = new HubConnectionBuilder()
      .withUrl(ruta.href, { accessTokenFactory: () => tokenStorage.get() ?? "", withCredentials: false })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.None)
      .build()
    let cerrada = false
    let reintento

    conexion.on("StockBajo", (aviso) => {
      if (cerrada) return
      setAvisos((previos) => [aviso, ...previos.filter((previo) => previo.codigo !== aviso.codigo)])
      recargar()
    })
    conexion.onreconnecting(() => {
      if (!cerrada) setEstado("Reconectando…")
    })
    conexion.onreconnected(() => {
      if (cerrada) return
      setEstado("Alertas en tiempo real activas")
      recargar()
    })
    conexion.onclose(() => {
      if (!cerrada) programarReintento()
    })

    function programarReintento() {
      setEstado("Alertas desconectadas. Reintentando…")
      reintento = window.setTimeout(conectar, 5000)
    }

    async function conectar() {
      try {
        await conexion.start()
        if (!cerrada) {
          setEstado("Alertas en tiempo real activas")
          recargar()
        }
      } catch {
        if (!cerrada) programarReintento()
      }
    }

    void conectar()
    return () => {
      cerrada = true
      window.clearTimeout(reintento)
      conexion.off("StockBajo")
      void conexion.stop().catch(() => {})
    }
  }, [habilitado, recargar])

  return { estado: habilitado ? estado : null, avisos, cerrarAvisos: () => setAvisos([]) }
}
