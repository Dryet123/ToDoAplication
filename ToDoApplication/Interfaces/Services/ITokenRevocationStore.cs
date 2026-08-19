namespace ToDoApplication.Interfaces.Services;

public interface ITokenRevocationStore
{
    Task RevokeAsync(string tokenId, DateTime expiresAt, CancellationToken cancellationToken = default);

    Task<bool> IsRevokedAsync(string tokenId, CancellationToken cancellationToken = default);
}
