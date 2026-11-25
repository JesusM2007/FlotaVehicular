import { useState } from "react"
import {
  AlertDialog, AlertDialogAction, AlertDialogCancel, AlertDialogContent, AlertDialogDescription,
  AlertDialogFooter, AlertDialogHeader, AlertDialogTitle,
} from "@/components/ui/alert-dialog"
import { getErrorMessage } from "@/utils/apiError"

export default function CatalogoConfirmar({ titulo, descripcion, accion, onClose, onSaved }) {
  const [ocupado, setOcupado] = useState(false)
  const [error, setError] = useState(null)

  async function confirmar(event) {
    event.preventDefault()
    setOcupado(true)
    setError(null)
    try {
      await accion()
      onSaved()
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
          <AlertDialogAction variant="destructive" disabled={ocupado} onClick={confirmar}>
            {ocupado ? "Eliminando…" : "Confirmar"}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  )
}
