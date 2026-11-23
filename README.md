# Game of Drones

Aplicación web para dos jugadores basada en Piedra, Papel y Tijera, con movimientos y reglas configurables. El primer jugador que gana tres rondas consigue la partida.

**Demo:** [Pendiente: URL ]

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

- La interfaz permite disputar partidas; la gestión de reglas está disponible mediante la API.
- Los resultados de partidas terminadas se guardan en SQLite. Las partidas activas y los cambios de reglas se mantienen en memoria y se pierden al reiniciar el servidor.
- **Pendiente:** mostrar el historial de resultados por ronda y ofrecer la edición de reglas desde la interfaz.

**Despliegue:** [Pendiente: ]
