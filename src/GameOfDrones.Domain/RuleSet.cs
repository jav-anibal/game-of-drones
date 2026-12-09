namespace GameOfDrones.Domain;

// Seguro para hilos: la API comparte una instancia entre peticiones.
public sealed class RuleSet
{
    // Cada movimiento clave vence a todos los movimientos de su conjunto.
    private readonly Dictionary<string, HashSet<string>> _beats = new(StringComparer.OrdinalIgnoreCase);
    private readonly Lock _lock = new();

    private static readonly (string Winner, string Loser)[] DefaultRules =
    {
        ("Paper", "Rock"),
        ("Rock", "Scissors"),
        ("Scissors", "Paper")
    };

    public RuleSet() : this(DefaultRules)
    {
    }

    // Usa solo las reglas recibidas, sin mezclarlas con las de por defecto.
    public RuleSet(IEnumerable<(string Winner, string Loser)> rules)
    {
        foreach (var (winner, loser) in rules)
        {
            AddRule(winner, loser);
        }
    }

    public IReadOnlyList<(string Winner, string Loser)> Rules
    {
        get
        {
            lock (_lock)
            {
                return _beats
                    .SelectMany(pair => pair.Value.Select(loser => (Winner: pair.Key, Loser: loser)))
                    .ToList();
            }
        }
    }

    public void AddRule(string winner, string loser)
    {
        winner = CleanMove(winner);
        loser = CleanMove(loser);

        if (string.Equals(winner, loser, StringComparison.OrdinalIgnoreCase))
        {
            throw new GameException("Un movimiento no puede vencerse a sí mismo.");
        }

        lock (_lock)
        {
            // Una regla inversa haría que el resultado dependa del orden de los argumentos.
            if (_beats.TryGetValue(loser, out var reverse) && reverse.Contains(winner))
            {
                throw new GameException($"'{loser}' ya vence a '{winner}'.");
            }

            if (!_beats.TryGetValue(winner, out var losers))
            {
                losers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                _beats[winner] = losers;
            }

            losers.Add(loser);
        }
    }

    public void RemoveRule(string winner, string loser)
    {
        winner = CleanMove(winner);
        loser = CleanMove(loser);

        lock (_lock)
        {
            if (!_beats.TryGetValue(winner, out var losers) || !losers.Remove(loser))
            {
                throw new GameException($"No existe ninguna regla en la que '{winner}' venza a '{loser}'.");
            }

            if (losers.Count == 0)
            {
                _beats.Remove(winner);
            }
        }
    }

    // Devuelve 1 si gana el primero, -1 si gana el segundo y 0 si no gana nadie.
    public int Compare(string first, string second)
    {
        first = CheckMove(first);
        second = CheckMove(second);

        if (string.Equals(first, second, StringComparison.OrdinalIgnoreCase))
        {
            return 0;
        }

        lock (_lock)
        {
            if (_beats.TryGetValue(first, out var firstBeats) && firstBeats.Contains(second))
            {
                return 1;
            }

            if (_beats.TryGetValue(second, out var secondBeats) && secondBeats.Contains(first))
            {
                return -1;
            }
        }

        // Movimientos conocidos sin regla entre ellos: no gana nadie.
        return 0;
    }

    // Devuelve el movimiento limpio o lanza error si no existe.
    public string CheckMove(string move)
    {
        move = CleanMove(move);

        lock (_lock)
        {
            if (!_beats.ContainsKey(move) && !_beats.Values.Any(losers => losers.Contains(move)))
            {
                throw new GameException($"Movimiento desconocido: '{move}'.");
            }
        }

        return move;
    }

    private static string CleanMove(string move)
    {
        if (string.IsNullOrWhiteSpace(move))
        {
            throw new GameException("El movimiento no puede estar vacío.");
        }

        return move.Trim();
    }
}
