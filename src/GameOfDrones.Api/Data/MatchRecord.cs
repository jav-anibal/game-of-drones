namespace GameOfDrones.Api.Data;

public class MatchRecord
{
    public int Id { get; set; }

    public string Player1Name { get; set; } = "";

    public string Player2Name { get; set; } = "";

    public string WinnerName { get; set; } = "";

    public DateTime FinishedAt { get; set; }
}
