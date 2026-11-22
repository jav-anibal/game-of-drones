namespace GameOfDrones.Domain;

/// <summary>Una partida entre dos jugadores.</summary>
public sealed class Match
{
    public Match(string player1Name, string player2Name)
    {
        Player1Name = CleanName(player1Name);
        Player2Name = CleanName(player2Name);

        // Nombres iguales harían ambiguas las victorias acumuladas.
        if (string.Equals(Player1Name, Player2Name, StringComparison.OrdinalIgnoreCase))
        {
            throw new GameException("Players must have different names.");
        }
    }
    public string Player1Name { get; }

    public string Player2Name { get; }

    // Ronda actual y puntos de cada jugador.
    public int Round { get; private set; } = 1;

    public int Score1 { get; private set; }

    public int Score2 { get; private set; }

    // Nombre del ganador; es nulo hasta que termina la partida.
    public string? Winner { get; private set; }

    // Quita espacios y rechaza nombres vacíos.
    private static string CleanName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new GameException("Player name cannot be empty.");
        }

        return name.Trim();
    }
}