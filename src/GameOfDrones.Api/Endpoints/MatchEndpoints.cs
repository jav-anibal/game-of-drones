using GameOfDrones.Api.Contracts;
using GameOfDrones.Api.Data;
using GameOfDrones.Domain;
using Microsoft.EntityFrameworkCore;

namespace GameOfDrones.Api.Endpoints;

public static class MatchEndpoints
{
    public static void MapMatchEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/matches", CreateMatch);
        app.MapGet("/matches/{id:guid}", GetMatch);
        app.MapPost("/matches/{id:guid}/moves", PlayMove);
        app.MapGet("/wins", GetWins);
    }

    private static IResult CreateMatch(CreateMatchRequest request, MatchStore store, RuleSet rules)
    {
        // Copia de las reglas: los cambios posteriores no afectan a la partida.
        var match = new Match(request.Player1Name, request.Player2Name, new RuleSet(rules.Rules));
        var id = store.Add(match);

        return Results.Created($"/matches/{id}", MatchResponse.From(id, match));
    }

    private static IResult GetMatch(Guid id, MatchStore store)
    {
        var match = store.Get(id);

        if (match is null)
        {
            return Results.NotFound();
        }

        lock (match)
        {
            return Results.Ok(MatchResponse.From(id, match));
        }
    }

    private static async Task<IResult> PlayMove(Guid id, PlayMoveRequest request, MatchStore store, GameDbContext db)
    {
        var match = store.Get(id);

        if (match is null)
        {
            return Results.NotFound();
        }

        MatchResponse response;

        lock (match)
        {
            match.Play(request.Move);
            response = MatchResponse.From(id, match);
        }

        if (response.Winner is not null)
        {
            db.Matches.Add(new MatchRecord
            {
                Player1Name = response.Player1Name,
                Player2Name = response.Player2Name,
                WinnerName = response.Winner,
                FinishedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }

        return Results.Ok(response);
    }

    private static async Task<List<WinsResponse>> GetWins(GameDbContext db)
    {
        var wins = await db.Matches
            .GroupBy(m => m.WinnerName)
            .Select(g => new WinsResponse(g.Key, g.Count()))
            .ToListAsync();

        return wins.OrderByDescending(w => w.Wins).ThenBy(w => w.Player).ToList();
    }
}
