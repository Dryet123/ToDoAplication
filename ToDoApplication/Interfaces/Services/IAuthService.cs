using ToDoApplication.Dtos.Auth;

namespace ToDoApplication.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    Task LogoutAsync(string tokenId, DateTime expiresAt, CancellationToken cancellationToken = default);
}
