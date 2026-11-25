import { useEffect, useState } from "react"
import { Plus } from "lucide-react"
import { toast } from "sonner"
import {
  AlertDialog, AlertDialogAction, AlertDialogCancel, AlertDialogContent, AlertDialogDescription,
  AlertDialogFooter, AlertDialogHeader, AlertDialogTitle,
} from "@/components/ui/alert-dialog"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import EstadoError from "@/components/shared/EstadoError"
import EstadoVacio from "@/components/shared/EstadoVacio"
import { useAuth } from "@/context/authSession"
import UsuarioFormDialog from "@/features/usuarios/components/UsuarioFormDialog"
import { usuarioService } from "@/services/usuarioService"
import { getErrorMessage } from "@/utils/apiError"
import { formatDate } from "@/utils/format"

export default function UsuariosPage() {
  const { usuario: cuentaActual } = useAuth()
  const [idRol, setIdRol] = useState("")
  const [activo, setActivo] = useState("")
  const [revision, setRevision] = useState(0)
  const [lista, setLista] = useState(null)
  const [roles, setRoles] = useState([])
  const [formulario, setFormulario] = useState(null)
  const [confirmar, setConfirmar] = useState(null)
  const [actualizando, setActualizando] = useState(false)
  const [errorEstado, setErrorEstado] = useState(null)
  const clave = `${idRol}/${activo}/${revision}`
  const resultado = lista?.clave === clave ? lista : null

  useEffect(() => {
    const controller = new AbortController()
    const options = { signal: controller.signal }
    Promise.all([usuarioService.getAll({ idRol, activo }, options), usuarioService.getRoles(options)])
      .then(([usuarios, roles]) => {
        if (controller.signal.aborted) return
        setRoles(roles)
        setLista({ clave, usuarios })
      })
      .catch((error) => {
        if (!controller.signal.aborted) setLista({ clave, error })
      })
    return () => controller.abort()
  }, [activo, clave, idRol])

  function recargar() {
    setRevision((anterior) => anterior + 1)
  }

  function esCuentaActual(usuario) {
    return String(usuario.idUsuario) === String(cuentaActual.idUsuario)
  }

  async function cambiarEstado() {
    setActualizando(true)
    setErrorEstado(null)
    try {
      const guardado = await usuarioService.cambiarEstado(confirmar.idUsuario, !confirmar.activo)
      toast.success(guardado.activo ? "Usuario activado." : "Usuario desactivado.")
      setConfirmar(null)
      recargar()
    } catch (error) {
      setErrorEstado(getErrorMessage(error))
    } finally {
      setActualizando(false)
    }
  }

  return (
    <section className="grid gap-5">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-2xl font-semibold">Usuarios</h1>
        <Button disabled={roles.length === 0} onClick={() => setFormulario({ usuario: null })}>
          <Plus /> Nuevo usuario
        </Button>
      </div>
      <div className="flex flex-wrap gap-3">
        <div className="grid gap-1 text-sm font-medium">
          <label htmlFor="usuarios-filtro-rol">Rol</label>
          <select id="usuarios-filtro-rol" value={idRol} onChange={(event) => setIdRol(event.target.value)}
            className="h-9 rounded-md border border-input bg-background px-3">
            <option value="">Todos los roles</option>
            {roles.map((rol) => <option key={rol.idRol} value={rol.idRol}>{rol.nombre}</option>)}
          </select>
        </div>
        <div className="grid gap-1 text-sm font-medium">
          <label htmlFor="usuarios-filtro-estado">Estado</label>
          <select id="usuarios-filtro-estado" value={activo} onChange={(event) => setActivo(event.target.value)}
            className="h-9 rounded-md border border-input bg-background px-3">
            <option value="">Todos los estados</option>
            <option value="true">Activos</option>
            <option value="false">Inactivos</option>
          </select>
        </div>
      </div>
      {!resultado && <p role="status">Cargando usuarios…</p>}
      {resultado?.error && <EstadoError error={resultado.error} onRetry={recargar} />}
      {resultado?.usuarios?.length === 0 && <EstadoVacio mensaje="No hay usuarios para estos filtros." />}
      {resultado?.usuarios?.length > 0 && (
        <div className="rounded-lg border bg-card">
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Nombre completo</TableHead><TableHead>Usuario</TableHead><TableHead>Rol</TableHead>
                <TableHead>Estado</TableHead><TableHead>Último acceso</TableHead><TableHead>Acciones</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {resultado.usuarios.map((usuario) => (
                <TableRow key={usuario.idUsuario}>
                  <TableCell className="font-medium">{usuario.nombreCompleto}</TableCell>
                  <TableCell>{usuario.login}</TableCell>
                  <TableCell>{usuario.rol}</TableCell>
                  <TableCell><Badge variant={usuario.activo ? "secondary" : "outline"}>{usuario.activo ? "Activo" : "Inactivo"}</Badge></TableCell>
                  <TableCell>{formatDate(usuario.fechaUltimoAcceso)}</TableCell>
                  <TableCell>
                    <div className="flex flex-wrap gap-2">
                      <Button variant="outline" size="sm" onClick={() => setFormulario({ usuario })}>Editar</Button>
                      {!esCuentaActual(usuario) && (
                        <Button variant="outline" size="sm" onClick={() => {
                          setErrorEstado(null)
                          setConfirmar(usuario)
                        }}>
                          {usuario.activo ? "Desactivar" : "Activar"}
                        </Button>
                      )}
                    </div>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </div>
      )}
      {formulario && (
        <UsuarioFormDialog usuario={formulario.usuario} roles={roles}
          esCuentaActual={formulario.usuario ? esCuentaActual(formulario.usuario) : false}
          onClose={() => setFormulario(null)}
          onSaved={() => {
            toast.success(formulario.usuario ? "Usuario actualizado." : "Usuario registrado.")
            setFormulario(null)
            recargar()
          }} />
      )}
      {confirmar && (
        <AlertDialog open onOpenChange={(open) => { if (!open && !actualizando) setConfirmar(null) }}>
          <AlertDialogContent>
            <AlertDialogHeader>
              <AlertDialogTitle>{confirmar.activo ? "Desactivar usuario" : "Activar usuario"}</AlertDialogTitle>
              <AlertDialogDescription>
                {confirmar.activo ? "Se bloqueará" : "Se habilitará"} el acceso de {confirmar.nombreCompleto}.
              </AlertDialogDescription>
            </AlertDialogHeader>
            {errorEstado && <p role="alert" className="text-sm text-destructive">{errorEstado}</p>}
            <AlertDialogFooter>
              <AlertDialogCancel disabled={actualizando}>Cancelar</AlertDialogCancel>
              <AlertDialogAction disabled={actualizando} onClick={(event) => {
                event.preventDefault()
                cambiarEstado()
              }}>
                {actualizando ? "Guardando…" : confirmar.activo ? "Desactivar" : "Activar"}
              </AlertDialogAction>
            </AlertDialogFooter>
          </AlertDialogContent>
        </AlertDialog>
      )}
    </section>
  )
}
