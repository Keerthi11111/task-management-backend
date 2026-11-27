using System.ComponentModel.DataAnnotations;
using Day4WebApi.Models;

namespace Day4WebApi.Dtos;

public class TaskCreateDto
{
    [Required(ErrorMessage = "Task title is required.")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "Title must be between 2 and 100 characters.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot be longer than 500 characters.")]
    public string? Description { get; set; }

    [EnumDataType(typeof(TaskPriority), ErrorMessage = "Priority must be Low, Medium or High.")]
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public DateTime? DueDate { get; set; }
}

// Understand the code:
// - [Required] rejects a missing or null title.
// - [StringLength] restricts the title and description length.
// - [EnumDataType] rejects numbers that are not a valid priority (for example 7).
// - Description, Priority and DueDate are optional; Priority defaults to Medium.
// - The client does not send IsCompleted or any dates - the server sets them.
