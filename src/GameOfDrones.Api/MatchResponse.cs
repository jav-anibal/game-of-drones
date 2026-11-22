namespace GameOfDrones.Api;

public record MatchResponse(
    Guid Id,
    string Player1Name,
    string Player2Name,
    int Round,
    int Score1,
    int Score2,
    string NextPlayer,
    string? Winner);