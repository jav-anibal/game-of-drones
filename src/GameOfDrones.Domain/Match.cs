namespace GameOfDrones.Domain;

public sealed class Match
{
    public Match(string player1Name, string player2Name)
    {
        Player1Name = NormalizeName(player1Name);
        Player2Name = NormalizeName(player2Name);

        if (string.Equals(Player1Name, Player2Name, StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainException("Players must have different names.");
        }
    }
    public string Player1Name { get; }

    public string Player2Name { get; }

    public int CurrentRound { get; private set; } = 1;

    public int Player1Score { get; private set; }

    public int Player2Score { get; private set; }

    public string? Winner { get; private set; }

    private static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Player name cannot be empty.");
        }

        return name.Trim();
    }
}