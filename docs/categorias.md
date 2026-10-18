# Categorías de vehículos

El módulo expone `/api/categorias`. Cada categoría tiene un nombre único, descripción opcional e intervalos de kilometraje y días mayores a cero. Los identificadores los genera SQL Server.

## Preparar la base de datos

Configurar `ConnectionStrings:DefaultConnection` en el entorno local y aplicar las migraciones:

```powershell
dotnet ef database update --project FlotaVehicular.Infrastructure --startup-project FlotaVehicular.API
```

La migración `GenerarIdsCategorias` agrega una secuencia y un valor predeterminado. La secuencia continúa después del mayor identificador existente; conserva las categorías y sus relaciones. Se usa una secuencia porque permite generar IDs sin reconstruir la columna ni sus claves foráneas. No se deben asignar nuevos IDs manualmente después de esta migración.

## Operaciones en Scalar

Ejecutar la API en Development y abrir `/scalar/v1`.

| Método y ruta | Resultado |
| --- | --- |
| `GET /api/categorias` | 200, listado con cantidad de vehículos calculada en SQL. |
| `GET /api/categorias/{id}` | 200, detalle con vehículos; 404 si no existe. |
| `POST /api/categorias` | 201 y encabezado Location; 400 por datos inválidos; 409 por nombre repetido. |
| `PUT /api/categorias/{id}` | 200 con datos actualizados; 400, 404 o 409 según corresponda. |
| `DELETE /api/categorias/{id}` | 204 sin cuerpo; 404 si no existe; 409 si tiene vehículos asociados, incluso inactivos. |

Ejemplo de creación o actualización:

```json
{
  "nombre": "Buses de pasajeros",
  "descripcion": "Transporte colectivo",
  "intervaloKm": 10000,
  "intervaloDias": 90
}
```

Los DTOs rechazan propiedades ajenas al contrato, como `idCategoria` o `vehiculos`. El nombre se guarda sin espacios en los extremos y se comprueba su unicidad sin distinguir mayúsculas. El resumen de cada vehículo presenta id, código, estado y un nombre visible formado por marca, modelo y placa, usando los atributos actuales del vehículo.

Los errores mantienen `code`, `message`, `timestamp`, `traceId` y, cuando corresponda, `errors` por campo. El `traceId` permite localizar el fallo en los logs. Las restricciones de SQL Server también protegen frente a conflictos entre solicitudes concurrentes.

## Comprobaciones reproducibles

```powershell
dotnet run --project tests/FlotaVehicular.ApiChecks
dotnet run --project tests/FlotaVehicular.ApiChecks -- --sql
```

La primera ejecución usa HTTP real y un repositorio de prueba en memoria: valida respuestas, reglas, relaciones, documentación OpenAPI y correlación de logs. No sustituye la comprobación de SQL Server.

La segunda requiere la instancia local `MSSQLLocalDB`. Crea una base temporal con nombre aleatorio, aplica la migración inicial, inserta datos existentes, aplica la nueva migración y prueba las consultas y escrituras reales. También comprueba la reversión de la migración. Elimina únicamente esa base temporal al terminar; no lee ni modifica la conexión configurada para la aplicación.

Estas comprobaciones no insertan datos de prueba en la API de producción ni implementan los seeders exigidos para el avance.
