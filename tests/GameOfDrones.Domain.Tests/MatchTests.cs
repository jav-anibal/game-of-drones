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

        match.Play("Piedra");

        Assert.Equal("Bob", match.NextPlayer);
        Assert.Equal(1, match.Round);
        Assert.Equal(0, match.Score1);
        Assert.Equal(0, match.Score2);
    }

    [Fact]
    public void Play_Player1Wins_AddsScore1()
    {
        var match = CreateMatch();

        match.Play("Papel");
        match.Play("Piedra");

        Assert.Equal(1, match.Score1);
        Assert.Equal(0, match.Score2);
        Assert.Equal(2, match.Round);
        Assert.Equal("Alice", match.NextPlayer);
    }

    [Fact]
    public void Play_Player2Wins_AddsScore2()
    {
        var match = CreateMatch();

        match.Play("Piedra");
        match.Play("Papel");

        Assert.Equal(0, match.Score1);
        Assert.Equal(1, match.Score2);
        Assert.Equal(2, match.Round);
    }

    [Fact]
    public void NewMatch_NoRules_Throws()
    {
        var rules = new RuleSet(Array.Empty<(string, string)>());

        Assert.Throws<GameException>(() => new Match("Alice", "Bob", rules));
    }

    [Fact]
    public void Play_FullRound_RecordsResult()
    {
        var match = CreateMatch();

        PlayRound(match, "Papel", "Piedra");
        PlayRound(match, "Piedra", "Piedra");

        Assert.Equal(new RoundResult(1, "Papel", "Piedra", "Alice"), match.Rounds[0]);
        Assert.Equal(new RoundResult(2, "Piedra", "Piedra", null), match.Rounds[1]);
    }

    [Fact]
    public void Play_Draw_KeepsScore()
    {
        var match = CreateMatch();

        match.Play("Piedra");
        match.Play("Piedra");

        Assert.Equal(0, match.Score1);
        Assert.Equal(0, match.Score2);
        Assert.Equal(2, match.Round);
    }

    private static void PlayRound(Match match, string move1, string move2)
    {
        match.Play(move1);
        match.Play(move2);
    }

    [Fact]
    public void Play_TwoWins_NoWinnerYet()
    {
        var match = CreateMatch();

        PlayRound(match, "Papel", "Piedra");
        PlayRound(match, "Papel", "Piedra");

        Assert.Null(match.Winner);
    }

    [Fact]
    public void Play_Player1ThreeWins_SetsWinner()
    {
        var match = CreateMatch();

        PlayRound(match, "Papel", "Piedra");
        PlayRound(match, "Papel", "Piedra");
        PlayRound(match, "Papel", "Piedra");

        Assert.Equal("Alice", match.Winner);
        Assert.Equal(3, match.Score1);
    }

    [Fact]
    public void Play_Player2ThreeWins_SetsWinner()
    {
        var match = CreateMatch();

        PlayRound(match, "Piedra", "Papel");
        PlayRound(match, "Piedra", "Papel");
        PlayRound(match, "Piedra", "Papel");

        Assert.Equal("Bob", match.Winner);
    }

    [Fact]
    public void Play_AfterMatchOver_Throws()
    {
        var match = CreateMatch();
        PlayRound(match, "Papel", "Piedra");
        PlayRound(match, "Papel", "Piedra");
        PlayRound(match, "Papel", "Piedra");

        Assert.Throws<GameException>(() => match.Play("Piedra"));
        Assert.Equal(3, match.Score1);
    }
}
