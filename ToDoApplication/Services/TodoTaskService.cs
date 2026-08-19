using ToDoApplication.Dtos.Common;
using ToDoApplication.Dtos.Tasks;
using ToDoApplication.Entities;
using ToDoApplication.Exceptions;
using ToDoApplication.Interfaces.Repositories;
using ToDoApplication.Interfaces.Services;

namespace ToDoApplication.Services;

public class TodoTaskService : ITodoTaskService
{
    private readonly ITodoTaskRepository _taskRepository;
    private readonly ICategoryRepository _categoryRepository;

    public TodoTaskService(ITodoTaskRepository taskRepository, ICategoryRepository categoryRepository)
    {
        _taskRepository = taskRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<PagedResult<TodoTaskDto>> GetPagedAsync(
        int userId,
        TodoTaskQueryParameters parameters,
        CancellationToken cancellationToken = default)
    {
        var skip = (parameters.Page - 1) * parameters.PageSize;

        var (items, totalCount) = await _taskRepository.SearchAsync(
            userId,
            parameters.Search,
            parameters.CategoryId,
            parameters.IsCompleted,
            skip,
            parameters.PageSize,
            cancellationToken);

        return new PagedResult<TodoTaskDto>(
            items.Select(MapToDto).ToList(),
            parameters.Page,
            parameters.PageSize,
            totalCount);
    }

    public async Task<TodoTaskDto> GetByIdAsync(int userId, int taskId, CancellationToken cancellationToken = default)
    {
        var task = await GetTaskOrThrowAsync(userId, taskId, cancellationToken);

        return MapToDto(task);
    }

    public async Task<TodoTaskDto> CreateAsync(int userId, CreateTodoTaskRequest request, CancellationToken cancellationToken = default)
    {
        var category = await ResolveCategoryAsync(userId, request.CategoryId, cancellationToken);

        var task = new TodoTask
        {
            Title = request.Title.Trim(),
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            UserId = userId,
            CategoryId = category?.Id
        };

        await _taskRepository.AddAsync(task, cancellationToken);

        return MapToDto(task, category?.Name);
    }

    public async Task<TodoTaskDto> UpdateAsync(int userId, int taskId, UpdateTodoTaskRequest request, CancellationToken cancellationToken = default)
    {
        var task = await GetTaskOrThrowAsync(userId, taskId, cancellationToken);
        var category = await ResolveCategoryAsync(userId, request.CategoryId, cancellationToken);

        task.Title = request.Title.Trim();
        task.Description = request.Description;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;
        task.CategoryId = category?.Id;
        task.Category = null;

        await _taskRepository.UpdateAsync(task, cancellationToken);

        return MapToDto(task, category?.Name);
    }

    public async Task<TodoTaskDto> SetCompletedAsync(int userId, int taskId, bool isCompleted, CancellationToken cancellationToken = default)
    {
        var task = await GetTaskOrThrowAsync(userId, taskId, cancellationToken);

        if (task.IsCompleted != isCompleted)
        {
            task.IsCompleted = isCompleted;
            task.CompletedAt = isCompleted ? DateTime.UtcNow : null;

            await _taskRepository.UpdateAsync(task, cancellationToken);
        }

        return MapToDto(task);
    }

    public async Task DeleteAsync(int userId, int taskId, CancellationToken cancellationToken = default)
    {
        var task = await GetTaskOrThrowAsync(userId, taskId, cancellationToken);

        await _taskRepository.DeleteAsync(task, cancellationToken);
    }

    private async Task<TodoTask> GetTaskOrThrowAsync(int userId, int taskId, CancellationToken cancellationToken)
    {
        return await _taskRepository.GetByIdForUserAsync(taskId, userId, cancellationToken)
               ?? throw new NotFoundException($"Task with id {taskId} was not found.");
    }

    private async Task<Category?> ResolveCategoryAsync(int userId, int? categoryId, CancellationToken cancellationToken)
    {
        if (!categoryId.HasValue)
        {
            return null;
        }

        return await _categoryRepository.GetByIdForUserAsync(categoryId.Value, userId, cancellationToken)
               ?? throw new NotFoundException($"Category with id {categoryId.Value} was not found.");
    }

    private static TodoTaskDto MapToDto(TodoTask task)
    {
        return MapToDto(task, task.Category?.Name);
    }

    private static TodoTaskDto MapToDto(TodoTask task, string? categoryName)
    {
        return new TodoTaskDto(
            task.Id,
            task.Title,
            task.Description,
            task.IsCompleted,
            task.Priority,
            task.CreatedAt,
            task.DueDate,
            task.CompletedAt,
            task.CategoryId,
            categoryName);
    }
}
