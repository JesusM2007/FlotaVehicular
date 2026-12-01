import { useState } from "react"
import { Link, useLocation, useParams } from "react-router"
import { ArrowLeft, CircleCheck } from "lucide-react"
import { toast } from "sonner"
import EstadoError from "@/components/shared/EstadoError"
import NotFound from "@/components/shared/NotFound"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import { useAuth } from "@/hooks/useAuth"
import { campoNumero, cantidad, catalogos, formCampo } from "@/features/catalogos/catalogos"
import ConfirmDialog from "@/components/shared/ConfirmDialog"
import CatalogoDialog from "@/features/catalogos/components/CatalogoDialog"
import StockBadge from "@/features/catalogos/components/StockBadge"
import { useConsulta } from "@/hooks/useConsulta"
import { ROL_ADMINISTRADOR } from "@/schemas/usuarioSchema"
import { especialidadService, proveedorService, repuestoService, tecnicoService } from "@/services/catalogoService"
import Cargando from "@/components/shared/Cargando"
import { formatCurrency, formatDate } from "@/utils/format"

export default function CatalogoDetallePage() {
  const { catalogo, id } = useParams()
  const identificador = Number(id)
  if (!(catalogo === "tecnicos" || catalogo === "repuestos")
    || !Number.isInteger(identificador) || identificador <= 0 || identificador > 2147483647) return <NotFound />
  return <Detalle key={`${catalogo}/${id}`} tipo={catalogo} id={identificador} />
}

function Detalle({ tipo, id }) {
  const { usuario } = useAuth()
  const { state } = useLocation()
  const admin = usuario.rol === ROL_ADMINISTRADOR
  const config = catalogos[tipo]
  const [revision, setRevision] = useState(0)
  const [formulario, setFormulario] = useState(null)
  const [certificacion, setCertificacion] = useState(null)
  const consulta = useConsulta(config.servicio.detalle, { id }, revision)
  const esTecnico = tipo === "tecnicos"
  const opciones = useConsulta(admin ? (esTecnico ? especialidadService.listar : proveedorService.listar) : null, null, revision)
  const comparacion = useConsulta(esTecnico ? null : repuestoService.proveedores, { id }, revision)
  const item = consulta.result?.data
  const recargar = () => setRevision((prev) => prev + 1)
  const volver = `/catalogos/${tipo}${state?.filtros ? "?" + state.filtros : ""}`

  function cerrar() {
    setFormulario(null)
    setCertificacion(null)
  }

  function alGuardar() {
    cerrar()
    toast.success("Cambios guardados.")
    recargar()
  }

  function editar() {
    setFormulario({ titulo: `Editar ${config.entidad}`, campos: config.campos, inicial: item,
      guardar: (datos) => config.servicio.guardar(id, datos) })
  }

  function agregarCertificacion(opciones) {
    setFormulario({
      titulo: "Agregar especialidad",
      campos: [
        formCampo("idEspecialidad", "Especialidad", { type: "select", opciones }),
        formCampo("nivelCertificacion", "Nivel de certificación", { minLength: 2, maxLength: 100 }),
        formCampo("fechaObtencion", "Fecha de obtención", { type: "date" }),
      ],
      guardar: (datos) => tecnicoService.agregarEspecialidad(id, datos),
    })
  }

  function editarProveedor(proveedor, opciones) {
    const editar = Boolean(proveedor)
    setFormulario({
      titulo: editar ? "Editar condiciones" : "Agregar proveedor",
      campos: [
        ...(!editar ? [formCampo("idProveedor", "Proveedor", { type: "select", opciones })] : []),
        campoNumero("precioOfrecido", "Precio ofrecido"),
        campoNumero("tiempoEntregaDias", "Plazo de entrega (días)", 0, 2147483647, 1),
        formCampo("descripcion", "Descripción", { type: "textarea", maxLength: 500, opcional: true }),
      ],
      inicial: proveedor,
      guardar: (datos) => repuestoService.guardarProveedor(id, proveedor?.idProveedor, datos),
    })
  }

  return (
    <section className="grid gap-5">
      <Button asChild variant="ghost" className="w-fit"><Link to={volver}><ArrowLeft /> Volver al listado</Link></Button>
      {consulta.loading && <Cargando>Cargando detalle…</Cargando>}
      {consulta.error && <EstadoError error={consulta.error} onRetry={recargar} />}
      {item && (
        <>
          <div className="flex flex-wrap items-center justify-between gap-3">
            <h1 className="text-2xl font-semibold">{item[config.nombre]}</h1>
            <div className="flex flex-wrap gap-2">
              {admin && <Button variant="outline" onClick={editar}>Editar {config.entidad}</Button>}
              {admin && !esTecnico && <Button onClick={() => setFormulario({
                titulo: "Registrar entrada de stock",
                campos: [campoNumero("cantidad", `Cantidad recibida (${item.unidadMedida})`, 0.01)],
                guardar: (datos) => repuestoService.registrarEntrada(id, datos),
              })}>Registrar entrada de stock</Button>}
            </div>
          </div>
          <Card>
            <CardHeader><CardTitle>Datos generales</CardTitle></CardHeader>
            <CardContent>
              <dl className="grid gap-3 text-sm sm:grid-cols-2 lg:grid-cols-3">
                {config.columnas.filter(([key]) => key !== config.nombre).map(([key, label, render]) => (
                  <Dato key={key} label={label}>
                    {key === "stockStatus" ? <StockBadge faltante={item.cantidadFaltante} />
                      : render ? render(item[key], item) : item[key] ?? "—"}
                  </Dato>
                ))}
                {esTecnico ? (
                  <><Dato label="Teléfono">{item.telefono}</Dato><Dato label="Correo">{item.correo}</Dato></>
                ) : <Dato label="Descripción">{item.descripcion}</Dato>}
              </dl>
            </CardContent>
          </Card>
          {admin && opciones.error && <EstadoError error={opciones.error} onRetry={recargar} />}
          {esTecnico ? (
            <EspecialidadesTecnico item={item} admin={admin} opciones={opciones.result?.data ?? []}
              onAgregar={agregarCertificacion} onQuitar={setCertificacion} />
          ) : (
            <ProveedoresRepuesto item={item} admin={admin} consulta={comparacion} recargar={recargar}
              opciones={opciones.result?.data ?? []} onAbrir={editarProveedor} />
          )}
        </>
      )}
      {formulario && (
        <CatalogoDialog titulo={formulario.titulo} descripcion="Complete los datos para guardar los cambios."
          campos={formulario.campos} inicial={formulario.inicial}
          guardar={formulario.guardar}
          onClose={cerrar} onSaved={alGuardar} />
      )}
      {certificacion && (
        <ConfirmDialog titulo="Quitar especialidad"
          descripcion={`Se quitará la certificación en «${certificacion.nombreEspecialidad}» de este técnico.`}
          accion={() => tecnicoService.quitarEspecialidad(id, certificacion.idEspecialidad)}
          onClose={cerrar} onSaved={alGuardar} />
      )}
    </section>
  )
}

