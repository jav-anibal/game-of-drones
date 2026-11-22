namespace GameOfDrones.Domain;

/// <summary>Una partida entre dos jugadores.</summary>
public sealed class Match
{
    private const int ScoreToWin = 3;
    private readonly RuleSet _rules;
    private string? _move1;

    public Match(string player1Name, string player2Name, RuleSet rules)
    {
        Player1Name = CleanName(player1Name);
        Player2Name = CleanName(player2Name);

        // Nombres iguales harían ambiguas las victorias acumuladas.
        if (string.Equals(Player1Name, Player2Name, StringComparison.OrdinalIgnoreCase))
        {
            throw new GameException("Players must have different names.");
        }

        _rules = rules;
    }

    public string Player1Name { get; }

    public string Player2Name { get; }

    // Ronda actual y puntos de cada jugador.
    public int Round { get; private set; } = 1;

    public int Score1 { get; private set; }

    public int Score2 { get; private set; }

    // Nombre del ganador; es nulo hasta que termina la partida.
    public string? Winner { get; private set; }

    // El jugador 1 abre cada ronda y el jugador 2 la cierra.
    public string NextPlayer => _move1 is null ? Player1Name : Player2Name;

    public void Play(string move)
    {
        if (Winner is not null)
        {
            throw new GameException("The match is already over.");
        }

        move = _rules.CheckMove(move);

        if (_move1 is null)
        {
            _move1 = move;
            return;
        }

        var result = _rules.Compare(_move1, move);

        if (result == 1)
        {
            Score1++;
        }
        else if (result == -1)
        {
            Score2++;
        }

        if (Score1 == ScoreToWin)
        {
            Winner = Player1Name;
        }
        else if (Score2 == ScoreToWin)
        {
            Winner = Player2Name;
        }

        _move1 = null;
        Round++;
    }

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