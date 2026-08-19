using ToDoApplication.Dtos.Common;
using ToDoApplication.Dtos.Tasks;

namespace ToDoApplication.Interfaces.Services;

public interface ITodoTaskService
{
    Task<PagedResult<TodoTaskDto>> GetPagedAsync(
        int userId,
        TodoTaskQueryParameters parameters,
        CancellationToken cancellationToken = default);

    Task<TodoTaskDto> GetByIdAsync(int userId, int taskId, CancellationToken cancellationToken = default);

    Task<TodoTaskDto> CreateAsync(int userId, CreateTodoTaskRequest request, CancellationToken cancellationToken = default);

    Task<TodoTaskDto> UpdateAsync(int userId, int taskId, UpdateTodoTaskRequest request, CancellationToken cancellationToken = default);

    Task<TodoTaskDto> SetCompletedAsync(int userId, int taskId, bool isCompleted, CancellationToken cancellationToken = default);

    Task DeleteAsync(int userId, int taskId, CancellationToken cancellationToken = default);
}
