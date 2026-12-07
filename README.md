# Mascotas Costa Rica

Solución de referencia para el Caso práctico #2 de Programación Avanzada (SC-701).

## Arquitectura

La solución sigue la organización del proyecto trabajado en clase:

- `MascotasCostaRica.Domain`: entidades del dominio.
- `MascotasCostaRica.Infrastructure`: `ApplicationDbContext`, Entity Framework Core y repositorios.
- `MascotasCostaRica.Application`: DTOs, AutoMapper y servicios de aplicación.
- `MascotasCostaRica`: aplicación web MVC.
- `MascotasCostaRica.API`: API REST con controladores.

MVC y API comparten servicios, repositorios y base de datos. No se implementa autenticación ni roles, tal como indica el enunciado.

## Requisitos previos

- Visual Studio 2026 o compatible con .NET 10.
- .NET SDK 10.
- SQL Server o SQL Server LocalDB.
- Carga de paquetes NuGet desde Internet.

## Configurar la conexión

Editar `appsettings.json` tanto en MVC como en API. El valor incluido usa SQL Server LocalDB:

`Server=(localdb)\MSSQLLocalDB;Database=MascotasCostaRica;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`

Si se utiliza una instancia normal de SQL Server, sustituir `Server` por el nombre de la instancia y ajustar la autenticación.

Ambos proyectos deben apuntar a la misma base de datos.

## Crear la base de datos con migraciones

Abrir la Consola del Administrador de paquetes en Visual Studio y ejecutar:

```powershell
Add-Migration CrearModeloInicial -Project MascotasCostaRica.Infrastructure -StartupProject MascotasCostaRica
Update-Database -Project MascotasCostaRica.Infrastructure -StartupProject MascotasCostaRica
```

Si se usa la CLI desde la carpeta de la solución:

```bash
dotnet ef migrations add CrearModeloInicial --project MascotasCostaRica.Infrastructure --startup-project MascotasCostaRica
dotnet ef database update --project MascotasCostaRica.Infrastructure --startup-project MascotasCostaRica
```

Si `dotnet ef` no está instalado, instalar la herramienta:

```bash
dotnet tool install --global dotnet-ef
```

## Ejecutar

1. Restaurar paquetes NuGet.
2. Configurar la cadena de conexión.
3. Crear la base de datos mediante las migraciones.
4. Establecer `MascotasCostaRica` como proyecto de inicio y ejecutar MVC.
5. Ejecutar `MascotasCostaRica.API` por separado para probar la API.

Puertos configurados:
- MVC: `https://localhost:7191`
- API: `https://localhost:7291`
- Scalar API: `https://localhost:7291/scalar/v1`

En Visual Studio se pueden seleccionar ambos proyectos para inicio múltiple.

## Endpoints API

### Dueños
- `GET /api/duenos`
- `GET /api/duenos/{id}`
- `POST /api/duenos`
- `PUT /api/duenos/{id}`
- `DELETE /api/duenos/{id}`

Ejemplo POST:
```json
{
  "nombre": "Carlos Vargas",
  "telefono": "88881234"
}
```

### Mascotas
- `GET /api/mascotas`
- `GET /api/mascotas/{id}`
- `GET /api/mascotas/dueno/{duenoId}`
- `POST /api/mascotas`
- `PUT /api/mascotas/{id}`
- `DELETE /api/mascotas/{id}`

Ejemplo POST:
```json
{
  "nombre": "Max",
  "especie": "Perro",
  "edad": 4,
  "duenoId": 1
}
```

### Citas
- `GET /api/citas`
- `GET /api/citas/futuras`
- `GET /api/citas/mascota/{mascotaId}`
- `POST /api/citas`

Ejemplo POST:
```json
{
  "mascotaId": 1,
  "fechaHora": "2026-12-10T09:00:00",
  "motivo": "Consulta general"
}
```

## Reglas importantes implementadas

- Teléfono de dueño: exactamente ocho dígitos.
- Edad de mascota: cero o mayor (sin límite máximo definido por el enunciado).
- Mascota asociada a un dueño existente.
- Dueño no se edita ni elimina si tiene mascotas, siguiendo la condición del enunciado.
- Cita asociada a una mascota existente.
- Citas futuras ordenadas ascendentemente.
- Historial de citas por mascota.
- Índice único compuesto por `MascotaId` y `FechaHora` para impedir duplicados incluso ante solicitudes simultáneas.

La eliminación de una mascota elimina en cascada sus citas. Esta es una decisión de integridad referencial para permitir la operación de eliminación solicitada; debe tenerse presente que también elimina su historial.

## Notas de implementación

- La edad se maneja en años enteros porque el enunciado no define meses.
- Se permite registrar citas pasadas porque el documento no lo prohíbe expresamente.
- No se implementan diagnósticos, medicamentos, facturación, roles ni autenticación porque no son parte del alcance.
- Los formularios MVC utilizan validación del lado servidor y Data Annotations; las mismas reglas se aplican a la API.
- El código se preparó siguiendo el estilo del proyecto de clase (capas, Repository genérico, servicios, DTOs, AutoMapper, DI y operaciones asíncronas).

## Verificación pendiente en el equipo de desarrollo

Este entorno de preparación no tiene instalado el SDK de .NET, por lo que no fue posible ejecutar `dotnet restore`, compilar ni probar la solución aquí. Es necesario hacer esa comprobación en Visual Studio con .NET 10 antes de entregar. Revisar también la versión de los paquetes disponibles en el entorno del curso.
