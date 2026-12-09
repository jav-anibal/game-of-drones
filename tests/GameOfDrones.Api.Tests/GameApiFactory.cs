using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace GameOfDrones.Api.Tests;

// API con su propia base de datos SQLite en memoria, aislada de otras clases de tests.
public sealed class GameApiFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString = $"Data Source=game-{Guid.NewGuid()};Mode=Memory;Cache=Shared";
    private readonly SqliteConnection _keepAlive;

    public GameApiFactory()
    {
        // La base de datos en memoria existe mientras quede una conexión abierta.
        _keepAlive = new SqliteConnection(_connectionString);
        _keepAlive.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Game", _connectionString);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _keepAlive.Dispose();
        }
    }
}
