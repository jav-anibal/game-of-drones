
using GameOfDrones.Api;
using GameOfDrones.Api.Data;
using GameOfDrones.Domain;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// La ruta de la base de datos sale de appsettings.json.
builder.Services.AddDbContext<GameDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Game")));

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<GameDbContext>().Database.EnsureCreated();
}

// Creando una partida. Si los nombres no son válidos, el dominio lanza GameException.
app.MapPost("/matches", (CreateMatchRequest request) =>
{
    try
    {
        var match = new Match(request.Player1Name, request.Player2Name, new RuleSet());

        return Results.Created("/matches", new { match.Player1Name, match.Player2Name, match.NextPlayer });
    }
    catch (GameException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.Run();

public partial class Program { }