using System.ComponentModel.DataAnnotations;
using Day4WebApi.Models;

namespace Day4WebApi.Dtos;

public class TaskUpdateDto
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

    public bool IsCompleted { get; set; }
}
