namespace GameOfDrones.Domain.Tests;

public sealed class MatchTests
{
    private static Match CreateMatch()
    {
        return new Match("Alice", "Bob", new RuleSet());
    }

    [Fact]
    public void NewMatch_StartsEmpty()
    {
        var match = CreateMatch();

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
        Assert.Throws<GameException>(() => new Match(player1Name, player2Name, new RuleSet()));
    }

    [Fact]
    public void NewMatch_Player1Starts()
    {
        var match = CreateMatch();

        Assert.Equal("Alice", match.NextPlayer);
    }

    [Fact]
    public void Play_UnknownMove_Throws()
    {
        var match = CreateMatch();

        Assert.Throws<GameException>(() => match.Play("Spock"));
        Assert.Equal("Alice", match.NextPlayer);
    }

    [Fact]
    public void Play_FirstMove_PassesTurn()
    {
        var match = CreateMatch();

        match.Play("Rock");

        Assert.Equal("Bob", match.NextPlayer);
        Assert.Equal(1, match.Round);
        Assert.Equal(0, match.Score1);
        Assert.Equal(0, match.Score2);
    }

    [Fact]
    public void Play_Player1Wins_AddsScore1()
    {
        var match = CreateMatch();

        match.Play("Paper");
        match.Play("Rock");

        Assert.Equal(1, match.Score1);
        Assert.Equal(0, match.Score2);
        Assert.Equal(2, match.Round);
        Assert.Equal("Alice", match.NextPlayer);
    }

    [Fact]
    public void Play_Player2Wins_AddsScore2()
    {
        var match = CreateMatch();

        match.Play("Rock");
        match.Play("Paper");

        Assert.Equal(0, match.Score1);
        Assert.Equal(1, match.Score2);
        Assert.Equal(2, match.Round);
    }

    [Fact]
    public void Play_Draw_KeepsScore()
    {
        var match = CreateMatch();

        match.Play("Rock");
        match.Play("Rock");

        Assert.Equal(0, match.Score1);
        Assert.Equal(0, match.Score2);
        Assert.Equal(2, match.Round);
    }
}