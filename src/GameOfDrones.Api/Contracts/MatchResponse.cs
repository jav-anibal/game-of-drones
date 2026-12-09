using GameOfDrones.Domain;

namespace GameOfDrones.Api.Contracts;

public record MatchResponse(
    Guid Id,
    string Player1Name,
    string Player2Name,
    int Round,
    int Score1,
    int Score2,
    string NextPlayer,
    string? Winner,
    IReadOnlyList<RoundResult> Rounds)
{
    public static MatchResponse From(Guid id, Match match)
    {
        return new MatchResponse(id, match.Player1Name, match.Player2Name, match.Round,
            match.Score1, match.Score2, match.NextPlayer, match.Winner, match.Rounds.ToList());
    }
}
