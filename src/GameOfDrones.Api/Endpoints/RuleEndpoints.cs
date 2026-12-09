using GameOfDrones.Api.Contracts;
using GameOfDrones.Domain;

namespace GameOfDrones.Api.Endpoints;

public static class RuleEndpoints
{
    public static void MapRuleEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/rules", GetRules);
        app.MapPost("/rules", AddRule);
        app.MapDelete("/rules", RemoveRule);
    }

    private static IEnumerable<RuleDto> GetRules(RuleSet rules)
    {
        return rules.Rules.Select(rule => new RuleDto(rule.Winner, rule.Loser));
    }

    private static IResult AddRule(RuleDto rule, RuleSet rules)
    {
        rules.AddRule(rule.Winner, rule.Loser);

        return Results.Created("/rules", rule);
    }

    // DELETE /rules?winner=Rock&loser=Scissors
    private static IResult RemoveRule(string winner, string loser, RuleSet rules)
    {
        rules.RemoveRule(winner, loser);

        return Results.NoContent();
    }
}
