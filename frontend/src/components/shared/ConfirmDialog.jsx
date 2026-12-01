import { useState } from "react"
import {
  AlertDialog, AlertDialogAction, AlertDialogCancel, AlertDialogContent, AlertDialogDescription,
  AlertDialogFooter, AlertDialogHeader, AlertDialogTitle,
} from "@/components/ui/alert-dialog"
import { getErrorMessage } from "@/utils/apiError"

export default function ConfirmDialog({
  titulo, descripcion, accion, onClose, onSaved, texto = "Confirmar", peligro = true,
}) {
  const [ocupado, setOcupado] = useState(false)
  const [error, setError] = useState(null)

  async function confirmar(event) {
    event.preventDefault()
    setOcupado(true)
    setError(null)
    try {
      const resultado = await accion()
      onSaved(resultado)
    } catch (error) {
      setError(getErrorMessage(error))
    } finally {
      setOcupado(false)
    }
  }

  return (
    <AlertDialog open onOpenChange={(open) => { if (!open && !ocupado) onClose() }}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>{titulo}</AlertDialogTitle>
          <AlertDialogDescription>{descripcion}</AlertDialogDescription>
        </AlertDialogHeader>
        {error && <p role="alert" className="text-sm text-destructive">{error}</p>}
        <AlertDialogFooter>
          <AlertDialogCancel disabled={ocupado}>Cancelar</AlertDialogCancel>
          <AlertDialogAction variant={peligro ? "destructive" : "default"} disabled={ocupado} onClick={confirmar}>
            {ocupado ? "Guardando…" : texto}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  )
}
