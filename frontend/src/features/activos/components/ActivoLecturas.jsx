import { useState } from "react"
import EstadoError from "@/components/shared/EstadoError"
import EstadoVacio from "@/components/shared/EstadoVacio"
import Paginacion from "@/components/shared/Paginacion"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import { useConsulta } from "@/hooks/useConsulta"
import { activoService } from "@/services/activoService"
import Cargando from "@/components/shared/Cargando"
import { formatDate, formatKilometraje } from "@/utils/format"

export default function ActivoLecturas({ id }) {
  const [pagina, setPagina] = useState(1)
  const [revision, setRevision] = useState(0)
  const { result, error, loading } = useConsulta(activoService.lecturas, { id, pageNumber: pagina, pageSize: 10 }, revision)
  const lecturas = result?.data ?? []

  return <Card>
    <CardHeader><CardTitle>Lecturas de kilometraje</CardTitle></CardHeader>
    <CardContent className="grid gap-4">
      {loading && <Cargando>Cargando lecturas…</Cargando>}
      {error && <EstadoError error={error} onRetry={() => setRevision((n) => n + 1)} />}
      {result && lecturas.length === 0 && <EstadoVacio mensaje="No hay lecturas de kilometraje registradas." />}
      {lecturas.length > 0 && <Table>
        <TableHeader><TableRow><TableHead>Fecha de lectura</TableHead><TableHead>Kilometraje</TableHead></TableRow></TableHeader>
        <TableBody>{lecturas.map((item) => (
          <TableRow key={item.idLecturaUsoActivo}>
            <TableCell>{formatDate(`${item.fechaLectura}T00:00:00`)}</TableCell>
            <TableCell>{formatKilometraje(item.kilometrajeAcumulado)}</TableCell>
          </TableRow>
        ))}</TableBody>
      </Table>}
      {result && <Paginacion page={pagina} totalPages={result.totalPages} totalCount={result.totalRecords} onPageChange={setPagina} />}
    </CardContent>
  </Card>
}
