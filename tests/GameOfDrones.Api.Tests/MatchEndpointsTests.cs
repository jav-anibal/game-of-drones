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
}