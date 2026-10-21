# Repuestos y Proveedores: Avance 1

Fuentes: sección 7.4 del Enunciado Proyecto ISW-621 (página impresa 10, página 11 del PDF), alcance del Avance 1 en la sección 3 (página impresa 5) y parte 7 de las instrucciones del video. Se implementan las acciones expresas, el CRUD general y una comparación por dos criterios. El consumo de repuestos, descuento automático de stock, compras y transiciones de órdenes pertenecen al proceso del Avance 2.

## Operaciones nuevas

Se conservan los GET anteriores y se agregan:

| Método y ruta | Resultado |
|---|---|
| `POST /api/Repuesto` | Registra repuesto; devuelve 201 y Location al detalle. |
| `PUT /api/Repuesto/{idRepuesto}` | Actualiza datos y stock, conservando proveedores y referencias de órdenes. |
| `DELETE /api/Repuesto/{idRepuesto}` | Elimina repuesto y vínculos comerciales; bloquea con 409 si tiene usos o pendientes en órdenes. Conserva proveedores. |
| `POST /api/Proveedor` | Registra proveedor; devuelve 201 y Location al detalle. |
| `PUT /api/Proveedor/{idProveedor}` | Actualiza datos y condiciones generales, conservando precios y plazos de cada repuesto. |
| `DELETE /api/Proveedor/{idProveedor}` | Elimina proveedor y vínculos comerciales, conservando los repuestos. |
| `POST /api/Repuesto/{idRepuesto}/proveedores` | Asocia proveedor existente con precio ofrecido, plazo y descripción; devuelve 201 con el detalle del repuesto y Location. |
| `PUT /api/Repuesto/{idRepuesto}/proveedores/{idProveedor}` | Reemplaza las condiciones de ese vínculo; no crea uno ausente ni modifica otros repuestos. |
| `GET /api/Repuesto/stock-bajo` | Filtra `StockActual < StockMinimo`. Igual al mínimo no es stock bajo. |
| `GET /api/Repuesto/{idRepuesto}/proveedores/comparacion` | Ordena ofertas por precio y plazo, devolviendo posición y puntaje. |

Inventario de la API después de este módulo: 130 GET y 24 escrituras, 154 acciones HTTP. Repuesto tiene 9 GET y 5 escrituras; Proveedor, 6 GET y 3 escrituras.

## Entradas para Scalar

Registrar o actualizar repuesto (`RepuestoGuardarDto`):

```json
{
  "codigo": "REP-013",
  "nombre": "Rodamiento industrial",
  "descripcion": "Rodamiento para equipo de producción",
  "unidadMedida": "Unidad",
  "stockActual": 2,
  "stockMinimo": 5
}
```

Registrar o actualizar proveedor (`ProveedorGuardarDto`):

```json
{
  "nombre": "Suministros Industriales",
  "contacto": "Departamento de ventas",
  "telefono": "2298-7700",
  "correo": "ventas@example.com",
  "direccion": "Zona industrial",
  "condicionesGenerales": "Crédito a 30 días"
}
```

Asociar proveedor; sustituir el ID por uno existente (`RepuestoProveedorCreateDto`):

```json
{
  "idProveedor": 1,
  "precioOfrecido": 100,
  "tiempoEntregaDias": 10,
  "descripcion": "Oferta particular para este repuesto"
}
```

Para actualizar condiciones se usa el mismo cuerpo sin `idProveedor`: ambos identificadores están en la ruta. Los DTO no permiten cambiar identificadores ni enviar grafos de relaciones durante un PUT de los catálogos.

## Validaciones y relaciones

