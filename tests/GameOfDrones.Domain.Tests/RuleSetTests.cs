namespace GameOfDrones.Domain.Tests;

public sealed class RuleSetTests
{
    [Fact]
    public void Compare_DefaultRules_Works()
    {
        var rules = new RuleSet();

        Assert.Equal(1, rules.Compare("Papel", "Piedra"));
        Assert.Equal(1, rules.Compare("Piedra", "Tijera"));
        Assert.Equal(1, rules.Compare("Tijera", "Papel"));

        Assert.Equal(-1, rules.Compare("Piedra", "Papel"));
        Assert.Equal(0, rules.Compare("piedra", "PIEDRA"));
    }

    [Fact]
    public void AddRule_NewRule_Works()
    {
        var rules = new RuleSet();
        rules.AddRule("Lizard", "Papel");

        Assert.Equal(1, rules.Compare("Lizard", "Papel"));
        Assert.Equal(-1, rules.Compare("Papel", "Lizard"));
    }

    [Fact]
    public void AddRule_SameMove_Throws()
    {
        var rules = new RuleSet();

        Assert.Throws<GameException>(() => rules.AddRule("Piedra", "Piedra"));
    }

    [Fact]
    public void Compare_UnknownMove_Throws()
    {
        var rules = new RuleSet();

        Assert.Throws<GameException>(() => rules.Compare("Spock", "Piedra"));
    }

    [Fact]
    public void Compare_NoRule_ReturnsZero()
    {
        var rules = new RuleSet();
        rules.AddRule("Tijera", "String");
        rules.AddRule("String", "Dog");
        rules.AddRule("Dog", "Papel");

        Assert.Equal(0, rules.Compare("Piedra", "Dog"));
    }

    [Fact]
    public void RemoveRule_Existing_Works()
    {
        var rules = new RuleSet();
        rules.RemoveRule("Tijera", "Papel");

        Assert.Equal(0, rules.Compare("Tijera", "Papel"));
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

        Assert.Throws<GameException>(() => rules.RemoveRule("Piedra", "Papel"));
    }

    [Fact]
    public void AddRule_Reverse_Throws()
    {
        var rules = new RuleSet();
        Assert.Throws<GameException>(() => rules.AddRule("Piedra", "Papel"));
    }

    [Fact]
    public void AddRule_ReverseAfterRemove_Works()
    {
        var rules = new RuleSet();
        rules.RemoveRule("Papel", "Piedra");
        rules.AddRule("Piedra", "Papel");

        Assert.Equal(1, rules.Compare("Piedra", "Papel"));
    }

    [Fact]
    public void Rules_Default_ListsThreeRules()
    {
        var rules = new RuleSet().Rules.ToList();

        Assert.Equal(3, rules.Count);
        Assert.Contains(("Papel", "Piedra"), rules);
    }

    [Fact]
    public void Rules_AfterRemove_DoesNotListIt()
    {
        var rules = new RuleSet();
        rules.RemoveRule("Piedra", "Tijera");

        Assert.Equal(2, rules.Rules.Count());
        Assert.DoesNotContain(("Piedra", "Tijera"), rules.Rules);
    }

    [Fact]
    public void NewRuleSet_FromList_UsesOnlyThoseRules()
    {
        var rules = new RuleSet(new[] { ("Fire", "Ice") });

        Assert.Equal(1, rules.Compare("Fire", "Ice"));
        Assert.Throws<GameException>(() => rules.Compare("Piedra", "Papel"));
    }
}
