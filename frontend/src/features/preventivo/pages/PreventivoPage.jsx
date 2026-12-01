import { useState } from "react"
import { Link, useNavigate } from "react-router"
import { RefreshCw } from "lucide-react"
import { toast } from "sonner"
import EstadoError from "@/components/shared/EstadoError"
import EstadoVacio from "@/components/shared/EstadoVacio"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import { useAuth } from "@/hooks/useAuth"
import EstadoPreventivoBadge from "@/features/activos/components/EstadoPreventivoBadge"
import { cantidad } from "@/features/catalogos/catalogos"
import CatalogoDialog from "@/features/catalogos/components/CatalogoDialog"
import { useConsulta } from "@/hooks/useConsulta"
import { catalogoService } from "@/services/catalogoService"
import { ROL_ADMINISTRADOR } from "@/schemas/usuarioSchema"
import { preventivoService } from "@/services/preventivoService"

const formatoFecha = new Intl.DateTimeFormat("es-CR", { dateStyle: "medium", timeStyle: "short" })
const columnas = ["Vehículo", "Categoría", "Variable", "Lectura base", "Lectura actual", "Uso acumulado", "Umbral", "Intervalo consumido", "Estado", "Acciones"]

function lectura(valor, unidad) {
  return valor == null ? "—" : `${cantidad(valor)} ${unidad}`
}

export default function PreventivoPage() {
  const { usuario } = useAuth()
  const navigate = useNavigate()
  const admin = usuario.rol === ROL_ADMINISTRADOR
  const [revision, setRevision] = useState(0)
  const alertas = useConsulta(preventivoService.alertas, null, revision)
  const [evaluacion, setEvaluacion] = useState(null)
  const [evaluando, setEvaluando] = useState(false)
  const [errorEvaluacion, setErrorEvaluacion] = useState(null)
  const [mostrarTodos, setMostrarTodos] = useState(false)
  const [generarPara, setGenerarPara] = useState(null)
  const datos = evaluacion?.datos ?? alertas.result?.data ?? []
  const vencidos = datos.filter((item) => item.estadoPreventivo === "Vencido").length
  const proximos = datos.filter((item) => item.estadoPreventivo === "Próximo").length
  const filas = mostrarTodos ? datos : datos.filter((item) => ["Vencido", "Próximo"].includes(item.estadoPreventivo))
  const datosDisponibles = Boolean(evaluacion || alertas.result)

  async function evaluar() {
    setEvaluando(true)
    setErrorEvaluacion(null)
    try {
      const datos = await preventivoService.evaluar()
      setEvaluacion({ datos, fecha: new Date() })
    } catch (error) {
      setErrorEvaluacion(error)
    } finally {
      setEvaluando(false)
    }
  }

  return (
    <section className="grid grid-cols-1 gap-5">
      <header className="flex flex-wrap items-start justify-between gap-3">
        <div>
          <h1 className="text-2xl font-semibold">Mantenimiento preventivo</h1>
          {evaluacion && <p className="text-sm text-muted-foreground">Última evaluación {formatoFecha.format(evaluacion.fecha)}</p>}
        </div>
        {admin && <Button disabled={evaluando} onClick={evaluar}>
          <RefreshCw className={evaluando ? "animate-spin" : undefined} /> {evaluando ? "Evaluando…" : "Evaluar"}
        </Button>}
      </header>
      {evaluando && <p role="status">Evaluando el kilometraje registrado…</p>}
      {errorEvaluacion && <EstadoError error={errorEvaluacion} onRetry={evaluar} />}
      {!evaluacion && alertas.loading && <p role="status">Cargando alertas preventivas…</p>}
      {!evaluacion && alertas.error && <EstadoError error={alertas.error} onRetry={() => setRevision((n) => n + 1)} />}
      {datosDisponibles && (
        <>
          <div className="grid grid-cols-2 gap-3">
            <Resumen estado="Vencido" total={vencidos} />
            <Resumen estado="Próximo" total={proximos} />
          </div>
          {evaluacion && <label className="flex items-center gap-2 text-sm">
            <input type="checkbox" className="size-4 accent-primary" checked={mostrarTodos}
              onChange={(event) => setMostrarTodos(event.target.checked)} />
            Mostrar todos los vehículos evaluados
          </label>}
          {filas.length === 0 ? <EstadoVacio mensaje={mostrarTodos ? "No hay vehículos evaluados."
            : "Todos los activos están al día según su uso registrado."} /> : (
            <div className="min-w-0 rounded-lg border bg-card">
              <Table>
                <TableHeader><TableRow>{columnas.map((columna) => <TableHead key={columna}>{columna}</TableHead>)}</TableRow></TableHeader>
                <TableBody>{filas.map((item) => (
                  <TableRow key={item.idActivo}>
                    <TableCell className="min-w-36 whitespace-normal">
                      <Link to={`/activos/${item.idActivo}`} className="font-medium hover:underline">{item.codigo} · {item.nombre}</Link>
                    </TableCell>
                    <TableCell className="whitespace-normal">{item.categoria}</TableCell>
                    <TableCell>{item.variableControl} ({item.unidad})</TableCell>
                    <TableCell>{lectura(item.lecturaBase, item.unidad)}</TableCell>
                    <TableCell>{lectura(item.lecturaActual, item.unidad)}</TableCell>
                    <TableCell>{lectura(item.kilometrajeAcumulado, item.unidad)}</TableCell>
                    <TableCell>{lectura(item.intervaloMantenimientoKilometros, item.unidad)}</TableCell>
                    <TableCell><Porcentaje item={item} /></TableCell>
                    <TableCell><EstadoPreventivoBadge estado={item.estadoPreventivo} conIcono /></TableCell>
                    <TableCell><AccionPreventiva item={item} admin={admin} onGenerar={setGenerarPara} /></TableCell>
                  </TableRow>
                ))}</TableBody>
              </Table>
            </div>
          )}
        </>
      )}
      {admin && generarPara && <GenerarOrden item={generarPara} onClose={() => setGenerarPara(null)}
        onSaved={(orden) => {
          setGenerarPara(null)
          toast.success(`Orden preventiva ${orden.codigo} generada.`)
          navigate(`/ordenes/${orden.idOrdenMantenimiento}`)
        }} />}
    </section>
  )
}

