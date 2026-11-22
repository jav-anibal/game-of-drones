using System.Collections.Concurrent;
using GameOfDrones.Domain;

namespace GameOfDrones.Api;

// Guarda en memoria las partidas en curso
public class MatchStore
{
    private readonly ConcurrentDictionary<Guid, Match> _matches = new();

    public Guid Add(Match match)
    {
        var id = Guid.NewGuid();
        _matches[id] = match;
        return id;
    }

    public Match? Get(Guid id)
    {
        return _matches.TryGetValue(id, out var match) ? match : null;
    }
}