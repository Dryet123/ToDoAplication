namespace ToDoApplication.Dtos.Auth;

public record AccessToken(string Value, DateTime ExpiresAt);
