using ToDoApplication.Dtos.Users;
using ToDoApplication.Entities;
using ToDoApplication.Exceptions;
using ToDoApplication.Interfaces.Repositories;
using ToDoApplication.Interfaces.Services;

namespace ToDoApplication.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<UserDto> GetByIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(userId, cancellationToken);

        return MapToDto(user);
    }

    public async Task<UserDto> UpdateAsync(int userId, UpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(userId, cancellationToken);

        var userName = request.UserName.Trim();
        var email = request.Email.Trim();

        if (await _userRepository.UserNameExistsAsync(userName, userId, cancellationToken))
        {
            throw new ConflictException($"User name '{userName}' is already taken.");
        }

        if (await _userRepository.EmailExistsAsync(email, userId, cancellationToken))
        {
            throw new ConflictException($"Email '{email}' is already registered.");
        }

        user.UserName = userName;
        user.Email = email;

        await _userRepository.UpdateAsync(user, cancellationToken);

        return MapToDto(user);
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(userId, cancellationToken);

        if (!_passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new AuthenticationFailedException("Current password is incorrect.");
        }

        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);

        await _userRepository.UpdateAsync(user, cancellationToken);
    }

    public async Task DeleteAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(userId, cancellationToken);

        await _userRepository.DeleteAsync(user, cancellationToken);
    }

    private async Task<User> GetUserOrThrowAsync(int userId, CancellationToken cancellationToken)
    {
        return await _userRepository.GetByIdAsync(userId, cancellationToken)
               ?? throw new NotFoundException($"User with id {userId} was not found.");
    }

    private static UserDto MapToDto(User user)
    {
        return new UserDto(user.Id, user.UserName, user.Email, user.CreatedAt);
    }
}
