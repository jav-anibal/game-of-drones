namespace GameOfDrones.Domain;

public sealed class RuleSet
{
    // Cada movimiento clave vence a todos los movimientos de su conjunto.
    private readonly Dictionary<string, HashSet<string>> _beatsMap = new(StringComparer.OrdinalIgnoreCase);

    // Empieza con las reglas por defecto de Piedra-Papel-Tijera.
    public RuleSet()
    {
        AddRule("Paper", "Rock");
        AddRule("Rock", "Scissors");
        AddRule("Scissors", "Paper");
    }

    /// <summary>Registra que el movimiento ganador vence al movimiento perdedor.</summary>
    public void AddRule(string winnerMove, string loserMove)
    {
        var winner = NormalizeMove(winnerMove);
        var loser = NormalizeMove(loserMove);

        if (string.Equals(winner, loser, StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainException("A move cannot beat itself.");
        }
        // Una regla inversa haría que el resultado dependa del orden de los argumentos.
        if (_beatsMap.TryGetValue(loser, out var reverseLosers) && reverseLosers.Contains(winner))
        {
            throw new DomainException($"'{loser}' already beats '{winner}'.");
        }

        if (!_beatsMap.TryGetValue(winner, out var losers))
        {
            losers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            _beatsMap[winner] = losers;
        }

        losers.Add(loser);
    }

    /// <summary>Quita una regla existente; lanza error si no existe.</summary>
    public void RemoveRule(string winnerMove, string loserMove)
    {
        var winner = NormalizeMove(winnerMove);
        var loser = NormalizeMove(loserMove);

        if (!_beatsMap.TryGetValue(winner, out var losers) || !losers.Remove(loser))
        {
            throw new DomainException($"No rule exists where '{winner}' beats '{loser}'.");
        }
    }

    // Espera un movimiento ya normalizado.
    private bool IsKnownMove(string move)
    {
        return _beatsMap.ContainsKey(move) || _beatsMap.Values.Any(losers => losers.Contains(move));
    }

    /// <summary>Devuelve 1 si gana el primero, -1 si gana el segundo y 0 si no gana nadie.</summary>
    public int CompareMoves(string firstMove, string secondMove)
    {
        var first = NormalizeMove(firstMove);
        var second = NormalizeMove(secondMove);

        EnsureKnownMove(first);
        EnsureKnownMove(second);

        if (string.Equals(first, second, StringComparison.OrdinalIgnoreCase))
        {
            return 0;
        }

        if (_beatsMap.TryGetValue(first, out var firstBeats) && firstBeats.Contains(second))
        {
            return 1;
        }

        if (_beatsMap.TryGetValue(second, out var secondBeats) && secondBeats.Contains(first))
        {
            return -1;
        }

        // Movimientos conocidos sin regla entre ellos: no gana nadie.
        return 0;
    }

    private void EnsureKnownMove(string move)
    {
        if (!IsKnownMove(move))
        {
            throw new DomainException($"Unknown move '{move}'.");
        }
    }

    private static string NormalizeMove(string move)
    {
        if (string.IsNullOrWhiteSpace(move))
        {
            throw new DomainException("Move cannot be empty.");
        }

        return move.Trim();
    }


}