function Resumen({ estado, total }) {
  return <Card>
    <CardHeader><CardTitle><EstadoPreventivoBadge estado={estado} conIcono /></CardTitle></CardHeader>
    <CardContent><p className="text-2xl font-semibold">{total}</p></CardContent>
  </Card>
}

function Porcentaje({ item }) {
  const valor = item.porcentajeConsumido
  if (valor == null) return "—"
  const color = item.estadoPreventivo === "Vencido" ? "accent-red-600"
    : item.estadoPreventivo === "Próximo" ? "accent-amber-500" : "accent-primary"
  return <div className="grid min-w-24 gap-1">
    <span>{cantidad(valor)} %</span>
    <progress className={`h-2 w-full ${color}`} max={100} value={Math.min(valor, 100)}
      aria-label={`Intervalo consumido de ${item.codigo}`} aria-valuetext={`${cantidad(valor)} %`} />
  </div>
}

function AccionPreventiva({ item, admin, onGenerar }) {
  if (item.tieneOrdenPreventivaAbierta) return item.idOrdenPreventivaAbierta
    ? <Button asChild size="sm" variant="outline"><Link to={`/ordenes/${item.idOrdenPreventivaAbierta}`}>
      {item.codigoOrdenPreventivaAbierta}
    </Link></Button>
    : <span>{item.codigoOrdenPreventivaAbierta}</span>
  if (!admin || !["Vencido", "Próximo"].includes(item.estadoPreventivo)) return "—"
  if (item.estadoActivo !== "Operativo") return <span className="text-muted-foreground">{item.estadoActivo || "—"}</span>
  return <Button size="sm" onClick={() => onGenerar(item)}>Generar orden preventiva</Button>
}

function GenerarOrden({ item, onClose, onSaved }) {
  const [revision, setRevision] = useState(0)
  const tipos = useConsulta(catalogoService.tiposMantenimiento, null, revision)
  const opciones = (tipos.result?.data ?? []).filter((tipo) => tipo.modalidad === "Preventivo")
    .map((tipo) => [tipo.idTipoMantenimiento, tipo.nombre])
  return <CatalogoDialog titulo="Generar orden preventiva" descripcion={`${item.codigo} · ${item.nombre}`}
    campos={[{ key: "idTipoMantenimiento", label: "Tipo de mantenimiento *", type: "select", opciones }]}
    deshabilitado={!opciones.length} textoGuardar="Generar orden"
    guardar={(datos) => preventivoService.generarOrden(item.idActivo, datos)} onClose={onClose} onSaved={onSaved}>
    {tipos.loading && <p role="status">Cargando tipos de mantenimiento…</p>}
    {tipos.error && <EstadoError error={tipos.error} onRetry={() => setRevision((n) => n + 1)} />}
    {tipos.result && !opciones.length && <p>No hay tipos de mantenimiento preventivo configurados.</p>}
  </CatalogoDialog>
}
