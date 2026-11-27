using Day4WebApi.Data;
using Day4WebApi.Dtos;
using Day4WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Day4WebApi.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public List<TaskDetailsDto> GetAll()
    {
        return _context.Tasks
            .AsNoTracking()
            .OrderBy(task => task.IsCompleted)
            .ThenByDescending(task => task.Priority)
            .ThenBy(task => task.DueDate == null)
            .ThenBy(task => task.DueDate)
            .AsEnumerable()
            .Select(TaskDetailsDto.FromEntity)
            .ToList();
    }

    public TaskDetailsDto? GetById(int id)
    {
        var task = _context.Tasks
            .AsNoTracking()
            .FirstOrDefault(task => task.Id == id);

        return task == null ? null : TaskDetailsDto.FromEntity(task);
    }

    public TaskDetailsDto Create(TaskCreateDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tasks.Add(task);
        _context.SaveChanges();

        return TaskDetailsDto.FromEntity(task);
    }

    public TaskDetailsDto? Update(int id, TaskUpdateDto dto)
    {
        var task = _context.Tasks.Find(id);

        if (task == null)
        {
            return null;
        }

        // Record when the task was completed, and clear it if it is reopened
        if (dto.IsCompleted && !task.IsCompleted)
        {
            task.CompletedAt = DateTime.UtcNow;
        }
        else if (!dto.IsCompleted)
        {
            task.CompletedAt = null;
        }

        task.Title = dto.Title.Trim();
        task.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
        task.Priority = dto.Priority;
        task.DueDate = dto.DueDate;
        task.IsCompleted = dto.IsCompleted;
        task.UpdatedAt = DateTime.UtcNow;

        _context.SaveChanges();

        return TaskDetailsDto.FromEntity(task);
    }

    public bool Delete(int id)
    {
        var task = _context.Tasks.Find(id);

        if (task == null)
        {
            return false;
        }

        _context.Tasks.Remove(task);
        _context.SaveChanges();

        return true;
    }
}

// What changed?
// - Every method now returns TaskDetailsDto instead of the TaskItem entity.
// - Create sets CreatedAt; Update sets UpdatedAt and manages CompletedAt.
// - GetAll sorts: open tasks first, then High priority first, then by nearest due date.
// - AsEnumerable() switches from SQL to C# before mapping, because FromEntity
//   uses DateTime.UtcNow logic that cannot be translated into SQL.
