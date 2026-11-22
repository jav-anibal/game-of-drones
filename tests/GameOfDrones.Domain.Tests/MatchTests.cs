namespace GameOfDrones.Domain.Tests;

public sealed class MatchTests
{
    [Fact]
    public void NewMatch_StartsEmpty()
    {
        var match = new Match("Alice", "Bob");

        Assert.Equal(1, match.Round);
        Assert.Equal(0, match.Score1);
        Assert.Equal(0, match.Score2);
        Assert.Null(match.Winner);

    }
    [Theory]
    [InlineData("", "Bob")]
    [InlineData("Alice", " ")]
    [InlineData("Alice", "alice")]
    public void NewMatch_InvalidNames_Throws(string player1Name, string player2Name)
    {
        Assert.Throws<GameException>(() => new Match(player1Name, player2Name));
    }
}