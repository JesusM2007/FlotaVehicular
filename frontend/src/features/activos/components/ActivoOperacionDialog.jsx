import { useState } from "react"
import { useForm } from "react-hook-form"
import { toast } from "sonner"
import { Button } from "@/components/ui/button"
import {
  Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle,
} from "@/components/ui/dialog"
import { Field, FieldError, FieldLabel } from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { activoService } from "@/services/activoService"
import { applyServerErrors, getErrorMessage } from "@/utils/apiError"
import { formatKilometraje } from "@/utils/format"

const fechaLocal = new Intl.DateTimeFormat("sv-SE", {
  timeZone: "America/Costa_Rica", year: "numeric", month: "2-digit", day: "2-digit",
})

export default function ActivoOperacionDialog({ activo, accion, onClose, onSaved }) {
  const esLectura = accion === "lectura"
  const [hoy] = useState(() => fechaLocal.format(new Date()))
  const { register, handleSubmit, setError, formState: { errors, isSubmitting } } = useForm({
    defaultValues: { kilometrajeAcumulado: "", fechaLectura: hoy, observacion: "" },
  })
  const titulo = esLectura ? "Registrar kilometraje" : accion === "Dado de Baja" ? "Dar de baja" : "Poner fuera de servicio"

  async function guardar(datos) {
    try {
      if (esLectura) {
        await activoService.registrarLectura(activo.idActivo, {
          kilometrajeAcumulado: Number(datos.kilometrajeAcumulado), fechaLectura: datos.fechaLectura || null,
        })
      } else {
        await activoService.cambiarEstado(activo.idActivo, accion, datos.observacion.trim() || null)
      }
      toast.success(esLectura ? "Lectura registrada." : "Estado del vehículo actualizado.")
      onSaved()
    } catch (error) {
      if (!applyServerErrors(error, setError, ["kilometrajeAcumulado", "fechaLectura", "observacion"])) {
        setError("root", { message: getErrorMessage(error) })
      }
    }
  }

  return (
    <Dialog open onOpenChange={(open) => { if (!open && !isSubmitting) onClose() }}>
      <DialogContent showCloseButton={!isSubmitting}>
        <DialogHeader>
          <DialogTitle>{titulo}</DialogTitle>
          <DialogDescription>
            {esLectura
              ? `Última lectura de ${activo.codigo}: ${activo.lecturaActual == null ? "sin lecturas" : formatKilometraje(activo.lecturaActual)}.`
              : `El estado de ${activo.codigo} pasará a ${accion} y quedará registrado en el historial.`}
          </DialogDescription>
        </DialogHeader>
        <form noValidate onSubmit={handleSubmit(guardar)} className="grid gap-4">
          {esLectura ? (
            <>
              <Field data-invalid={Boolean(errors.kilometrajeAcumulado)}>
                <FieldLabel htmlFor="lectura-km">Kilometraje acumulado (km) *</FieldLabel>
                <Input id="lectura-km" type="number" required min={0} step="0.01"
                  aria-invalid={Boolean(errors.kilometrajeAcumulado)}
                  {...register("kilometrajeAcumulado", {
                    required: "Ingrese el kilometraje.",
                    pattern: { value: /^\d+(\.\d{1,2})?$/, message: "Use un valor positivo o cero con hasta dos decimales." },
                    validate: (valor) => Number.isFinite(Number(valor)) && Number(valor) <= Number.MAX_SAFE_INTEGER
                      || "El kilometraje está fuera del rango permitido.",
                  })} />
                {errors.kilometrajeAcumulado && <FieldError errors={[errors.kilometrajeAcumulado]} />}
              </Field>
              <Field data-invalid={Boolean(errors.fechaLectura)}>
                <FieldLabel htmlFor="lectura-fecha">Fecha de lectura</FieldLabel>
                <Input id="lectura-fecha" type="date" max={hoy} aria-invalid={Boolean(errors.fechaLectura)}
                  {...register("fechaLectura", { validate: (valor) => !valor || valor <= hoy || "La fecha no puede ser futura." })} />
                {errors.fechaLectura && <FieldError errors={[errors.fechaLectura]} />}
              </Field>
            </>
          ) : (
            <Field data-invalid={Boolean(errors.observacion)}>
              <FieldLabel htmlFor="estado-observacion">Observación (opcional)</FieldLabel>
              <textarea id="estado-observacion" rows={3} maxLength={1000} aria-invalid={Boolean(errors.observacion)}
                {...register("observacion")} className="rounded-md border border-input bg-background px-3 py-2" />
              {errors.observacion && <FieldError errors={[errors.observacion]} />}
            </Field>
          )}
          {errors.root && <p role="alert" className="text-sm text-destructive">{errors.root.message}</p>}
          <DialogFooter>
            <Button type="button" variant="outline" disabled={isSubmitting} onClick={onClose}>Cancelar</Button>
            <Button type="submit" variant={esLectura ? "default" : "destructive"} disabled={isSubmitting}>
              {isSubmitting ? "Guardando…" : esLectura ? "Registrar lectura" : "Confirmar cambio"}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}
