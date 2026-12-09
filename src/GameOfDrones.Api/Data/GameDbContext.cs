using Microsoft.EntityFrameworkCore;

namespace GameOfDrones.Api.Data;

public class GameDbContext(DbContextOptions<GameDbContext> options) : DbContext(options)
{
    public DbSet<MatchRecord> Matches => Set<MatchRecord>();
}
