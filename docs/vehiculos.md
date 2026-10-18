# Vehículos

El módulo usa `/api/vehiculos` y DTOs propios. La ruta anterior `/api/Vehiculo` se reemplaza por esta ruta plural. El cliente ya no envía entidades completas ni decide el identificador, estado, imagen, baja lógica o versión de concurrencia.

## Migración

```powershell
dotnet ef database update --project FlotaVehicular.Infrastructure --startup-project FlotaVehicular.API
```

`CompletarVehiculos` agrega el nombre y una versión de concurrencia (`rowversion`). Para los vehículos anteriores, el nombre inicial se obtiene de marca, modelo y placa. Una secuencia genera los IDs nuevos a partir del mayor existente, sin recrear la tabla ni perder relaciones. No se deben insertar IDs manualmente después de la migración. La reversión conserva los vehículos pero elimina las nuevas columnas.

## Operaciones

| Método y ruta | Comportamiento |
| --- | --- |
| `GET /api/vehiculos?idCategoria=1&estado=Operativo` | Filtros opcionales combinables. Incluye antigüedad en años completos, nombre de categoría y cantidad de órdenes calculada en SQL. Las bajas siguen disponibles para consulta. |
| `GET /api/vehiculos/{id}` | Todos los campos, URL de imagen, categoría con intervalos y resumen de órdenes. |
| `POST /api/vehiculos` | 201 con Location. Estado inicial Operativo, Activo verdadero e ID generado por SQL. |
| `PUT /api/vehiculos/{id}` | Actualiza datos generales; conserva estado, imagen y órdenes. No permite disminuir kilometraje ni editar bajas. |
| `DELETE /api/vehiculos/{id}` | 204. Baja lógica (`Activo=false`, `Estado=Dado de Baja`), solo si no existe ninguna orden asociada. |
| `PATCH /api/vehiculos/{id}/estado` | Permite Fuera de Servicio o Dado de Baja si no hay órdenes abiertas. Cerrada, Cancelada y Rechazada se consideran estados finales. |
| `POST /api/vehiculos/{id}/imagen` | Multipart con campo `Archivo`. Carga o reemplaza una imagen. |

Las validaciones responden 400, los recursos inexistentes 404 y los conflictos 409. El límite de tamaño total de la solicitud es de 6 MB; puede responder 413. Cada endpoint aparece documentado en Scalar. Los logs incluyen el identificador y traceId de las operaciones de escritura.

Ejemplo de creación o edición (ajustar la categoría a una existente):

```json
{
  "codigo": "BUS-001",
  "nombre": "Bus de transporte de personal",
  "placa": "BUS001",
  "marca": "Mercedes-Benz",
  "modelo": "Sprinter",
  "anio": 2024,
  "idCategoria": 1,
  "kilometrajeActual": 10000,
  "ultimoKilometrajeMantenimiento": 5000,
  "criticidad": "Alta",
  "descripcion": "Ruta de personal",
  "fechaAdquisicion": "2024-01-01",
  "valorReferencia": 25000000.50
}
```

El código utiliza un prefijo de 2–5 letras y un consecutivo de 3–8 dígitos, separados por guion. Por ejemplo, BUS-001 o VEH-0001. Código y placa se normalizan a mayúsculas y son únicos, incluso en vehículos dados de baja. La criticidad admite Baja, Media, Alta o Crítica. Los importes admiten hasta dos decimales; la fecha de adquisición no puede ser futura y el último kilometraje de mantenimiento no puede superar el actual.

Un cambio administrativo usa, por ejemplo, `{"estado":"Fuera de Servicio"}`. El avance 1 no ofrece transición manual a Operativo ni En Mantenimiento: esas transiciones automáticas corresponden al proceso del avance 2. Una baja lógica mediante DELETE se bloquea incluso con órdenes cerradas; el cambio administrativo a Dado de Baja solo exige que no existan órdenes abiertas.

## Imágenes

Se permiten PNG y JPEG, hasta 5 MB por archivo. Se comprueban extensión, tamaño real y firmas de formato; no se confía en el tipo MIME enviado por el cliente. Esto no constituye una decodificación completa ni una conversión de la imagen. Se guarda con nombre aleatorio en `FlotaVehicular.API/App_Data/vehiculos`, fuera del control de versiones, y se publica bajo `/imagenes/vehiculos/`.

Al reemplazar una imagen, primero se guarda la nueva, después su referencia en SQL y finalmente se elimina la anterior. Si la escritura en SQL falla, se intenta eliminar la imagen nueva. Un fallo de limpieza se registra como Warning. Las imágenes permanecen disponibles al dar de baja un vehículo, para conservar su consulta histórica.

## Pruebas

```powershell
dotnet run --project tests/FlotaVehicular.ApiChecks -- --vehiculos
```

Requiere SQL Server LocalDB (`MSSQLLocalDB`). Usa HTTP real, una base con nombre aleatorio y una carpeta temporal de imágenes. Comprueba validaciones, duplicados, filtros, relaciones, bajas, cambios de estado, imágenes, concurrencia y OpenAPI. Al terminar elimina solamente sus propios archivos y base de pruebas; no usa la conexión de la aplicación.

Los seeders del avance y el flujo completo de mantenimiento siguen siendo tareas separadas.
