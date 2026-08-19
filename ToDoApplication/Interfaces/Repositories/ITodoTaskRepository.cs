using ToDoApplication.Entities;

namespace ToDoApplication.Interfaces.Repositories;

public interface ITodoTaskRepository : IRepository<TodoTask>
{
    Task<IReadOnlyList<TodoTask>> GetByUserAsync(
        int userId,
        bool? isCompleted = null,
        int? categoryId = null,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<TodoTask> Items, int TotalCount)> SearchAsync(
        int userId,
        string? searchTerm,
        int? categoryId,
        bool? isCompleted,
        int skip,
        int take,
        CancellationToken cancellationToken = default);

    Task<TodoTask?> GetByIdForUserAsync(int taskId, int userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TodoTask>> GetDueBeforeAsync(int userId, DateTime dueDate, CancellationToken cancellationToken = default);

    Task<int> CountByUserAsync(int userId, bool? isCompleted = null, CancellationToken cancellationToken = default);

    Task DetachFromCategoryAsync(int userId, int categoryId, CancellationToken cancellationToken = default);
}
