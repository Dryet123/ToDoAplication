using Microsoft.EntityFrameworkCore;
using ToDoApplication.Entities;
using ToDoApplication.Interfaces.Repositories;

namespace ToDoApplication.DataAccess.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(ToDoDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Category>> GetByUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await Query()
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Category?> GetByIdForUserAsync(int categoryId, int userId, CancellationToken cancellationToken = default)
    {
        return await Query()
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.UserId == userId, cancellationToken);
    }

    public async Task<Category?> GetWithTasksAsync(int categoryId, int userId, CancellationToken cancellationToken = default)
    {
        return await Query()
            .Include(c => c.Tasks)
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.UserId == userId, cancellationToken);
    }

    public async Task<bool> NameExistsForUserAsync(int userId, string name, int? excludeCategoryId = null, CancellationToken cancellationToken = default)
    {
        return await Query()
            .AnyAsync(
                c => c.UserId == userId && c.Name == name && (excludeCategoryId == null || c.Id != excludeCategoryId),
                cancellationToken);
    }
}
