using Microsoft.EntityFrameworkCore;
using SignatureFlow.Domain.Entities;
using SignatureFlow.Domain.Enums;
using SignatureFlow.Domain.Repositories;
using SignatureFlow.Domain.ValueObjects;
using SignatureFlow.Infrastructure.Data;

namespace SignatureFlow.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория для работы с подписями
/// </summary>
public class SignatureRepository : BaseRepository<Signature>, ISignatureRepository
{
    /// <summary>
    /// Создает новый экземпляр репозитория подписей
    /// </summary>
    /// <param name="context">Контекст базы данных</param>
    public SignatureRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Signature>> GetByDocumentIdAsync(Guid documentId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(s => s.SignerUser)
            .Include(s => s.Document)
            .Where(s => s.DocumentId == documentId)
            .OrderBy(s => s.SigningOrder)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Signature>> GetByUserIdAsync(Guid userId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(s => s.Document)
            .Include(s => s.SignerUser)
            .Where(s => s.SignerUserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Signature?> GetBySigningTokenAsync(string signingToken, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(s => s.Document)
            .Include(s => s.SignerUser)
            .FirstOrDefaultAsync(s => s.SigningToken == signingToken, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Signature>> GetBySignerEmailAsync(Email email, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(s => s.Document)
            .Include(s => s.SignerUser)
            .Where(s => s.SignerEmail.Value == email.Value)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Signature>> GetByStatusAsync(SignatureStatus status, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(s => s.Document)
            .Include(s => s.SignerUser)
            .Where(s => s.Status == status)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Signature>> GetExpiredSignaturesAsync(
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        
        return await DbSet
            .Include(s => s.Document)
            .Include(s => s.SignerUser)
            .Where(s => 
                s.ExpiresAt.HasValue && 
                s.ExpiresAt.Value < now && 
                s.Status == SignatureStatus.Pending)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Signature>> GetNextSignaturesForDocumentAsync(Guid documentId, 
        CancellationToken cancellationToken = default)
    {
        // Получаем информацию о документе и его рабочем процессе
        var document = await Context.Documents
            .Include(d => d.SigningWorkflows)
            .FirstOrDefaultAsync(d => d.Id == documentId, cancellationToken);

        if (document == null)
            return Enumerable.Empty<Signature>();

        var workflow = document.SigningWorkflows.FirstOrDefault();
        var allSignatures = await GetByDocumentIdAsync(documentId, cancellationToken);
        var signaturesList = allSignatures.ToList();

        // Если рабочий процесс последовательный
        if (workflow?.IsSequential == true)
        {
            // Находим следующую неподписанную подпись по порядку
            var nextSignature = signaturesList
                .Where(s => s.Status == SignatureStatus.Pending)
                .OrderBy(s => s.SigningOrder)
                .FirstOrDefault();

            return nextSignature != null ? new[] { nextSignature } : Enumerable.Empty<Signature>();
        }

        // Если рабочий процесс параллельный - возвращаем все неподписанные
        return signaturesList.Where(s => s.Status == SignatureStatus.Pending);
    }
}