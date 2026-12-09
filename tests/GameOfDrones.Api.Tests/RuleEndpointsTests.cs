using System.Net;
using System.Net.Http.Json;
using GameOfDrones.Api.Contracts;

namespace GameOfDrones.Api.Tests;

public class RuleEndpointsTests : IClassFixture<GameApiFactory>, IAsyncLifetime
{
    private static readonly RuleDto[] DefaultRules =
    {
        new("Papel", "Piedra"),
        new("Piedra", "Tijera"),
        new("Tijera", "Papel")
    };

    private readonly HttpClient _client;

    public RuleEndpointsTests(GameApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetRules_ReturnsDefaultRules()
    {
        var rules = await _client.GetFromJsonAsync<List<RuleDto>>("/rules");

        Assert.Equivalent(DefaultRules, rules);
    }

    [Fact]
    public async Task AddRule_NewRule_IsListed()
    {
        var response = await _client.PostAsJsonAsync("/rules", new RuleDto("Lizard", "Papel"));
        var rules = await _client.GetFromJsonAsync<List<RuleDto>>("/rules");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains(new RuleDto("Lizard", "Papel"), rules!);
    }

    [Fact]
    public async Task AddRule_Reverse_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/rules", new RuleDto("Piedra", "Papel"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task RemoveRule_Missing_ReturnsBadRequest()
    {
        var response = await _client.DeleteAsync("/rules?winner=Piedra&loser=Papel");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateMatch_WithoutRules_ReturnsBadRequest()
    {
        foreach (var rule in DefaultRules)
        {
            await _client.DeleteAsync($"/rules?winner={rule.Winner}&loser={rule.Loser}");
        }

        var response = await _client.PostAsJsonAsync("/matches", new { Player1Name = "Alice", Player2Name = "Bob" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    public Task InitializeAsync() => Task.CompletedTask;

    // Restaura las reglas por defecto para que el orden de los tests no importe.
    public async Task DisposeAsync()
    {
        var current = await _client.GetFromJsonAsync<List<RuleDto>>("/rules");

        foreach (var rule in current!)
        {
            await _client.DeleteAsync($"/rules?winner={rule.Winner}&loser={rule.Loser}");
        }

        foreach (var rule in DefaultRules)
        {
            await _client.PostAsJsonAsync("/rules", rule);
        }
    }
}
