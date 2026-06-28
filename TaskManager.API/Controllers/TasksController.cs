using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.API.DTOs;
using TaskManager.API.Services;
using TaskManager.Shared.Models;
using TaskStatus = TaskManager.Shared.Models.TaskStatus;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/tasks")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>List all tasks with optional filtering by status and/or priority.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] TaskStatus? status,
        [FromQuery] TaskPriority? priority)
    {
        var tasks = await _taskService.GetAllTasksAsync(status, priority);
        return Ok(tasks);
    }

    /// <summary>Get a summary: count of tasks grouped by status and priority (raw SQL).</summary>
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var summary = await _taskService.GetSummaryAsync();
        return Ok(summary);
    }

    /// <summary>Get a single task by ID.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);
        if (task == null) return NotFound(new { message = $"Task {id} not found" });
        return Ok(task);
    }

    /// <summary>Create a new task.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = await _taskService.CreateTaskAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Update an existing task.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = await _taskService.UpdateTaskAsync(id, dto);
        if (updated == null) return NotFound(new { message = $"Task {id} not found" });
        return Ok(updated);
    }

    /// <summary>Soft-delete a task (marks IsDeleted = true).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _taskService.SoftDeleteTaskAsync(id);
        if (!deleted) return NotFound(new { message = $"Task {id} not found" });
        return NoContent();
    }
}
