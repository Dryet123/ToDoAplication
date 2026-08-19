using ToDoApplication.Dtos.Users;

namespace ToDoApplication.Interfaces.Services;

public interface IUserService
{
    Task<UserDto> GetByIdAsync(int userId, CancellationToken cancellationToken = default);

    Task<UserDto> UpdateAsync(int userId, UpdateUserRequest request, CancellationToken cancellationToken = default);

    Task ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(int userId, CancellationToken cancellationToken = default);
}
