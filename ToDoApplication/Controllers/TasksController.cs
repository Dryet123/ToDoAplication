using Microsoft.AspNetCore.Mvc;
using ToDoApplication.Dtos.Common;
using ToDoApplication.Dtos.Tasks;
using ToDoApplication.Interfaces.Services;

namespace ToDoApplication.Controllers;

[Route("api/tasks")]
public class TasksController : ApiControllerBase
{
    private readonly ITodoTaskService _taskService;

    public TasksController(ITodoTaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<TodoTaskDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<TodoTaskDto>>> GetPaged(
        [FromQuery] TodoTaskQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        return Ok(await _taskService.GetPagedAsync(CurrentUserId, parameters, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TodoTaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoTaskDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await _taskService.GetByIdAsync(CurrentUserId, id, cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType(typeof(TodoTaskDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoTaskDto>> Create(CreateTodoTaskRequest request, CancellationToken cancellationToken)
    {
        var task = await _taskService.CreateAsync(CurrentUserId, request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TodoTaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoTaskDto>> Update(int id, UpdateTodoTaskRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _taskService.UpdateAsync(CurrentUserId, id, request, cancellationToken));
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(TodoTaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoTaskDto>> UpdateStatus(int id, UpdateTodoTaskStatusRequest request, CancellationToken cancellationToken)
    {
        var isCompleted = request.IsCompleted ?? false;

        return Ok(await _taskService.SetCompletedAsync(CurrentUserId, id, isCompleted, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _taskService.DeleteAsync(CurrentUserId, id, cancellationToken);

        return NoContent();
    }
}
