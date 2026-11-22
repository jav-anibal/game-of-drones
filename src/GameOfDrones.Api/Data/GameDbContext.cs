namespace GameOfDrones.Api.Data;

using Microsoft.EntityFrameworkCore;


public class GameDbContext : DbContext
{
    public GameDbContext(DbContextOptions<GameDbContext> options) : base(options)
    {
    }

    public DbSet<MatchRecord> Matches => Set<MatchRecord>();
    public DbSet<RuleRecord> Rules => Set<RuleRecord>();
}