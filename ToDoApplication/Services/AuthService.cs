using ToDoApplication.Dtos.Auth;
using ToDoApplication.Dtos.Users;
using ToDoApplication.Entities;
using ToDoApplication.Exceptions;
using ToDoApplication.Interfaces.Repositories;
using ToDoApplication.Interfaces.Services;

namespace ToDoApplication.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ITokenRevocationStore _tokenRevocationStore;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        ITokenRevocationStore tokenRevocationStore)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _tokenRevocationStore = tokenRevocationStore;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var userName = request.UserName.Trim();
        var email = request.Email.Trim();

        if (await _userRepository.UserNameExistsAsync(userName, null, cancellationToken))
        {
            throw new ConflictException($"User name '{userName}' is already taken.");
        }

        if (await _userRepository.EmailExistsAsync(email, null, cancellationToken))
        {
            throw new ConflictException($"Email '{email}' is already registered.");
        }

        var user = new User
        {
            UserName = userName,
            Email = email,
            PasswordHash = _passwordHasher.Hash(request.Password)
        };

        await _userRepository.AddAsync(user, cancellationToken);

        return CreateResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email.Trim(), cancellationToken);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new AuthenticationFailedException("Invalid email or password.");
        }

        return CreateResponse(user);
    }

    public Task LogoutAsync(string tokenId, DateTime expiresAt, CancellationToken cancellationToken = default)
    {
        return _tokenRevocationStore.RevokeAsync(tokenId, expiresAt, cancellationToken);
    }

    private AuthResponse CreateResponse(User user)
    {
        var token = _jwtTokenService.CreateToken(user);

        return new AuthResponse(
            token.Value,
            token.ExpiresAt,
            new UserDto(user.Id, user.UserName, user.Email, user.CreatedAt));
    }
}