function Dato({ label, children }) {
  return <div><dt className="text-muted-foreground">{label}</dt><dd className="break-words font-medium">{children}</dd></div>
}

function EspecialidadesTecnico({ item, admin, opciones, onAgregar, onQuitar }) {
  const especialidades = item.especialidades ?? []
  const vinculadas = new Set(especialidades.map((e) => e.idEspecialidad))
  const disponibles = opciones.filter((e) => !vinculadas.has(e.idEspecialidad)).map((e) => [e.idEspecialidad, e.nombre])
  return (
    <Card>
      <CardHeader className="flex flex-wrap items-center justify-between gap-2">
        <CardTitle>Especialidades</CardTitle>
        {admin && <Button variant="outline" disabled={!disponibles.length} onClick={() => onAgregar(disponibles)}>Agregar especialidad</Button>}
      </CardHeader>
      <CardContent>
        {especialidades.length === 0 ? <p className="text-sm text-muted-foreground">Sin especialidades asignadas.</p> : (
          <Table>
            <TableHeader><TableRow>
              <TableHead>Especialidad</TableHead><TableHead>Nivel de certificación</TableHead>
              <TableHead>Fecha de obtención</TableHead><TableHead>Antigüedad</TableHead>
              {admin && <TableHead>Acciones</TableHead>}
            </TableRow></TableHeader>
            <TableBody>
              {especialidades.map((e) => <TableRow key={e.idEspecialidad}>
                <TableCell>{e.nombreEspecialidad}</TableCell><TableCell>{e.nivelCertificacion}</TableCell>
                <TableCell>{formatDate(e.fechaObtencion)}</TableCell><TableCell>{e.antiguedadAnios} años</TableCell>
                {admin && <TableCell><Button variant="ghost" size="sm" onClick={() => onQuitar(e)}>Quitar</Button></TableCell>}
              </TableRow>)}
            </TableBody>
          </Table>
        )}
      </CardContent>
    </Card>
  )
}

function ProveedoresRepuesto({ item, admin, consulta, recargar, opciones, onAbrir }) {
  const proveedores = consulta.result?.data ?? []
  const vinculados = new Set((item.proveedores ?? []).map((p) => p.idProveedor))
  const disponibles = opciones.filter((p) => !vinculados.has(p.idProveedor)).map((p) => [p.idProveedor, p.nombre])
  return (
    <Card>
      <CardHeader className="flex flex-wrap items-center justify-between gap-2">
        <CardTitle>Proveedores</CardTitle>
        {admin && <Button variant="outline" disabled={!disponibles.length} onClick={() => onAbrir(null, disponibles)}>Agregar proveedor</Button>}
      </CardHeader>
      <CardContent className="grid gap-3">
        {consulta.loading ? <Cargando>Cargando comparación…</Cargando>
          : consulta.error ? <EstadoError error={consulta.error} onRetry={recargar} />
          : proveedores.length === 0 ? <p className="text-sm text-muted-foreground">Sin proveedores asociados.</p> : (
            <>
              <Table>
                <TableHeader><TableRow>
                  <TableHead>Proveedor</TableHead><TableHead>Precio</TableHead>
                  <TableHead>Entrega (días)</TableHead><TableHead>Puntaje</TableHead>
                  {admin && <TableHead>Acciones</TableHead>}
                </TableRow></TableHeader>
                <TableBody>
                  {proveedores.map((p) => <TableRow key={p.idProveedor}>
                    <TableCell>
                      <div className="flex flex-wrap gap-2">
                        <span>{p.nombreProveedor}</span>
                        {p.posicion === 1 && (
                          <Badge variant="secondary"><CircleCheck aria-hidden="true" /> Recomendado</Badge>
                        )}
                      </div>
                    </TableCell>
                    <TableCell>{formatCurrency(p.precioOfrecido)}</TableCell>
                    <TableCell>{p.tiempoEntregaDias}</TableCell>
                    <TableCell>{cantidad(p.puntaje)}</TableCell>
                    {admin && <TableCell><Button variant="outline" size="sm" onClick={() => onAbrir(p)}>Editar condiciones</Button></TableCell>}
                  </TableRow>)}
                </TableBody>
              </Table>
              <p className="text-sm text-muted-foreground">Ponderación del API: 60 % precio y 40 % tiempo de entrega. Un puntaje menor indica una oferta más conveniente.</p>
            </>
          )}
      </CardContent>
    </Card>
  )
}
