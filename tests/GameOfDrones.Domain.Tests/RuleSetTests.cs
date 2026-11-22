using GameOfDrones.Domain;

namespace GameOfDrones.Domain.Tests;

public sealed class RuleSetTests
{
    [Fact]
    public void DefaultRules_ResolveStandardVictoriesAndTies()
    {
        var rules = new RuleSet();

        Assert.Equal(1, rules.CompareMoves("Paper", "Rock"));
        Assert.Equal(1, rules.CompareMoves("Rock", "Scissors"));
        Assert.Equal(1, rules.CompareMoves("Scissors", "Paper"));

        Assert.Equal(-1, rules.CompareMoves("Rock", "Paper"));
        Assert.Equal(0, rules.CompareMoves("rock", "ROCK"));
    }

    [Fact]
    public void AddRule_AllowsNewDynamicRule()
    {
        var rules = new RuleSet();
        rules.AddRule("Lizard", "Paper");

        Assert.Equal(1, rules.CompareMoves("Lizard", "Paper"));
        Assert.Equal(-1, rules.CompareMoves("Paper", "Lizard"));
    }

    [Fact]
    public void AddRule_WhenMoveBeatsItself_ThrowsDomainException()
    {
        var rules = new RuleSet();

        Assert.Throws<DomainException>(() => rules.AddRule("Rock", "Rock"));
    }

    [Fact]
    public void CompareMoves_WhenMoveIsUnknown_ThrowsDomainException()
    {
        var rules = new RuleSet();

        Assert.Throws<DomainException>(() => rules.CompareMoves("Spock", "Rock"));
    }

    [Fact]
    public void CompareMoves_WhenNoRuleConnectsKnownMoves_ReturnsZero()
    {
        var rules = new RuleSet();
        rules.AddRule("Scissors", "String");
        rules.AddRule("String", "Dog");
        rules.AddRule("Dog", "Paper");

        Assert.Equal(0, rules.CompareMoves("Rock", "Dog"));
    }

    [Fact]
    public void RemoveRule_WhenRuleExists_RemovesIt()
    {
        var rules = new RuleSet();
        rules.RemoveRule("Scissors", "Paper");

        Assert.Equal(0, rules.CompareMoves("Scissors", "Paper"));
    }

    [Fact]
    public void RemoveRule_WhenRuleDoesNotExist_ThrowsDomainException()
    {
        var rules = new RuleSet();

        Assert.Throws<DomainException>(() => rules.RemoveRule("Rock", "Paper"));
    }

    [Fact]
    public void AddRule_WhenReverseRuleExists_ThrowsDomainException()
    {
        var rules = new RuleSet();
        Assert.Throws<DomainException>(() => rules.AddRule("Rock", "Paper"));

    }

    [Fact]
    public void AddRule_WhenReverseRuleWasRemoved_AllowsTheNewRule()
    {
        var rules = new RuleSet();
        rules.RemoveRule("Paper", "Rock");
        rules.AddRule("Rock", "Paper");

        Assert.Equal(1, rules.CompareMoves("Rock", "Paper"));

    }
}