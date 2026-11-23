# Game of Drones

Aplicación web para dos jugadores basada en Piedra, Papel y Tijera, con movimientos y reglas configurables. El primer jugador que gana tres rondas consigue la partida.

**Demo:** https://games-of-drones.vercel.app

## Tecnologías

- **Frontend:** Angular 22.
- **Backend:** C# y ASP.NET Core (.NET 10).
- **Persistencia:** Entity Framework Core y SQLite.
- **Pruebas:** xUnit y pruebas de integración de ASP.NET Core.

## Ejecución local

Requisitos: .NET 10 SDK, Node.js y npm.

**1. Iniciar el backend** (desde la raíz del repositorio):

```bash
dotnet run --project src/GameOfDrones.Api
```

API local: `http://localhost:5245`. La base de datos SQLite se crea automáticamente si no existe.

**2. Iniciar Angular** (en otra terminal):

```bash
cd src/GameOfDrones.Web
npm ci
npm start
```

Frontend local: `http://localhost:4200`. Durante el desarrollo, Angular redirige las peticiones `/api` al backend mediante un proxy.

## Pruebas

Desde la raíz del repositorio:

```bash
dotnet test
```

## API

| Método | Ruta | Descripción |
| --- | --- | --- |
| POST | `/matches` | Crear una partida |
| GET | `/matches/{id}` | Consultar su estado |
| POST | `/matches/{id}/moves` | Registrar un movimiento |
| GET | `/wins` | Consultar victorias acumuladas |
| GET | `/rules` | Consultar reglas |
| POST | `/rules` | Añadir una regla |
| DELETE | `/rules?winner=X&loser=Y` | Eliminar una regla |

## Organización

- `src/GameOfDrones.Domain`: reglas y estado de las partidas, independientes de la API.
- `src/GameOfDrones.Api`: endpoints y persistencia de resultados.
- `src/GameOfDrones.Web`: interfaz Angular.
- `tests/`: pruebas unitarias del dominio y de integración de la API.

El desarrollo sigue el flujo `feature/*` → `develop` → `main`.

## Estado y limitaciones

- La interfaz permite disputar partidas y editar las reglas entre partidas.
- Los resultados de partidas terminadas se guardan en SQLite. Las partidas activas y los cambios de reglas se mantienen en memoria y se pierden al reiniciar el servidor.
- **Pendiente:** historial de resultados por ronda y mostrar en pantalla las victorias acumuladas (hoy solo por la API).

**Despliegue:** Vercel, en un solo contenedor Docker: la API sirve también el Angular compilado. Las partidas en curso, las reglas y la base de datos SQLite (`/tmp`) viven en el contenedor, así que se pueden perder si Vercel lo reinicia o lo escala a cero. La primera visita tras un periodo de inactividad puede tardar unos segundos.
