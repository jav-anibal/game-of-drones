namespace GameOfDrones.Domain;

// Winner es nulo si la ronda termina en empate.
public sealed record RoundResult(int Number, string Move1, string Move2, string? Winner);
