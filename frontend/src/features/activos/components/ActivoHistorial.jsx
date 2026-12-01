import EstadoBadge from "@/components/shared/EstadoBadge"
import { useEffect, useState } from "react"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import EstadoError from "@/components/shared/EstadoError"
import EstadoVacio from "@/components/shared/EstadoVacio"
import Paginacion from "@/components/shared/Paginacion"
import Cargando from "@/components/shared/Cargando"
import { activoService } from "@/services/activoService"

const fechaHora = new Intl.DateTimeFormat("es-CR", { dateStyle: "medium", timeStyle: "short" })

export default function ActivoHistorial({ id }) {
  const [pagina, setPagina] = useState(1)
  const [intento, setIntento] = useState(0)
  const [resultado, setResultado] = useState(null)
  const clave = `${id}/${pagina}/${intento}`
  const actual = resultado?.clave === clave ? resultado : null

  useEffect(() => {
    const controller = new AbortController()
    activoService.getHistorial(id, pagina, { signal: controller.signal }).then((data) => {
      if (!controller.signal.aborted) setResultado({ clave, data })
    }).catch((error) => {
      if (!controller.signal.aborted) setResultado({ clave, error })
    })
    return () => controller.abort()
  }, [id, pagina, clave])

  return (
    <Card>
      <CardHeader><CardTitle>Historial de estados</CardTitle></CardHeader>
      <CardContent className="grid gap-4">
        {!actual && <Cargando>Cargando historial…</Cargando>}
        {actual?.error && <EstadoError error={actual.error} onRetry={() => setIntento((n) => n + 1)} />}
        {actual?.data?.data?.length === 0 && <EstadoVacio mensaje="No hay cambios de estado registrados." />}
        {actual?.data?.data?.length > 0 && (
          <>
            <ol className="grid gap-3">
              {actual.data.data.map((evento) => (
                <li key={evento.idHistorialEstadoActivo} className="grid gap-2 rounded-md border p-3 text-sm">
                  <div className="flex flex-wrap items-center justify-between gap-2">
                    <div className="flex flex-wrap items-center gap-2">
                      <EstadoBadge estado={evento.estadoAnterior} />
                      <span aria-label="a">→</span>
                      <EstadoBadge estado={evento.estadoNuevo} />
                    </div>
                    <time dateTime={evento.fechaCambio} className="text-muted-foreground">
                      {fechaHora.format(new Date(/(?:Z|[+-]\d\d:\d\d)$/i.test(evento.fechaCambio) ? evento.fechaCambio : evento.fechaCambio + "Z"))}
                    </time>
                  </div>
                  <p>{evento.usuario}{evento.codigoOrden && ` · Orden ${evento.codigoOrden}`}</p>
                  {evento.observacion && <p className="whitespace-pre-wrap break-words text-muted-foreground">{evento.observacion}</p>}
                </li>
              ))}
            </ol>
            <Paginacion page={pagina} totalPages={actual.data.totalPages} totalCount={actual.data.totalRecords} onPageChange={setPagina} />
          </>
        )}
      </CardContent>
    </Card>
  )
}
