using Microsoft.EntityFrameworkCore;
using ToDoApplication.Entities;
using ToDoApplication.Interfaces.Repositories;

namespace ToDoApplication.DataAccess.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ToDoDbContext context) : base(context)
    {
    }

    public override async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Query()
            .OrderBy(u => u.UserName)
            .ToListAsync(cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await Query().FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
    {
        return await Query().FirstOrDefaultAsync(u => u.UserName == userName, cancellationToken);
    }

    public async Task<User?> GetWithCategoriesAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await Query()
            .Include(u => u.Categories)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeUserId = null, CancellationToken cancellationToken = default)
    {
        return await Query()
            .AnyAsync(u => u.Email == email && (excludeUserId == null || u.Id != excludeUserId), cancellationToken);
    }

    public async Task<bool> UserNameExistsAsync(string userName, int? excludeUserId = null, CancellationToken cancellationToken = default)
    {
        return await Query()
            .AnyAsync(u => u.UserName == userName && (excludeUserId == null || u.Id != excludeUserId), cancellationToken);
    }
}
