using Microsoft.EntityFrameworkCore;
using ToDoApplication.Entities;
using ToDoApplication.Interfaces.Repositories;

namespace ToDoApplication.DataAccess.Repositories;

public class TodoTaskRepository : Repository<TodoTask>, ITodoTaskRepository
{
    public TodoTaskRepository(ToDoDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<TodoTask>> GetByUserAsync(
        int userId,
        bool? isCompleted = null,
        int? categoryId = null,
        CancellationToken cancellationToken = default)
    {
        var query = Query()
            .Include(t => t.Category)
            .Where(t => t.UserId == userId);

        if (isCompleted.HasValue)
        {
            query = query.Where(t => t.IsCompleted == isCompleted.Value);
        }

        if (categoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == categoryId.Value);
        }

        return await query
            .OrderBy(t => t.IsCompleted)
            .ThenByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<TodoTask> Items, int TotalCount)> SearchAsync(
        int userId,
        string? searchTerm,
        int? categoryId,
        bool? isCompleted,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var query = Query()
            .Include(t => t.Category)
            .Where(t => t.UserId == userId);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(t => t.Title.Contains(term) || (t.Description != null && t.Description.Contains(term)));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == categoryId.Value);
        }

        if (isCompleted.HasValue)
        {
            query = query.Where(t => t.IsCompleted == isCompleted.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(t => t.IsCompleted)
            .ThenByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .ThenByDescending(t => t.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<TodoTask?> GetByIdForUserAsync(int taskId, int userId, CancellationToken cancellationToken = default)
    {
        return await Query()
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId, cancellationToken);
    }

    public async Task<IReadOnlyList<TodoTask>> GetDueBeforeAsync(int userId, DateTime dueDate, CancellationToken cancellationToken = default)
    {
        return await Query()
            .Where(t => t.UserId == userId && !t.IsCompleted && t.DueDate != null && t.DueDate <= dueDate)
            .OrderBy(t => t.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task DetachFromCategoryAsync(int userId, int categoryId, CancellationToken cancellationToken = default)
    {
        await Set
            .Where(t => t.UserId == userId && t.CategoryId == categoryId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.CategoryId, (int?)null), cancellationToken);
    }

    public async Task<int> CountByUserAsync(int userId, bool? isCompleted = null, CancellationToken cancellationToken = default)
    {
        var query = Query().Where(t => t.UserId == userId);

        if (isCompleted.HasValue)
        {
            query = query.Where(t => t.IsCompleted == isCompleted.Value);
        }

        return await query.CountAsync(cancellationToken);
    }
}
