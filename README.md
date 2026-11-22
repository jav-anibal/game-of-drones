# Game of Drones

Juego de Piedra-Papel-Tijera para dos jugadores con reglas que se pueden cambiar.
Gana la partida el primero que gane 3 rondas.

**Estado:** el backend (.NET) está terminado.
Usa SQLite y crea el archivo solo la primera vez que arranca.

## Cómo ejecutarlo

```bash
dotnet run --project src/GameOfDrones.Api
```

La API queda en `http://localhost:5245`. El archivo `gameofdrones.db` se crea automáticamente.

## Cómo lanzar los tests

```bash
dotnet test
```

## Cómo funciona el juego

- El jugador 1 abre cada ronda y el jugador 2 la cierra. Es el backend el que decide a quién le toca.
- Reglas por defecto: Paper gana a Rock, Rock gana a Scissors y Scissors gana a Paper.
- Si entre dos movimientos no hay ninguna regla, esa ronda no la gana nadie.
- Gana la partida el primero que llega a 3 rondas ganadas.
- Las partidas terminadas se guardan en la base de datos y las victorias de cada jugador se cuentan a partir de ellas.

## API

| Método | Ruta | Qué hace |
| --- | --- | --- |
| POST | `/matches` | Crea una partida. Cuerpo: `{"player1Name":"Alice","player2Name":"Bob"}` |
| GET | `/matches/{id}` | Devuelve el estado de una partida |
| POST | `/matches/{id}/moves` | Juega un movimiento. Cuerpo: `{"move":"Rock"}` |
| GET | `/wins` | Victorias de cada jugador |
| GET | `/rules` | Lista las reglas actuales |
| POST | `/rules` | Añade una regla. Cuerpo: `{"winner":"Scissors","loser":"String"}` |
| DELETE | `/rules?winner=X&loser=Y` | Quita una regla |

Errores: `400` con `{"error":"..."}` cuando se rompe una regla del juego (nombres vacíos o repetidos, movimiento que no existe, jugar con la partida ya terminada). `404` cuando la partida no existe.

## Estructura del proyecto

```
src/GameOfDrones.Domain           Reglas del juego (RuleSet, Match). Sin base de datos ni web.
src/GameOfDrones.Api              API web con ASP.NET Core + EF Core (SQLite)
tests/GameOfDrones.Domain.Tests   Tests de las reglas del juego
tests/GameOfDrones.Api.Tests      Tests de los endpoints
```

## Decisiones que tomé

- **El backend manda.** Los turnos, la validación de movimientos y el ganador los decide el dominio, no la pantalla.
- **Los movimientos son texto, no un enum**, para poder cambiar las reglas mientras la app está en marcha, sin recompilar.
- **Estructura simple.** Sin repositorios, capas extra ni patrones que no hacían falta.
- **SQLite con `EnsureCreated`**, para que el proyecto se ejecute sin pasos extra.
- **Las victorias se cuentan** a partir de las partidas terminadas, así no hay un contador que pueda desajustarse.
- Cada partida nueva recibe una **copia** de las reglas actuales, así que cambiar reglas no afecta a las partidas que ya están en curso.
