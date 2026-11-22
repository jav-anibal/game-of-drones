using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GameOfDrones.Api.Tests;

public class MatchEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public MatchEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateMatch_ValidNames_ReturnsCreated()
    {
        var response = await _client.PostAsJsonAsync("/matches", new { Player1Name = "Alice", Player2Name = "Bob" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateMatch_SameNames_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/matches", new { Player1Name = "Alice", Player2Name = "alice" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetMatch_AfterCreate_ReturnsInitialState()
    {
        var created = await _client.PostAsJsonAsync("/matches", new { Player1Name = "Alice", Player2Name = "Bob" });

        var response = await _client.GetAsync(created.Headers.Location);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var state = await response.Content.ReadFromJsonAsync<MatchResponse>();
        Assert.Equal("Alice", state!.NextPlayer);
    }

    [Fact]
    public async Task PlayMove_FirstMove_PassesTurnToPlayer2()
    {
        var created = await _client.PostAsJsonAsync("/matches", new { Player1Name = "Alice", Player2Name = "Bob" });

        var response = await _client.PostAsJsonAsync($"{created.Headers.Location}/moves", new { Move = "Rock" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var state = await response.Content.ReadFromJsonAsync<MatchResponse>();
        Assert.Equal("Bob", state!.NextPlayer);
    }

    [Fact]
    public async Task FinishedMatch_CountsAsWinForWinner()
    {
        var alice = $"Alice-{Guid.NewGuid()}";
        var created = await _client.PostAsJsonAsync("/matches", new { Player1Name = alice, Player2Name = "Bob" });

        for (var round = 0; round < 3; round++)
        {
            await _client.PostAsJsonAsync($"{created.Headers.Location}/moves", new { Move = "Rock" });
            await _client.PostAsJsonAsync($"{created.Headers.Location}/moves", new { Move = "Scissors" });
        }

        var wins = await _client.GetFromJsonAsync<List<WinsResponse>>("/wins");
        Assert.Equal(1, wins!.Single(w => w.Player == alice).Wins);
    }


}