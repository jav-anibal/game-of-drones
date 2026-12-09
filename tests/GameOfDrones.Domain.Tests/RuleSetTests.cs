namespace GameOfDrones.Domain.Tests;

public sealed class RuleSetTests
{
    [Fact]
    public void Compare_DefaultRules_Works()
    {
        var rules = new RuleSet();

        Assert.Equal(1, rules.Compare("Paper", "Rock"));
        Assert.Equal(1, rules.Compare("Rock", "Scissors"));
        Assert.Equal(1, rules.Compare("Scissors", "Paper"));

        Assert.Equal(-1, rules.Compare("Rock", "Paper"));
        Assert.Equal(0, rules.Compare("rock", "ROCK"));
    }

    [Fact]
    public void AddRule_NewRule_Works()
    {
        var rules = new RuleSet();
        rules.AddRule("Lizard", "Paper");

        Assert.Equal(1, rules.Compare("Lizard", "Paper"));
        Assert.Equal(-1, rules.Compare("Paper", "Lizard"));
    }

    [Fact]
    public void AddRule_SameMove_Throws()
    {
        var rules = new RuleSet();

        Assert.Throws<GameException>(() => rules.AddRule("Rock", "Rock"));
    }

    [Fact]
    public void Compare_UnknownMove_Throws()
    {
        var rules = new RuleSet();

        Assert.Throws<GameException>(() => rules.Compare("Spock", "Rock"));
    }

    [Fact]
    public void Compare_NoRule_ReturnsZero()
    {
        var rules = new RuleSet();
        rules.AddRule("Scissors", "String");
        rules.AddRule("String", "Dog");
        rules.AddRule("Dog", "Paper");

        Assert.Equal(0, rules.Compare("Rock", "Dog"));
    }

    [Fact]
    public void RemoveRule_Existing_Works()
    {
        var rules = new RuleSet();
        rules.RemoveRule("Scissors", "Paper");

        Assert.Equal(0, rules.Compare("Scissors", "Paper"));
    }

    [Fact]
    public void RemoveRule_LastRuleOfMove_ForgetsMove()
    {
        var rules = new RuleSet(new[] { ("Fire", "Ice") });
        rules.RemoveRule("Fire", "Ice");

        Assert.Empty(rules.Rules);
        Assert.Throws<GameException>(() => rules.CheckMove("Fire"));
    }

    [Fact]
    public void RemoveRule_Missing_Throws()
    {
        var rules = new RuleSet();

        Assert.Throws<GameException>(() => rules.RemoveRule("Rock", "Paper"));
    }

    [Fact]
    public void AddRule_Reverse_Throws()
    {
        var rules = new RuleSet();
        Assert.Throws<GameException>(() => rules.AddRule("Rock", "Paper"));
    }

    [Fact]
    public void AddRule_ReverseAfterRemove_Works()
    {
        var rules = new RuleSet();
        rules.RemoveRule("Paper", "Rock");
        rules.AddRule("Rock", "Paper");

        Assert.Equal(1, rules.Compare("Rock", "Paper"));
    }

    [Fact]
    public void Rules_Default_ListsThreeRules()
    {
        var rules = new RuleSet().Rules.ToList();

        Assert.Equal(3, rules.Count);
        Assert.Contains(("Paper", "Rock"), rules);
    }

    [Fact]
    public void Rules_AfterRemove_DoesNotListIt()
    {
        var rules = new RuleSet();
        rules.RemoveRule("Rock", "Scissors");

        Assert.Equal(2, rules.Rules.Count());
        Assert.DoesNotContain(("Rock", "Scissors"), rules.Rules);
    }

    [Fact]
    public void NewRuleSet_FromList_UsesOnlyThoseRules()
    {
        var rules = new RuleSet(new[] { ("Fire", "Ice") });

        Assert.Equal(1, rules.Compare("Fire", "Ice"));
        Assert.Throws<GameException>(() => rules.Compare("Rock", "Paper"));
    }
}
