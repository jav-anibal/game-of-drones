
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

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<GameDbContext>().Database.EnsureCreated();
}

// Creando una partida. Si los nombres no son válidos, el dominio lanza GameException.
app.MapPost("/matches", (CreateMatchRequest request, MatchStore store) =>
{
    try
    {
        var match = new Match(request.Player1Name, request.Player2Name, new RuleSet());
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
app.MapPost("/matches/{id:guid}/moves", (Guid id, PlayMoveRequest request, MatchStore store) =>
{
    var match = store.Get(id);

    if (match is null)
    {
        return Results.NotFound();
    }

    try
    {
        match.Play(request.Move);

        return Results.Ok(MatchResponse.From(id, match));
    }
    catch (GameException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.Run();

public partial class Program { }