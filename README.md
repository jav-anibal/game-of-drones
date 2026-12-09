# Game of Drones

[![CI](https://github.com/jav-anibal/game-of-drones/actions/workflows/ci.yml/badge.svg)](https://github.com/jav-anibal/game-of-drones/actions/workflows/ci.yml)

Piedra, papel o tijera para dos jugadores con reglas configurables. Gana quien llega antes a tres rondas.

**Demo:** https://games-of-drones.vercel.app

![Turno, resultado de la ronda y final de una partida](docs/screenshot.png)

## Stack

- Angular 22, signals y Vitest
- ASP.NET Core 10 con Minimal APIs
- Entity Framework Core y SQLite
- xUnit y WebApplicationFactory
- Docker, GitHub Actions y Vercel

## Arrancar

### Con Docker

```bash
docker build -t game-of-drones .
docker run --rm -p 8080:8080 game-of-drones
```

Abrir http://localhost:8080.

### En local

Requisitos: .NET SDK 10 y Node.js 22.22 o superior.

```bash
dotnet run --project src/GameOfDrones.Api
```

En otra terminal:

```bash
cd src/GameOfDrones.Web
npm ci
npm start
```

Abrir http://localhost:4200.

## Probar

```bash
dotnet test
```

```bash
cd src/GameOfDrones.Web
npm test
```

## API

| Método | Ruta | Acción |
| --- | --- | --- |
| POST | `/matches` | Crear una partida |
| GET | `/matches/{id}` | Consultar una partida |
| POST | `/matches/{id}/moves` | Jugar un movimiento |
| GET | `/wins` | Consultar victorias por jugador |
| GET | `/rules` | Listar reglas |
| POST | `/rules` | Añadir una regla |
| DELETE | `/rules?winner=X&loser=Y` | Quitar una regla |

Los errores de juego devuelven `400` con `ProblemDetails`.

## Estructura

```
src/
  GameOfDrones.Domain   Partidas y reglas, sin dependencias externas
  GameOfDrones.Api      Endpoints, persistencia y servidor del frontend compilado
  GameOfDrones.Web      Interfaz Angular
tests/
  GameOfDrones.Domain.Tests
  GameOfDrones.Api.Tests
```

## Notas

- Partidas en curso en memoria, con caducidad tras una hora sin actividad. Resultados finales en SQLite.
- Reglas en memoria y compartidas. Cada partida trabaja con una copia.
- La demo pierde los datos cuando Vercel reinicia el contenedor.
