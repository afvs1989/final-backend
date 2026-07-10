# Sistema de Gestión de Alquiler de Bicicletas

Aplicación full‑stack para administrar **bicicletas, clientes, alquileres y estaciones**.

- **Backend:** .NET 10 Web API con **arquitectura hexagonal** (Puertos y Adaptadores).
- **Frontend:** Angular 22 (standalone components + signals), con **login** y **tema azul**.
- **Autenticación:** JWT. Usuario por defecto: **`admin` / `admin`**.

```
examen-final/
├── backend/     → API .NET 10 (arquitectura hexagonal)
└── frontend/    → SPA Angular 22
```

---

## Requisitos

- .NET SDK 10
- Node.js 20+ y npm
- **SQL Server** accesible en `localhost,1433` (por ejemplo vía Docker).

```bash
# SQL Server con Docker (ejemplo)
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=TuPasswordSeguro123!" \
  -p 1433:1433 -d --name sqlserver mcr.microsoft.com/mssql/server:2022-latest
```

---

## Backend (.NET 10 – Arquitectura Hexagonal)

La solución `backend/BikeRental.slnx` se divide en 4 proyectos que respetan la
dirección de dependencias de la arquitectura hexagonal (el dominio no depende de nada):

| Proyecto | Rol | Contenido |
|----------|-----|-----------|
| `BikeRental.Domain` | Núcleo | Entidades y **puertos** (interfaces de repositorio). |
| `BikeRental.Application` | Casos de uso | DTOs, **puertos de entrada** (servicios) e implementaciones. |
| `BikeRental.Infrastructure` | Adaptadores | EF Core (SQL Server), migraciones, repositorios y generación de JWT. |
| `BikeRental.Api` | Adaptador de entrada | Controladores REST, autenticación y arranque. |

**Flujo:** `Api → Application → Domain` y `Infrastructure → Application/Domain`.
La API y la infraestructura solo conocen **interfaces** (puertos); las implementaciones
concretas se inyectan por DI.

### Ejecutar

```bash
cd backend
dotnet run --project src/BikeRental.Api --launch-profile http
```

La API queda en **http://localhost:5043**. **Al arrancar aplica automáticamente las
migraciones pendientes** (`Database.Migrate()`) creando la base `semana7` y sus tablas,
y luego carga los **datos de ejemplo** si están vacías (bicicletas, clientes, estaciones
y un alquiler activo). No hay que ejecutar ningún comando manual de base de datos.

### Persistencia (SQL Server + EF Core, enfoque *code/model first*)

El modelo se define en código (`BikeRental.Domain`) y de él se generan las migraciones
y la base de datos. La cadena de conexión está en
`backend/src/BikeRental.Api/appsettings.json` (`ConnectionStrings:DefaultConnection`):

```
Server=localhost,1433;Database=semana7;User Id=sa;Password=TuPasswordSeguro123!;TrustServerCertificate=True;MultipleActiveResultSets=true
```

La migración inicial ya está incluida en `BikeRental.Infrastructure/Migrations`.
Para generar una nueva migración tras cambiar el modelo:

```bash
cd backend
dotnet ef migrations add <Nombre> \
  --project src/BikeRental.Infrastructure --startup-project src/BikeRental.Api
```

### Endpoints principales

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/auth/login` | Inicia sesión y devuelve el token JWT. |
| GET/POST | `/api/bicicletas` | Listar / crear bicicletas. |
| GET/PUT/DELETE | `/api/bicicletas/{id}` | Obtener / actualizar / eliminar. |
| — | `/api/clientes`, `/api/estaciones`, `/api/alquileres` | Mismo patrón CRUD. |

Todos los endpoints (excepto el login) requieren la cabecera
`Authorization: Bearer <token>`.

```bash
# Ejemplo de login
curl -X POST http://localhost:5043/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"usuario":"admin","password":"admin"}'
```

La configuración de JWT y las credenciales de admin están en
`backend/src/BikeRental.Api/appsettings.json` (secciones `Jwt` y `Admin`).

---

## Frontend (Angular 22)

### Ejecutar

```bash
cd frontend
npm install   # solo la primera vez
npm start
```

La app queda en **http://localhost:4200**.

1. Se abre la pantalla de **login** (tema azul). Las credenciales `admin / admin`
   vienen precargadas.
2. Tras autenticarse se accede al **panel** con resumen y a los módulos CRUD de
   Bicicletas, Clientes, Alquileres y Estaciones.

El token se guarda en `localStorage`; un *interceptor* lo añade a cada petición y
redirige al login ante un `401`. Un *guard* protege las rutas internas.

> El frontend apunta al backend en `http://localhost:5043/api`
> (ver `frontend/src/app/core/api.config.ts`). El backend habilita CORS para
> `http://localhost:4200`.

---

## Modelo de datos

- **Bicicletas** (`bicicleta_id`, `codigo`, `tipo`, `estado`, `ubicacion_actual`)
- **Clientes** (`cliente_id`, `nombre`, `documento`, `telefono`, `email`)
- **Alquileres** (`alquiler_id`, `cliente_id`, `bicicleta_id`, `fecha_inicio`, `fecha_fin`)
- **Estaciones** (`estacion_id`, `nombre`, `direccion`, `capacidad`, `ciudad`)

> La persistencia usa **EF Core con SQL Server**. Las migraciones y el seed se aplican
> automáticamente al levantar el backend, por lo que los datos **persisten** entre
> reinicios (el seed solo se inserta si las tablas están vacías).
