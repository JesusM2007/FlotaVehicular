import { useEffect, useRef, useState } from "react"
import { useForm } from "react-hook-form"
import { zodResolver } from "@hookform/resolvers/zod"
import { toast } from "sonner"
import { Button } from "@/components/ui/button"
import {
  Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle,
} from "@/components/ui/dialog"
import { Field, FieldError, FieldLabel } from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { activoSchema, combustibles, criticidades, valoresActivo } from "@/schemas/activoSchema"
import { activoService } from "@/services/activoService"
import { applyServerErrors, getErrorMessage } from "@/utils/apiError"
import { resolveImageUrl } from "@/utils/format"

const datosGenerales = [
  { name: "codigo", label: "Código" }, { name: "nombre", label: "Nombre" },
  { name: "idCategoriaActivo", label: "Categoría" }, { name: "fechaAdquisicion", label: "Fecha de adquisición", type: "date" },
  { name: "costoReferencia", label: "Costo de referencia", type: "number", min: 0, step: "0.01" },
  { name: "ubicacion", label: "Ubicación" }, { name: "descripcion", label: "Descripción", multiline: true },
]
const datosVehiculo = [
  { name: "marca", label: "Marca" }, { name: "modelo", label: "Modelo" },
  { name: "placa", label: "Placa" }, { name: "vin", label: "VIN" },
  { name: "anio", label: "Año", type: "number", min: 1950, step: 1 },
  { name: "tipoCombustible", label: "Combustible" }, { name: "criticidad", label: "Criticidad" },
  { name: "kilometrajeUltimoPreventivo", label: "Kilometraje del último preventivo", type: "number", min: 0, step: "0.01" },
  { name: "intervaloMantenimientoKilometros", label: "Intervalo preventivo (km)", type: "number", min: 0.01, step: "0.01" },
]

export default function ActivoFormDialog({ activo, categorias, onClose, onSaved }) {
  const [seleccion, setSeleccion] = useState(null)
  const inputImagen = useRef(null)
  const { register, handleSubmit, setError, clearErrors, formState: { errors, isSubmitting } } = useForm({
    resolver: zodResolver(activoSchema),
    defaultValues: valoresActivo(activo),
  })
  const opciones = {
    idCategoriaActivo: categorias.map((categoria) => [categoria.idCategoriaActivo, categoria.nombre]),
    tipoCombustible: combustibles.map((valor) => [valor, valor]),
    criticidad: criticidades.map((valor) => [valor, valor === "Critica" ? "Crítica" : valor]),
  }
  const vistaPrevia = seleccion?.url
  const imagen = vistaPrevia ?? resolveImageUrl(activo?.imagenUrl)

  useEffect(() => {
    if (vistaPrevia) return () => URL.revokeObjectURL(vistaPrevia)
  }, [vistaPrevia])

  function elegirImagen(event) {
    const file = event.target.files[0]
    clearErrors("imagen")
    if (file && (!/\.(jpe?g|png|webp)$/i.test(file.name) || file.size > 2 * 1024 * 1024 || file.size === 0)) {
      event.target.value = ""
      setSeleccion(null)
      setError("imagen", { message: "Seleccione una imagen JPG, PNG o WEBP de hasta 2 MB." })
      return
    }
    setSeleccion(file ? { file, url: URL.createObjectURL(file) } : null)
  }

  async function guardar(datos) {
    let guardado
    try {
      guardado = await activoService.save(activo?.idActivo, datos)
    } catch (error) {
      if (error.data?.codigo === "CODIGO_DUPLICADO") {
        setError("codigo", { message: getErrorMessage(error) })
      } else if (!applyServerErrors(error, setError, Object.keys(activoSchema.shape))) {
        setError("root", { message: getErrorMessage(error) })
      }
      return
    }
    if (seleccion) {
      try {
        await activoService.uploadImage(guardado.idActivo, seleccion.file)
      } catch (error) {
        toast.warning(`El vehículo se guardó. La imagen quedó pendiente: ${getErrorMessage(error)}`)
        onSaved(guardado)
        return
      }
    }
    toast.success(activo ? "Vehículo actualizado." : "Vehículo registrado.")
    onSaved(guardado)
  }

  function campo({ name, label, type, min, step, multiline }) {
    const id = `activo-${name}`
    const props = { id, required: true, ...register(name), "aria-invalid": Boolean(errors[name]) }
    const inputClass = "rounded-md border border-input bg-background px-3 py-2 text-sm"
    return (
      <Field key={name} data-invalid={Boolean(errors[name])} className={multiline ? "sm:col-span-2" : undefined}>
        <FieldLabel htmlFor={id}>{label} *</FieldLabel>
        {opciones[name] ? (
          <select {...props} className={inputClass}>
            <option value="">Seleccione una opción</option>
            {opciones[name].map(([valor, texto]) => <option key={valor} value={valor}>{texto}</option>)}
          </select>
        ) : multiline ? (
          <textarea {...props} rows={2} className={inputClass} />
        ) : (
          <Input {...props} type={type} min={min} step={step} />
        )}
        {errors[name] && <FieldError errors={[errors[name]]} />}
      </Field>
    )
  }

  return (
    <Dialog open onOpenChange={(open) => { if (!open && !isSubmitting) onClose() }}>
      <DialogContent showCloseButton={!isSubmitting} className="max-h-[90svh] overflow-y-auto sm:max-w-2xl">
        <DialogHeader>
          <DialogTitle>{activo ? "Editar vehículo" : "Nuevo vehículo"}</DialogTitle>
          <DialogDescription>Registre los datos de identificación y mantenimiento del vehículo.</DialogDescription>
        </DialogHeader>
        <form noValidate onSubmit={handleSubmit(guardar)} className="grid gap-5">
          <fieldset className="grid gap-3 sm:grid-cols-2">
            <legend className="mb-3 font-semibold">Datos generales</legend>
            {datosGenerales.map(campo)}
          </fieldset>
          <fieldset className="grid gap-3 sm:grid-cols-2">
            <legend className="mb-3 font-semibold">Datos vehiculares</legend>
            {datosVehiculo.map(campo)}
          </fieldset>
          <Field>
            <FieldLabel htmlFor="activo-imagen">Imagen</FieldLabel>
            {imagen && <img src={imagen} alt="Vista previa del vehículo" className="size-28 rounded-md border object-cover" />}
            <Input ref={inputImagen} id="activo-imagen" type="file" accept=".jpg,.jpeg,.png,.webp" onChange={elegirImagen} />
            {errors.imagen && <FieldError errors={[errors.imagen]} />}
            {(seleccion || errors.imagen) && <Button type="button" variant="outline" className="w-fit"
              disabled={isSubmitting} onClick={() => {
                inputImagen.current.value = ""
                setSeleccion(null)
                clearErrors("imagen")
              }}>Quitar selección</Button>}
          </Field>
          {errors.root && <p role="alert" className="text-sm text-destructive">{errors.root.message}</p>}
          <DialogFooter>
            <Button type="button" variant="outline" disabled={isSubmitting} onClick={onClose}>Cancelar</Button>
            <Button type="submit" disabled={isSubmitting || Boolean(errors.imagen)}>
              {isSubmitting ? "Guardando…" : activo ? "Guardar cambios" : "Registrar vehículo"}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}
