namespace Day4WebApi.Models;

public class TaskItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public DateTime? DueDate { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? CompletedAt { get; set; }
}

// Understand the new fields:
// - Description is optional (string?), so old tasks without one still work.
// - DueDate, UpdatedAt and CompletedAt are nullable (DateTime?) because they may not have a value yet.
// - CreatedAt, UpdatedAt and CompletedAt are set by the server, never by the client.
// - The server stores these timestamps in UTC so they are correct in every time zone.
