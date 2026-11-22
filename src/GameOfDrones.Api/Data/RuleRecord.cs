namespace GameOfDrones.Api.Data;

public class RuleRecord
{
    public int Id { get; set; }
    public string Winner { get; set; } = "";
    public string Loser { get; set; } = "";
}