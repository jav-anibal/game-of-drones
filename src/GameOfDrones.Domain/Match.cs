namespace GameOfDrones.Domain;

public sealed class Match
{
    private const int ScoreToWin = 3;
    private readonly RuleSet _rules;
    private readonly List<RoundResult> _rounds = new();
    private string? _move1;

    public Match(string player1Name, string player2Name, RuleSet rules)
    {
        Player1Name = CleanName(player1Name);
        Player2Name = CleanName(player2Name);

        // Nombres iguales harían ambiguas las victorias acumuladas.
        if (string.Equals(Player1Name, Player2Name, StringComparison.OrdinalIgnoreCase))
        {
            throw new GameException("Los jugadores deben tener nombres distintos.");
        }

        if (rules.Rules.Count == 0)
        {
            throw new GameException("Hace falta al menos una regla para jugar.");
        }

        _rules = rules;
    }

    public string Player1Name { get; }

    public string Player2Name { get; }

    public int Round { get; private set; } = 1;

    public int Score1 { get; private set; }

    public int Score2 { get; private set; }

    // Nulo hasta que termina la partida.
    public string? Winner { get; private set; }

    public IReadOnlyList<RoundResult> Rounds => _rounds;

    // El jugador 1 abre cada ronda y el jugador 2 la cierra.
    public string NextPlayer => _move1 is null ? Player1Name : Player2Name;

    public void Play(string move)
    {
        if (Winner is not null)
        {
            throw new GameException("La partida ya ha terminado.");
        }

        move = _rules.CheckMove(move);

        if (_move1 is null)
        {
            _move1 = move;
            return;
        }

        var result = _rules.Compare(_move1, move);
        string? roundWinner = null;

        if (result == 1)
        {
            Score1++;
            roundWinner = Player1Name;
        }
        else if (result == -1)
        {
            Score2++;
            roundWinner = Player2Name;
        }

        _rounds.Add(new RoundResult(Round, _move1, move, roundWinner));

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

    private static string CleanName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new GameException("El nombre del jugador no puede estar vacío.");
        }

        return name.Trim();
    }
}
