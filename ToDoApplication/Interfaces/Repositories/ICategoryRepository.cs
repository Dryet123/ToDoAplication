using ToDoApplication.Entities;

namespace ToDoApplication.Interfaces.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<IReadOnlyList<Category>> GetByUserAsync(int userId, CancellationToken cancellationToken = default);

    Task<Category?> GetByIdForUserAsync(int categoryId, int userId, CancellationToken cancellationToken = default);

    Task<Category?> GetWithTasksAsync(int categoryId, int userId, CancellationToken cancellationToken = default);

    Task<bool> NameExistsForUserAsync(int userId, string name, int? excludeCategoryId = null, CancellationToken cancellationToken = default);
}
