using Day4WebApi.Dtos;
using Day4WebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Day4WebApi.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    // GET: api/tasks
    [HttpGet]
    public ActionResult<List<TaskDetailsDto>> GetAll()
    {
        return Ok(_taskService.GetAll());
    }

    // GET: api/tasks/1
    [HttpGet("{id:int}")]
    public ActionResult<TaskDetailsDto> GetById(int id)
    {
        var task = _taskService.GetById(id);

        if (task == null)
        {
            return NotFound(new { message = "Task not found." });
        }

        return Ok(task);
    }

    // POST: api/tasks
    [HttpPost]
    public ActionResult<TaskDetailsDto> Create(TaskCreateDto dto)
    {
        var task = _taskService.Create(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = task.Id },
            task
        );
    }

    // PUT: api/tasks/1
    [HttpPut("{id:int}")]
    public ActionResult<TaskDetailsDto> Update(int id, TaskUpdateDto dto)
    {
        var task = _taskService.Update(id, dto);

        if (task == null)
        {
            return NotFound(new { message = "Task not found." });
        }

        return Ok(task);
    }

    // DELETE: api/tasks/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _taskService.Delete(id);

        if (!deleted)
        {
            return NotFound(new { message = "Task not found." });
        }

        return NoContent();
    }
}