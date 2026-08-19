using Microsoft.Extensions.Caching.Memory;
using ToDoApplication.Interfaces.Services;

namespace ToDoApplication.Services;

public class InMemoryTokenRevocationStore : ITokenRevocationStore
{
    private const string KeyPrefix = "revoked-token:";

    private readonly IMemoryCache _cache;

    public InMemoryTokenRevocationStore(IMemoryCache cache)
    {
        _cache = cache;
    }

    public Task RevokeAsync(string tokenId, DateTime expiresAt, CancellationToken cancellationToken = default)
    {
        if (expiresAt > DateTime.UtcNow)
        {
            _cache.Set(BuildKey(tokenId), true, new DateTimeOffset(expiresAt, TimeSpan.Zero));
        }

        return Task.CompletedTask;
    }

    public Task<bool> IsRevokedAsync(string tokenId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_cache.TryGetValue(BuildKey(tokenId), out _));
    }

    private static string BuildKey(string tokenId)
    {
        return KeyPrefix + tokenId;
    }
}
