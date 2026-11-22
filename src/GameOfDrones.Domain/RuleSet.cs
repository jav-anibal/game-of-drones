namespace GameOfDrones.Domain;

public sealed class RuleSet
{

    private readonly Dictionary<string, HashSet<string>> _beats = new(StringComparer.OrdinalIgnoreCase);

    // Reglas clásicas de Piedra-Papel-Tijera.
    private static readonly (string Winner, string Loser)[] DefaultRules =
    {
        ("Paper", "Rock"),
        ("Rock", "Scissors"),
        ("Scissors", "Paper")
};

    public RuleSet() : this(DefaultRules)
    {
    }

    // Con lista: usa solo esas reglas, sin mezclar las de por defecto.
    public RuleSet(IEnumerable<(string Winner, string Loser)> rules)
    {
        foreach (var (winner, loser) in rules)
        {
            AddRule(winner, loser);
        }
    }

    // Convierte el diccionario en una lista de pares (ganador, perdedor).
    public IEnumerable<(string Winner, string Loser)> Rules =>
        _beats.SelectMany(pair => pair.Value.Select(loser => (Winner: pair.Key, Loser: loser)));
    /// <summary>Registra que el movimiento ganador vence al movimiento perdedor.</summary>
    public void AddRule(string winner, string loser)
    {
        winner = CleanMove(winner);
        loser = CleanMove(loser);

        if (string.Equals(winner, loser, StringComparison.OrdinalIgnoreCase))
        {
            throw new GameException("A move cannot beat itself.");
        }

        // Una regla inversa haría que el resultado dependa del orden de los argumentos.
        if (_beats.TryGetValue(loser, out var reverse) && reverse.Contains(winner))
        {
            throw new GameException($"'{loser}' already beats '{winner}'.");
        }

        if (!_beats.TryGetValue(winner, out var losers))
        {
            losers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            _beats[winner] = losers;
        }

        losers.Add(loser);
    }

    /// <summary>Quita una regla existente; lanza error si no existe.</summary>
    public void RemoveRule(string winner, string loser)
    {
        winner = CleanMove(winner);
        loser = CleanMove(loser);

        if (!_beats.TryGetValue(winner, out var losers) || !losers.Remove(loser))
        {
            throw new GameException($"No rule exists where '{winner}' beats '{loser}'.");
        }
    }

    // Espera un movimiento ya limpio.
    private bool Exists(string move)
    {
        return _beats.ContainsKey(move) || _beats.Values.Any(losers => losers.Contains(move));
    }

    /// <summary>Devuelve 1 si gana el primero, -1 si gana el segundo y 0 si no gana nadie.</summary>
    public int Compare(string first, string second)
    {
        first = CheckMove(first);
        second = CheckMove(second);

        if (string.Equals(first, second, StringComparison.OrdinalIgnoreCase))
        {
            return 0;
        }

        if (_beats.TryGetValue(first, out var firstBeats) && firstBeats.Contains(second))
        {
            return 1;
        }

        if (_beats.TryGetValue(second, out var secondBeats) && secondBeats.Contains(first))
        {
            return -1;
        }

        // Movimientos conocidos sin regla entre ellos: no gana nadie.
        return 0;
    }

    /// <summary>Limpia el movimiento y lanza error si no existe; devuelve el movimiento limpio.</summary>
    public string CheckMove(string move)
    {
        move = CleanMove(move);

        if (!Exists(move))
        {
            throw new GameException($"Unknown move '{move}'.");
        }

        return move;
    }

    private static string CleanMove(string move)
    {
        if (string.IsNullOrWhiteSpace(move))
        {
            throw new GameException("Move cannot be empty.");
        }

        return move.Trim();
    }
}