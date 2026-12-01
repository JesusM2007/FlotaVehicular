import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import { formatDate } from "@/utils/format"

export default function UsuariosTabla({ usuarios, esCuentaActual, onEditar, onCambiarEstado }) {
  return (
    <div className="rounded-lg border bg-card">
      <Table>
        <TableHeader>
          <TableRow>
            <TableHead>Nombre completo</TableHead><TableHead>Usuario</TableHead><TableHead>Rol</TableHead>
            <TableHead>Estado</TableHead><TableHead>Último acceso</TableHead><TableHead>Acciones</TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          {usuarios.map((usuario) => (
            <TableRow key={usuario.idUsuario}>
              <TableCell className="font-medium">{usuario.nombreCompleto}</TableCell>
              <TableCell>{usuario.login}</TableCell>
              <TableCell>{usuario.rol}</TableCell>
              <TableCell><Badge variant={usuario.activo ? "secondary" : "outline"}>{usuario.activo ? "Activo" : "Inactivo"}</Badge></TableCell>
              <TableCell>{formatDate(usuario.fechaUltimoAcceso)}</TableCell>
              <TableCell>
                <div className="flex flex-wrap gap-2">
                  <Button variant="outline" size="sm" onClick={() => onEditar(usuario)}>Editar</Button>
                  {!esCuentaActual(usuario) && (
                    <Button variant="outline" size="sm" onClick={() => onCambiarEstado(usuario)}>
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
  )
}
