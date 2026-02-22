using Microsoft.AspNetCore.Mvc;
using TaskApi.Common;
using TaskApi.DTOs;
using TaskApi.Services;

namespace TaskApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskService taskService, ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    /// <summary>GET api/tasks/summary - Get task counts for dashboard.</summary>
    [Route("summary")]
    [HttpGet]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken = default)
    {
        try
        {
            var summary = await _taskService.GetSummaryAsync(cancellationToken);
            return this.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetSummary");
            throw;
        }
    }

    /// <summary>GET api/tasks - Get all tasks with pagination and filters.</summary>
    [Route("")]
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTitle = null,
        [FromQuery] TaskStatusDto? status = null,
        [FromQuery] DateTime? dueDateFrom = null,
        [FromQuery] DateTime? dueDateTo = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = new TaskQueryDto
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTitle = searchTitle,
                Status = status,
                DueDateFrom = dueDateFrom,
                DueDateTo = dueDateTo
            };

            var result = await _taskService.GetPagedAsync(query, cancellationToken);
            return this.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetAll");
            throw;
        }
    }

    /// <summary>GET api/tasks/{id} - Get task by id.</summary>
    [Route("{id:int}")]
    [HttpGet]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var task = await _taskService.GetByIdAsync(id, cancellationToken);
            if (task == null)
                return this.NotFoundResult("Task not found.");

            return this.Success(task);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetById for Id {TaskId}", id);
            throw;
        }
    }

    /// <summary>POST api/tasks - Create a new task.</summary>
    [Route("")]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] TaskCreateDto dto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var created = await _taskService.CreateAsync(dto, cancellationToken);
            _logger.LogInformation("Task created with Id {TaskId}", created.Id);
            return this.SuccessCreated(created, nameof(GetById), new { id = created.Id }, "Task created.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Create");
            throw;
        }
    }

    /// <summary>PUT api/tasks/{id} - Update an existing task.</summary>
    [Route("{id:int}")]
    [HttpPut]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] TaskUpdateDto dto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var updated = await _taskService.UpdateAsync(id, dto, cancellationToken);
            if (updated == null)
                return this.NotFoundResult("Task not found.");

            _logger.LogInformation("Task {TaskId} updated", id);
            return this.Success(updated, "Task updated.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Update for Id {TaskId}", id);
            throw;
        }
    }

    /// <summary>DELETE api/tasks/{id} - Delete a task.</summary>
    [Route("{id:int}")]
    [HttpDelete]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var deleted = await _taskService.DeleteAsync(id, cancellationToken);
            if (!deleted)
                return this.NotFoundResult("Task not found.");

            _logger.LogInformation("Task {TaskId} deleted", id);
            return this.SuccessMessage("Task deleted.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Delete for Id {TaskId}", id);
            throw;
        }
    }
}
