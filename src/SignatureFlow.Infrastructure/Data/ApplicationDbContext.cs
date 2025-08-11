using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SignatureFlow.Domain.Entities;
using SignatureFlow.Infrastructure.Identity;

namespace SignatureFlow.Infrastructure.Data;

/// <summary>
/// Контекст базы данных приложения
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    /// <summary>
    /// Набор документов
    /// </summary>
    public DbSet<Document> Documents { get; set; } = null!;

    /// <summary>
    /// Набор подписей
    /// </summary>
    public DbSet<Signature> Signatures { get; set; } = null!;

    /// <summary>
    /// Набор рабочих процессов подписания
    /// </summary>
    public DbSet<SigningWorkflow> SigningWorkflows { get; set; } = null!;

    /// <summary>
    /// Набор API ключей
    /// </summary>
    public DbSet<ApiKey> ApiKeys { get; set; } = null!;

    /// <summary>
    /// Набор пользователей системы
    /// </summary>
    public DbSet<User> ApplicationUsers { get; set; } = null!;

    /// <summary>
    /// Создает новый экземпляр контекста базы данных
    /// </summary>
    /// <param name="options">Опции конфигурации контекста</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Конфигурирует модель базы данных
    /// </summary>
    /// <param name="builder">Строитель модели</param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Конфигурация сущности User
        builder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(100);

            entity.OwnsOne(e => e.Email, email =>
            {
                email.Property(e => e.Value)
                    .IsRequired()
                    .HasMaxLength(256)
                    .HasColumnName("Email");
            });

            entity.OwnsOne(e => e.PhoneNumber, phone =>
            {
                phone.Property(p => p.Value)
                    .HasMaxLength(20)
                    .HasColumnName("PhoneNumber");
            });

            entity.Property(e => e.Role)
                .HasConversion<string>()
                .IsRequired();

            entity.HasIndex(e => e.Email.Value)
                .IsUnique();

            entity.HasMany(e => e.CreatedDocuments)
                .WithOne(d => d.CreatedByUser)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.Signatures)
                .WithOne(s => s.SignerUser)
                .HasForeignKey(s => s.SignerUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(e => e.ApiKeys)
                .WithOne(a => a.CreatedByUser)
                .HasForeignKey(a => a.CreatedByUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Конфигурация сущности Document
        builder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.Description)
                .HasMaxLength(2000);

            entity.Property(e => e.FileName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.ContentType)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.FilePath)
                .IsRequired()
                .HasMaxLength(1000);

            entity.Property(e => e.FileHash)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.Status)
                .HasConversion<string>()
                .IsRequired();

            entity.HasMany(e => e.Signatures)
                .WithOne(s => s.Document)
                .HasForeignKey(s => s.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.SigningWorkflows)
                .WithOne(sw => sw.Document)
                .HasForeignKey(sw => sw.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Конфигурация сущности Signature
        builder.Entity<Signature>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.SignerName)
                .IsRequired()
                .HasMaxLength(200);

            entity.OwnsOne(e => e.SignerEmail, email =>
            {
                email.Property(e => e.Value)
                    .IsRequired()
                    .HasMaxLength(256)
                    .HasColumnName("SignerEmail");
            });

            entity.OwnsOne(e => e.SignerPhoneNumber, phone =>
            {
                phone.Property(p => p.Value)
                    .HasMaxLength(20)
                    .HasColumnName("SignerPhoneNumber");
            });

            entity.Property(e => e.SignatureType)
                .HasConversion<string>()
                .IsRequired();

            entity.Property(e => e.Status)
                .HasConversion<string>()
                .IsRequired();

            entity.Property(e => e.SignatureData)
                .HasColumnType("text");

            entity.Property(e => e.SignatureMetadata)
                .HasColumnType("text");

            entity.Property(e => e.RejectionReason)
                .HasMaxLength(1000);

            entity.Property(e => e.SigningToken)
                .HasMaxLength(100);

            entity.HasIndex(e => e.SigningToken)
                .IsUnique()
                .HasFilter("SigningToken IS NOT NULL");
        });

        // Конфигурация сущности SigningWorkflow
        builder.Entity<SigningWorkflow>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Description)
                .HasMaxLength(1000);
        });

        // Конфигурация сущности ApiKey
        builder.Entity<ApiKey>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.KeyValue)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.KeyHash)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.Permissions)
                .HasColumnType("text");

            entity.HasIndex(e => e.KeyHash)
                .IsUnique();
        });
    }
}