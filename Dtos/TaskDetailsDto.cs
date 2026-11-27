using Day4WebApi.Models;

namespace Day4WebApi.Dtos;

public class TaskDetailsDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public TaskPriority Priority { get; set; }

    public DateTime? DueDate { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    // Calculated fields - not stored in the database
    public string Status { get; set; } = string.Empty;

    public bool IsOverdue { get; set; }

    public int? DaysUntilDue { get; set; }

    public static TaskDetailsDto FromEntity(TaskItem task)
    {
        var today = DateTime.UtcNow.Date;
        int? daysUntilDue = task.DueDate.HasValue
            ? (task.DueDate.Value.Date - today).Days
            : null;
        var isOverdue = !task.IsCompleted && daysUntilDue < 0;

        return new TaskDetailsDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            DueDate = task.DueDate,
            IsCompleted = task.IsCompleted,
            CreatedAt = AsUtc(task.CreatedAt),
            UpdatedAt = task.UpdatedAt.HasValue ? AsUtc(task.UpdatedAt.Value) : null,
            CompletedAt = task.CompletedAt.HasValue ? AsUtc(task.CompletedAt.Value) : null,
            IsOverdue = isOverdue,
            DaysUntilDue = task.IsCompleted ? null : daysUntilDue,
            Status = task.IsCompleted ? "Completed"
                : isOverdue ? "Overdue"
                : daysUntilDue == 0 ? "Due today"
                : "Pending"
        };
    }

    // SQLite does not remember that a date is UTC. Marking it as UTC makes the JSON
    // end with "Z", so the browser converts it to the user's local time correctly.
    private static DateTime AsUtc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);
}

// Why a separate response DTO?
// - The API no longer returns the database entity (TaskItem) directly.
// - We control exactly what the client sees, and can add calculated fields
//   (Status, IsOverdue, DaysUntilDue) that the details page can display.
// - FromEntity converts (maps) a TaskItem into a TaskDetailsDto in one place.
