namespace GameOfDrones.Domain;

/// <summary>Error por romper una regla del juego.</summary>
public sealed class GameException : Exception
{
    public GameException(string message) : base(message)
    {
    }
}