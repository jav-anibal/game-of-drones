using GameOfDrones.Domain;
namespace GameOfDrones.Api;

public record MatchResponse(
    Guid Id,
    string Player1Name,
    string Player2Name,
    int Round,
    int Score1,
    int Score2,
    string NextPlayer,
    string? Winner)

{
    // Convierte una partida del dominio en lo que ve el cliente.
    public static MatchResponse From(Guid id, Match match)
    {
        return new MatchResponse(id, match.Player1Name, match.Player2Name, match.Round,
            match.Score1, match.Score2, match.NextPlayer, match.Winner);
    }
}