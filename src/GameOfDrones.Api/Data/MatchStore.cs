using GameOfDrones.Domain;
using Microsoft.Extensions.Caching.Memory;

namespace GameOfDrones.Api.Data;

// Partidas en curso. Se descartan tras una hora sin actividad.
public class MatchStore(IMemoryCache cache)
{
    private static readonly MemoryCacheEntryOptions Options = new()
    {
        SlidingExpiration = TimeSpan.FromHours(1)
    };

    public Guid Add(Match match)
    {
        var id = Guid.NewGuid();
        cache.Set(id, match, Options);
        return id;
    }

    public Match? Get(Guid id)
    {
        return cache.TryGetValue(id, out Match? match) ? match : null;
    }
}
