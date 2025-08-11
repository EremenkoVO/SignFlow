using Microsoft.EntityFrameworkCore;
using SignatureFlow.Domain.Entities;
using SignatureFlow.Domain.Enums;
using SignatureFlow.Domain.Repositories;
using SignatureFlow.Infrastructure.Data;

namespace SignatureFlow.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория для работы с документами
/// </summary>
public class DocumentRepository : BaseRepository<Document>, IDocumentRepository
{
    /// <summary>
    /// Создает новый экземпляр репозитория документов
    /// </summary>
    /// <param name="context">Контекст базы данных</param>
    public DocumentRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Document>> GetByCreatedByUserIdAsync(Guid createdByUserId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(d => d.CreatedByUser)
            .Include(d => d.Signatures)
            .Where(d => d.CreatedByUserId == createdByUserId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Document>> GetByStatusAsync(DocumentStatus status, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(d => d.CreatedByUser)
            .Include(d => d.Signatures)
            .Where(d => d.Status == status)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Document>> GetPendingForUserAsync(Guid userId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(d => d.CreatedByUser)
            .Include(d => d.Signatures)
            .Where(d => d.Signatures.Any(s => 
                s.SignerUserId == userId && 
                s.Status == SignatureStatus.Pending))
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Document>> GetExpiredDocumentsAsync(
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        
        return await DbSet
            .Include(d => d.CreatedByUser)
            .Include(d => d.Signatures)
            .Where(d => 
                d.ExpiresAt.HasValue && 
                d.ExpiresAt.Value < now && 
                d.Status != DocumentStatus.Expired && 
                d.Status != DocumentStatus.FullySignned &&
                d.Status != DocumentStatus.Rejected)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Document>> SearchAsync(string searchTerm, 
        CancellationToken cancellationToken = default)
    {
        var lowerSearchTerm = searchTerm.ToLower();
        
        return await DbSet
            .Include(d => d.CreatedByUser)
            .Include(d => d.Signatures)
            .Where(d => 
                d.Title.ToLower().Contains(lowerSearchTerm) ||
                (d.Description != null && d.Description.ToLower().Contains(lowerSearchTerm)) ||
                d.FileName.ToLower().Contains(lowerSearchTerm))
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Document?> GetWithSignaturesAsync(Guid documentId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(d => d.CreatedByUser)
            .Include(d => d.Signatures)
                .ThenInclude(s => s.SignerUser)
            .Include(d => d.SigningWorkflows)
            .FirstOrDefaultAsync(d => d.Id == documentId, cancellationToken);
    }
}