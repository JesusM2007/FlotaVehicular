import { useForm } from "react-hook-form"
import { zodResolver } from "@hookform/resolvers/zod"
import { Button } from "@/components/ui/button"
import {
  Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle,
} from "@/components/ui/dialog"
import { Field, FieldError, FieldGroup, FieldLabel } from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { ROL_ADMINISTRADOR, usuarioSchema } from "@/schemas/usuarioSchema"
import { usuarioService } from "@/services/usuarioService"
import { applyServerErrors, getErrorMessage } from "@/utils/apiError"

const campos = [
  { name: "nombreCompleto", label: "Nombre completo" },
  { name: "login", label: "Usuario", autoComplete: "off" },
  { name: "password", label: "Contraseña", type: "password", autoComplete: "new-password" },
]

export default function UsuarioFormDialog({ usuario, esCuentaActual, roles, onClose, onSaved }) {
  const esEdicion = usuario != null
  const rolesDisponibles = esCuentaActual ? roles.filter((rol) => rol.nombre === ROL_ADMINISTRADOR) : roles
  const { register, handleSubmit, setError, formState: { errors, isSubmitting } } = useForm({
    resolver: zodResolver(usuarioSchema(esEdicion)),
    defaultValues: {
      nombreCompleto: usuario?.nombreCompleto ?? "",
      login: usuario?.login ?? "",
      idRol: usuario ? String(usuario.idRol) : "",
      password: "",
    },
  })

  async function guardar(valores) {
    const { password, idRol, ...datos } = valores
    try {
      const guardado = await usuarioService.save(usuario?.idUsuario, {
        ...datos, idRol: Number(idRol), ...(password ? { password } : {}),
      })
      onSaved(guardado)
    } catch (error) {
      if (error.data?.codigo === "LOGIN_DUPLICADO") {
        setError("login", { type: "server", message: getErrorMessage(error) })
      } else if (!applyServerErrors(error, setError, [...campos.map(({ name }) => name), "idRol"])) {
        setError(error.data?.codigo === "ROL_INVALIDO" ? "idRol" : "root",
          { type: "server", message: getErrorMessage(error) })
      }
    }
  }

  return (
    <Dialog open onOpenChange={(open) => { if (!open && !isSubmitting) onClose() }}>
      <DialogContent showCloseButton={!isSubmitting} className="max-h-[90svh] overflow-y-auto sm:max-w-md">
        <DialogHeader>
          <DialogTitle>{esEdicion ? "Editar usuario" : "Nuevo usuario"}</DialogTitle>
          <DialogDescription>
            {esEdicion ? "Deje la contraseña en blanco para conservar la actual." : "Complete los datos de la nueva cuenta."}
          </DialogDescription>
        </DialogHeader>
        <form onSubmit={handleSubmit(guardar)} noValidate className="grid gap-4">
          <FieldGroup>
            {campos.map(({ name, label, type, autoComplete }) => (
              <Field key={name} data-invalid={Boolean(errors[name])}>
                <FieldLabel htmlFor={`usuario-${name}`}>{label}{(name !== "password" || !esEdicion) && " *"}</FieldLabel>
                <Input id={`usuario-${name}`} type={type} autoComplete={autoComplete}
                  required={name !== "password" || !esEdicion}
                  {...register(name)} aria-invalid={Boolean(errors[name])} />
                {errors[name] && <FieldError errors={[errors[name]]} />}
              </Field>
            ))}
            <Field data-invalid={Boolean(errors.idRol)}>
              <FieldLabel htmlFor="usuario-rol">Rol *</FieldLabel>
              <select id="usuario-rol" {...register("idRol")} required aria-invalid={Boolean(errors.idRol)}
                className="h-9 rounded-md border border-input bg-background px-3">
                {!esCuentaActual && <option value="">Seleccione un rol</option>}
                {rolesDisponibles.map((rol) => (
                  <option key={rol.idRol} value={rol.idRol}>
                    {rol.nombre}
                  </option>
                ))}
              </select>
              {errors.idRol && <FieldError errors={[errors.idRol]} />}
            </Field>
          </FieldGroup>
          {errors.root && <p role="alert" className="text-sm text-destructive">{errors.root.message}</p>}
          <DialogFooter>
            <Button type="button" variant="outline" disabled={isSubmitting} onClick={onClose}>Cancelar</Button>
            <Button type="submit" disabled={isSubmitting}>
              {isSubmitting ? "Guardando…" : esEdicion ? "Guardar cambios" : "Registrar"}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}
