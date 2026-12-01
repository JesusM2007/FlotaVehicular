import { useState } from "react"
import { Button } from "@/components/ui/button"
import {
  Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle,
} from "@/components/ui/dialog"
import { Field, FieldError, FieldLabel } from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { getErrorMessage, getFieldError } from "@/utils/apiError"

function mensajeValidacion(campo) {
  const { validity, type, min, max, minLength, maxLength } = campo
  if (validity.valueMissing) return type === "select-one" ? "Seleccione una opción." : "Complete este campo."
  if (validity.rangeUnderflow) return `El valor mínimo es ${min}.`
  if (validity.rangeOverflow) return `El valor máximo es ${max}.`
  if (validity.tooShort) return `Ingrese al menos ${minLength} caracteres.`
  if (validity.tooLong) return `Ingrese hasta ${maxLength} caracteres.`
  if (validity.typeMismatch && type === "email") return "Ingrese un correo electrónico válido."
  if (validity.badInput || validity.stepMismatch) return "Ingrese un número válido."
  return "Revise el formato de este campo."
}

export default function CatalogoDialog({ titulo, descripcion, campos, seccion, inicial, guardar, onClose, onSaved,
  children, deshabilitado = false, textoGuardar = "Guardar" }) {
  const [error, setError] = useState(null)
  const [erroresCampos, setErroresCampos] = useState({})
  const [enviando, setEnviando] = useState(false)

  async function enviar(event) {
    event.preventDefault()
    if (enviando || deshabilitado) return
    const form = new FormData(event.currentTarget)
    const camposFormulario = seccion ? [...campos, ...seccion.campos] : campos
    const datos = Object.fromEntries(camposFormulario.map(({ key, type, valorTexto }) => {
      const valor = form.get(key)
      return [key, type === "checkbox" ? form.has(key)
        : type === "number" || (type === "select" && !valorTexto) ? Number(valor) : String(valor ?? "").trim()]
    }))
    setError(null)
    setErroresCampos({})
    setEnviando(true)
    try {
      const result = await guardar(datos)
      onSaved(result)
    } catch (error) {
      setError(error)
    } finally {
      setEnviando(false)
    }
  }

  function renderCampo({ key, label, type, opciones, inicial: defecto, opcional, valorTexto: _valorTexto, ...restricciones }) {
    const id = `campo-${key}`
    const valor = inicial?.[key] ?? defecto
    const errorCampo = erroresCampos[key] ?? (error && getFieldError(error, key))
    const errorId = `${id}-error`
    const props = {
      ...restricciones,
      name: key, id, required: !opcional,
      "aria-invalid": Boolean(errorCampo),
      "aria-describedby": errorCampo ? errorId : undefined,
      onInvalid(event) {
        event.preventDefault()
        const mensaje = mensajeValidacion(event.currentTarget)
        setErroresCampos((previos) => ({ ...previos, [key]: mensaje }))
      },
      onChange(event) {
        restricciones.onChange?.(event)
        setErroresCampos((previos) => previos[key] ? { ...previos, [key]: undefined } : previos)
      },
    }
    const clase = "rounded-md border border-input bg-background px-3 py-2"
    if (type === "checkbox") return (
      <div key={key} className="flex items-center gap-2">
        <input type="checkbox" id={id} name={key} defaultChecked={Boolean(valor)} className="size-4 accent-primary" />
        <FieldLabel htmlFor={id}>{label}</FieldLabel>
      </div>
    )
    return (
      <Field key={key} data-invalid={Boolean(errorCampo)}>
        <FieldLabel htmlFor={id}>{label}{!opcional && !label.endsWith("*") && " *"}</FieldLabel>
        {type === "select" ? (
          <select {...props} className={clase} defaultValue={valor ?? ""}>
            <option value="">Seleccione una opción</option>
            {opciones.map(([id, nombre]) => <option key={id} value={id}>{nombre}</option>)}
          </select>
        ) : type === "textarea" ? (
          <textarea {...props} className={clase} rows={2} defaultValue={valor ?? ""} />
        ) : <Input {...props} type={type} defaultValue={valor ?? ""} />}
        {errorCampo && <FieldError id={errorId} errors={[{ message: errorCampo }]} />}
      </Field>
    )
  }

  return (
    <Dialog open onOpenChange={(open) => { if (!open && !enviando) onClose() }}>
      <DialogContent className="max-h-[90svh] overflow-y-auto sm:max-w-lg" showCloseButton={!enviando}>
        <DialogHeader>
          <DialogTitle>{titulo}</DialogTitle>
          <DialogDescription>{descripcion}</DialogDescription>
        </DialogHeader>
        <form onSubmit={enviar} className="grid gap-4">
          {campos.map(renderCampo)}
          {seccion && (
            <fieldset className="grid gap-3 rounded-md border px-3 pb-3 pt-2">
              <legend className="px-1 text-sm font-semibold">{seccion.titulo}</legend>
              {seccion.campos.map(renderCampo)}
            </fieldset>
          )}
          {children}
          {error && <p role="alert" className="text-sm text-destructive">{getErrorMessage(error)}</p>}
          <DialogFooter>
            <Button type="button" variant="outline" disabled={enviando} onClick={onClose}>Cancelar</Button>
            <Button type="submit" disabled={enviando || deshabilitado}>{enviando ? "Guardando…" : textoGuardar}</Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}
