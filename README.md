# Empalme del Huerva API

<div align="center">

<img src="./docs/images/empalme-huerva-logo.png" alt="Empalme del Huerva" width="250"/>

**API RESTful para la gestión del equipo de fútbol Empalme del Huerva**

![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)

</div>

---

## Arquitectura del Proyecto

La solución (`EmpalmeHuerva.slnx`) está dividida en capas:

* **`EmpalmeHuerva.Domain`**: entidades de dominio (`Position`, `Player`, `StaffMember`, `Match`, `PlayerMatchStat`, `Fan`) y modelos de resumen (`TeamSummary`, `PlayerRanking`).
* **`EmpalmeHuerva.Repositories`**: acceso a datos con **ADO.NET** (`Microsoft.Data.SqlClient`), patrón **Factory** (`IDbConnectionFactory` / `DbConnectionFactory`) y registro modular (`RepositoryExtensions`).
* **`EmpalmeHuerva.Services`**: lógica de negocio, validaciones, **DTOs** de entrada/salida (`InDto` / `OutDto`), **AutoMapper** y registro modular (`ServiceExtensions`).
* **`EmpalmeHuerva.Api`**: controladores REST, Swagger y **HealthCheck** de SQL Server (`/health`).
* **`EmpalmeHuerva.Cli`**: cliente de consola interactivo con **Spectre.Console** que consume la API mediante `HttpClient`.

---

## Modelo de Datos

* **6 entidades** en SQL Server (`db/01_CreateSchema.sql` y `db/02_SeedData.sql`):
  * `Positions` 1:N `Players` (`ON DELETE NO ACTION`)
  * `StaffMembers` 1:N `Matches` (`ON DELETE SET NULL`)
  * `Players` N:M `Matches` a través de `PlayerMatchStats` (`ON DELETE CASCADE`)
  * `Fans` con `MemberNumber` autoincremental mediante `SEQUENCE` (`FanMemberNumberSeq`)

---

## Funcionalidades y Endpoints

### CRUD completos
* `/api/positions`
* `/api/staff-members`
* `/api/fans`
* `/api/players`
* `/api/matches`
* `/api/player-match-stats`

### Recursos relacionados
* `GET /api/positions/{id}/players` — Jugadores de una posición.
* `GET /api/staff-members/{id}/matches` — Partidos dirigidos por un miembro del staff.
* `GET /api/players/{id}/stats` — Estadísticas de un jugador.
* `GET /api/matches/{id}/stats` — Estadísticas de los jugadores en un partido.

### Búsqueda, filtros y ordenación
* `GET /api/players?search=&positionId=&isCaptain=&orderBy=&desc=` (`orderBy`: `firstName`, `lastName`, `jerseyNumber`)
* `GET /api/matches?search=&isPlayed=&isHomeGame=&coachId=&orderBy=&desc=` (`orderBy`: `matchDate`, `opponent`, `goalsFor`)

### Estadísticas y monitorización
* `GET /api/stats/team-summary` — Partidos jugados, victorias, empates, derrotas, goles y media de goles.
* `GET /api/stats/players-ranking` — Ranking de jugadores con partidos, goles, asistencias y nota media.
* `GET /health` — Comprobación de estado de la API y conexión con SQL Server.

---

## Ejecución con Docker

### 1. Configurar variables de entorno
Copia `.env.example` a `.env` en la raíz del proyecto y ajusta tu contraseña:

```bash
cp .env.example .env
```

Puertos configurados:
* **API:** `9006`
* **SQL Server:** `6009`

### 2. Descargar la imagen y levantar los servicios
```bash
docker compose pull api
docker compose up -d
```

*(Si deseas compilar la imagen desde el código fuente en local, ejecuta `docker compose up --build -d`).*

### 3. Inicializar la base de datos

Ejecuta los scripts SQL contra `localhost,6009` en orden:
1. `db/01_CreateSchema.sql`
2. `db/02_SeedData.sql`

### 4. Comprobar la API
* **Health Check:** `http://localhost:9006/health`
* **Swagger UI:** `http://localhost:9006/swagger`

### 5. Ejecutar el cliente de consola (Spectre.Console)
```bash
docker compose run --rm --build cli
```

---

## Colección de Postman

Importa el archivo `postman/EmpalmeHuerva.postman_collection.json` en Postman. Incluye la variable `baseUrl` configurada por defecto en `http://localhost:9006` y peticiones organizadas para todos los recursos, filtros, relaciones, estadísticas y `/health`.

---

Proyecto desarrollado para la **1ª Evaluación** de la asignatura **Desarrollo Web en Entorno Servidor** de 2ºDAW.

---