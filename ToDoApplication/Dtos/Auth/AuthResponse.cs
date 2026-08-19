using ToDoApplication.Dtos.Users;

namespace ToDoApplication.Dtos.Auth;

public record AuthResponse(string AccessToken, DateTime ExpiresAt, UserDto User);
