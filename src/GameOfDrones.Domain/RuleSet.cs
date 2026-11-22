namespace GameOfDrones.Domain;

public sealed class RuleSet
{
    private readonly Dictionary<string, HashSet<string>> _beatsMap = new(StringComparer.OrdinalIgnoreCase);

    public RuleSet()
    {
        AddRule("Paper", "Rock");
        AddRule("Rock", "Scissors");
        AddRule("Scissors", "Paper");
    }

    public void AddRule(string winnerMove, string loserMove)
    {
        var winner = NormalizeMove(winnerMove);
        var loser = NormalizeMove(loserMove);

        if (string.Equals(winner, loser, StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainException("A move cannot beat itself.");
        }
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

    public void RemoveRule(string winnerMove, string loserMove)
    {
        var winner = NormalizeMove(winnerMove);
        var loser = NormalizeMove(loserMove);

        if (!_beatsMap.TryGetValue(winner, out var losers) || !losers.Remove(loser))
        {
            throw new DomainException($"No rule exists where '{winner}' beats '{loser}'.");
        }
    }

    private bool IsKnownMove(string move)
    {
        return _beatsMap.ContainsKey(move) || _beatsMap.Values.Any(losers => losers.Contains(move));
    }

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