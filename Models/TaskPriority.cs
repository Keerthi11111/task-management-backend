namespace Day4WebApi.Models;

public enum TaskPriority
{
    Low = 0,
    Medium = 1,
    High = 2
}

// What does this do?
// - An enum is a fixed list of named values, so a priority can only be Low, Medium or High.
// - EF Core stores it in the database as a number (0, 1, 2).
// - Program.cs tells the JSON serializer to send it as text ("High") instead of a number.
