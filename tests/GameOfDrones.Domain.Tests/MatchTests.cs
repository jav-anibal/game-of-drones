namespace GameOfDrones.Domain.Tests;

public sealed class MatchTests
{
    [Fact]
    public void NewMatch_StartsAtRoundOneWithEmptyScoreAndNoWinner()
    {
        var match = new Match("Alice", "Bob");

        Assert.Equal(1, match.CurrentRound);
        Assert.Equal(0, match.Player1Score);
        Assert.Equal(0, match.Player2Score);
        Assert.Null(match.Winner);

    }
    [Theory]
    [InlineData("", "Bob")]
    [InlineData("Alice", " ")]
    [InlineData("Alice", "alice")]
    public void NewMatch_WithInvalidNames_ThrowsDomainException(string player1Name, string player2Name)
    {
        Assert.Throws<DomainException>(() => new Match(player1Name, player2Name));
    }
}