import { useId, useState } from "react"
import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"

export default function FiltroPeriodo({ fechaDesde, fechaHasta, onAplicar, nota }) {
  const id = useId()
  const [error, setError] = useState("")

  function enviar(event) {
    event.preventDefault()
    const datos = new FormData(event.currentTarget)
    const desde = datos.get("desde")
    const hasta = datos.get("hasta")
    if (desde && hasta && desde > hasta) {
      setError("La fecha final no puede ser anterior a la inicial.")
      return
    }
    setError("")
    onAplicar(desde, hasta)
  }

  return <form onSubmit={enviar} className="grid gap-2 rounded-lg border bg-card p-3">
    <div className="flex flex-wrap items-end gap-3">
      <div className="grid gap-1 text-sm">
        <label htmlFor={`${id}-desde`}>Fecha inicial</label>
        <Input id={`${id}-desde`} name="desde" type="date" defaultValue={fechaDesde} />
      </div>
      <div className="grid gap-1 text-sm">
        <label htmlFor={`${id}-hasta`}>Fecha final</label>
        <Input id={`${id}-hasta`} name="hasta" type="date" defaultValue={fechaHasta}
          aria-invalid={Boolean(error)} aria-describedby={error ? `${id}-error-fecha` : undefined} />
      </div>
      <Button type="submit">Aplicar período</Button>
      <Button type="button" variant="outline" onClick={(event) => {
        event.currentTarget.form.reset()
        setError("")
        onAplicar("", "")
      }}>Limpiar</Button>
    </div>
    {error && <p id={`${id}-error-fecha`} role="alert" className="text-sm text-destructive">{error}</p>}
    {nota && <p className="text-sm text-muted-foreground">{nota}</p>}
  </form>
}