- Stocks, precio y plazo deben enviarse explícitamente; se admite cero. Ausencia, null o valores negativos responden 400 con errores por campo. Los decimales respetan el límite de precisión de las columnas.
- Se validan textos obligatorios, longitudes, teléfono y correo; se recortan espacios antes de persistir.
- El código del repuesto es único: duplicado en alta o perteneciente a otro repuesto en actualización devuelve 409. La base existente ya tiene el índice único.
- Asociar dos veces la misma pareja repuesto-proveedor devuelve 409; la tabla puente conserva su clave compuesta.
- Repuesto, proveedor o asociación ausente devuelve 404 en la operación correspondiente. Los filtros sin coincidencias responden 200 con `data: []`.
- Un repuesto que aparezca en DetalleRepuestoOrden o RepuestoPendienteOrden no se elimina: responde 409 para conservar referencias operativas e históricas.
- Los borrados retiran solamente los vínculos del padre eliminado dentro del mismo `SaveChangesAsync`. Se mantienen las FK Restrict y migraciones existentes.
- Las validaciones de entrada también se ejecutan en Application para llamadas que no pasan por MVC. Protegen las escrituras de la API implementadas en este avance; no se añade una restricción CHECK para escrituras directas fuera de la aplicación.

`Proveedor.CondicionesGenerales` describe al proveedor. `RepuestoProveedor.PrecioOfrecido`, `TiempoEntregaDias` y `Descripcion` describen una oferta para un repuesto concreto. Editar uno no altera el otro; un proveedor puede tener precios y plazos distintos para diferentes repuestos.

## Comparación por dos criterios

Se prioriza el costo sin ignorar el plazo: 60 % precio y 40 % tiempo de entrega. Es una decisión del equipo para el contexto industrial, no un porcentaje impuesto por el enunciado.

Cada criterio se normaliza con `(valor - mínimo) / (máximo - mínimo)` entre las ofertas del repuesto. Si todas tienen el mismo valor, el criterio aporta cero a todas. La penalización es `60 × precioNormalizado + 40 × plazoNormalizado`, redondeada a dos decimales; menor es mejor. Se desempata por precio, plazo e ID de proveedor. El puntaje es relativo a las ofertas del repuesto y no debe compararse entre repuestos diferentes.

Ejemplo comprobado: ofertas precio/plazo `(100, 10)`, `(200, 2)` y `(150, 5)` obtienen penalizaciones `40`, `60` y `45`. El orden es primera, tercera, segunda. Precio o plazo cero y ofertas idénticas son válidos y no provocan división entre cero. El endpoint compara; no realiza compras ni modifica órdenes.

## Recorrido de demostración

1. Registrar proveedor y repuesto; consultar los Location devueltos.
2. Actualizar ambos y consultar sus cambios.
3. Asociar varios proveedores con distintas ofertas; consultar el detalle con las relaciones resueltas.
4. Repetir asociación para 409; usar referencias ausentes para 404 y stock/precio/plazo inválidos para 400.
5. Actualizar precio/plazo de un vínculo; consultar y comprobar que los otros vínculos y las condiciones generales no cambian.
6. Consultar stock bajo; probar stock igual al mínimo y actualizarlo para que el filtro cambie.
7. Mostrar comparación y explicar sus dos criterios y pesos.
8. Borrar entidades de prueba y verificar qué se conserva. Un repuesto con usos o pendientes en órdenes debe responder 409.

## Verificación

Tras integrar los cambios remotos, las entradas HTTP usan `RepuestoCreateDto`, `RepuestoUpdateDto`, `ProveedorCreateDto` y `ProveedorUpdateDto`. Heredan sus validaciones de los contratos `GuardarDto` correspondientes, usados por Application. Las asociaciones mantienen precio y plazo obligatorios; omitirlos no equivale a enviar cero.

Las listas y el detalle de repuestos también incluyen `CantidadFaltante` (máximo entre cero y stock mínimo menos stock actual) y `CantidadProveedores` (conteo agrupado en SQL). El detalle de proveedor incluye sus repuestos con código, nombre y condiciones particulares. Editar un proveedor conserva esas asociaciones.

```powershell
dotnet run --project tests/ApiBehaviorChecks/ApiBehaviorChecks.csproj --no-restore
```

La prueba inicial del módulo falló con 405 al intentar POST de Repuesto. Tras integrar las dos ramas, el host HTTP ejecuta 1.992 comprobaciones: rutas, validaciones, Location y lectura posterior, relaciones, stock límite, conteos, detalles inversos, comparación con valores esperados independientes, empates, ceros y conservación de datos al borrar. Utiliza controladores, servicios, Mapster y middleware reales con repositorios simulados. No acredita SQL Server real ni el arranque con migraciones/seeders; debe ensayarse antes de grabar.
