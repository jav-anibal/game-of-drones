namespace GameOfDrones.Api;

// Cuerpo JSON que recibe POST /matches/{id}/moves.
public record PlayMoveRequest(string Move);