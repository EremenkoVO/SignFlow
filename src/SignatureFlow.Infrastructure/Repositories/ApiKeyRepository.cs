using Microsoft.EntityFrameworkCore;
using SignatureFlow.Domain.Entities;
using SignatureFlow.Domain.Repositories;
using SignatureFlow.Infrastructure.Data;

namespace SignatureFlow.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория для работы с API ключами
/// </summary>
public class ApiKeyRepository : BaseRepository<ApiKey>, IApiKeyRepository
{
    /// <summary>
    /// Создает новый экземпляр репозитория API ключей
    /// </summary>
    /// <param name="context">Контекст базы данных</param>
    public ApiKeyRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<ApiKey?> GetByKeyHashAsync(string keyHash, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(a => a.CreatedByUser)
            .FirstOrDefaultAsync(a => a.KeyHash == keyHash, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ApiKey>> GetByUserIdAsync(Guid userId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(a => a.CreatedByUser)
            .Where(a => a.CreatedByUserId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ApiKey>> GetActiveByUserIdAsync(Guid userId, 
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        
        return await DbSet
            .Include(a => a.CreatedByUser)
            .Where(a => 
                a.CreatedByUserId == userId && 
                a.IsActive && 
                (!a.ExpiresAt.HasValue || a.ExpiresAt.Value > now))
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ApiKey>> GetExpiredKeysAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        
        return await DbSet
            .Include(a => a.CreatedByUser)
            .Where(a => 
                a.ExpiresAt.HasValue && 
                a.ExpiresAt.Value < now && 
                a.IsActive)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsValidKeyAsync(string keyHash, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        
        return await DbSet
            .AnyAsync(a => 
                a.KeyHash == keyHash && 
                a.IsActive && 
                (!a.ExpiresAt.HasValue || a.ExpiresAt.Value > now), 
                cancellationToken);
    }
}