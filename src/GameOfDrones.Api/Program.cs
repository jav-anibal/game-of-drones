using GameOfDrones.Api;
using GameOfDrones.Api.Data;
using GameOfDrones.Api.Endpoints;
using GameOfDrones.Domain;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<GameDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Game")));

builder.Services.AddMemoryCache();
builder.Services.AddSingleton<MatchStore>();

// Reglas compartidas por las partidas nuevas; se pierden al reiniciar.
builder.Services.AddSingleton(new RuleSet());

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GameExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<GameDbContext>().Database.EnsureCreated();
}

app.MapMatchEndpoints();
app.MapRuleEndpoints();

app.Run();

// Punto de entrada para WebApplicationFactory en los tests de integración.
public partial class Program;
