
using GameOfDrones.Api;
using GameOfDrones.Api.Data;
using GameOfDrones.Domain;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// La ruta de la base de datos sale de appsettings.json.
builder.Services.AddDbContext<GameDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Game")));

// Una única instancia guarda las partidas en curso mientras el servidor esté encendido.
builder.Services.AddSingleton<MatchStore>();
// Reglas compartidas por todas las partidas nuevas; se pierden al reiniciar.
builder.Services.AddSingleton(new RuleSet());

// ============================================================================
// CONSTRUCCIÓN DEL PIPELINE
// ============================================================================
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<GameDbContext>().Database.EnsureCreated();
}



// ============================================================================
// ENDPOINTS: PARTIDAS
// ============================================================================

// Creando una partida. Si los nombres no son válidos, el dominio lanza GameException.
app.MapPost("/matches", (CreateMatchRequest request, MatchStore store, RuleSet rules) =>
{
    try
    {
        // La partida recibe una copia: cambiar reglas después no la altera.
        var match = new Match(request.Player1Name, request.Player2Name, new RuleSet(rules.Rules));
        var id = store.Add(match);

        return Results.Created($"/matches/{id}", MatchResponse.From(id, match));
    }
    catch (GameException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapGet("/matches/{id:guid}", (Guid id, MatchStore store) =>
{
    var match = store.Get(id);

    return match is null ? Results.NotFound() : Results.Ok(MatchResponse.From(id, match));
});

// Juega un movimiento en una partida en curso.
app.MapPost("/matches/{id:guid}/moves", (Guid id, PlayMoveRequest request, MatchStore store, GameDbContext db) =>
{
    var match = store.Get(id);

    if (match is null)
    {
        return Results.NotFound();
    }

    try
    {
        match.Play(request.Move);

        // Si esta jugada terminó la partida, se guarda el resultado.
        if (match.Winner is not null)
        {
            db.Matches.Add(new MatchRecord
            {
                Player1Name = match.Player1Name,
                Player2Name = match.Player2Name,
                WinnerName = match.Winner,
                FinishedAt = DateTime.UtcNow
            });
            db.SaveChanges();
        }

        return Results.Ok(MatchResponse.From(id, match));
    }
    catch (GameException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

// ============================================================================
// ENDPOINTS: ESTADÍSTICAS
// ============================================================================

// Victorias por jugador: se cuentan las partidas terminadas.
app.MapGet("/wins", (GameDbContext db) =>
    db.Matches
        .GroupBy(m => m.WinnerName)
        .Select(g => new WinsResponse(g.Key, g.Count()))
        .ToList());


// ============================================================================
// ENDPOINTS: REGLAS
// ============================================================================

// Lista las reglas actuales.
app.MapGet("/rules", (RuleSet rules) =>
    rules.Rules.Select(rule => new RuleDto(rule.Winner, rule.Loser)));

// Añade una regla: Winner vence a Loser.
app.MapPost("/rules", (RuleDto rule, RuleSet rules) =>
{
    try
    {
        rules.AddRule(rule.Winner, rule.Loser);

        return Results.Created("/rules", rule);
    }
    catch (GameException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

// Quita una regla: /rules?winner=Rock&loser=Scissors
app.MapDelete("/rules", (string winner, string loser, RuleSet rules) =>
{
    try
    {
        rules.RemoveRule(winner, loser);

        return Results.NoContent();
    }
    catch (GameException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});


//============= MAIN ===================
app.Run();

public partial class Program { }