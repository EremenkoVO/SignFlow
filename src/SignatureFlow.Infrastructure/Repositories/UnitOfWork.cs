using Microsoft.EntityFrameworkCore.Storage;
using SignatureFlow.Domain.Repositories;
using SignatureFlow.Infrastructure.Data;

namespace SignatureFlow.Infrastructure.Repositories;

/// <summary>
/// Реализация Unit of Work для управления транзакциями
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    /// <summary>
    /// Репозиторий пользователей
    /// </summary>
    public IUserRepository Users { get; }

    /// <summary>
    /// Репозиторий документов
    /// </summary>
    public IDocumentRepository Documents { get; }

    /// <summary>
    /// Репозиторий подписей
    /// </summary>
    public ISignatureRepository Signatures { get; }

    /// <summary>
    /// Репозиторий API ключей
    /// </summary>
    public IApiKeyRepository ApiKeys { get; }

    /// <summary>
    /// Создает новый экземпляр Unit of Work
    /// </summary>
    /// <param name="context">Контекст базы данных</param>
    /// <param name="users">Репозиторий пользователей</param>
    /// <param name="documents">Репозиторий документов</param>
    /// <param name="signatures">Репозиторий подписей</param>
    /// <param name="apiKeys">Репозиторий API ключей</param>
    public UnitOfWork(
        ApplicationDbContext context,
        IUserRepository users,
        IDocumentRepository documents,
        ISignatureRepository signatures,
        IApiKeyRepository apiKeys)
    {
        _context = context;
        Users = users;
        Documents = documents;
        Signatures = signatures;
        ApiKeys = apiKeys;
    }

    /// <inheritdoc />
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <inheritdoc />
    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <summary>
    /// Освобождает ресурсы
    /// </summary>
    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}