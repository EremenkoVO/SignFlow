using NUnit.Framework;
using FluentAssertions;
using SignatureFlow.Domain.Entities;
using SignatureFlow.Domain.ValueObjects;
using SignatureFlow.Domain.Enums;

namespace SignatureFlow.Tests;

/// <summary>
/// Тесты для базовой функциональности домена
/// </summary>
[TestFixture]
public class DomainTests
{
    [Test]
    public void User_ShouldCreateValidUser_WhenValidDataProvided()
    {
        // Arrange
        var firstName = "Иван";
        var lastName = "Петров";
        var email = new Email("ivan.petrov@example.com");
        var phoneNumber = new PhoneNumber("+79991234567");

        // Act
        var user = new User(firstName, lastName, email, phoneNumber);

        // Assert
        user.FirstName.Should().Be(firstName);
        user.LastName.Should().Be(lastName);
        user.Email.Should().Be(email);
        user.PhoneNumber.Should().Be(phoneNumber);
        user.Role.Should().Be(UserRole.User);
        user.IsActive.Should().BeTrue();
        user.FullName.Should().Be("Иван Петров");
    }

    [Test]
    public void Email_ShouldThrowException_WhenInvalidEmailProvided()
    {
        // Arrange
        var invalidEmail = "invalid-email";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Email(invalidEmail));
    }

    [Test]
    public void PhoneNumber_ShouldThrowException_WhenInvalidPhoneProvided()
    {
        // Arrange
        var invalidPhone = "invalid-phone";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new PhoneNumber(invalidPhone));
    }

    [Test]
    public void Document_ShouldCreateDraft_WhenCreated()
    {
        // Arrange
        var title = "Тестовый документ";
        var fileName = "test.pdf";
        var contentType = "application/pdf";
        var fileSize = 1024L;
        var filePath = "/uploads/test.pdf";
        var fileHash = "hash123";
        var createdByUserId = Guid.NewGuid();

        // Act
        var document = new Document(title, fileName, contentType, fileSize, filePath, fileHash, createdByUserId);

        // Assert
        document.Title.Should().Be(title);
        document.Status.Should().Be(DocumentStatus.Draft);
        document.IsCompleted.Should().BeFalse();
        document.IsExpired.Should().BeFalse();
    }

    [Test]
    public void Document_ShouldBeExpired_WhenExpirationDatePassed()
    {
        // Arrange
        var title = "Тестовый документ";
        var fileName = "test.pdf";
        var contentType = "application/pdf";
        var fileSize = 1024L;
        var filePath = "/uploads/test.pdf";
        var fileHash = "hash123";
        var createdByUserId = Guid.NewGuid();
        var expiresAt = DateTime.UtcNow.AddDays(-1); // Вчера

        // Act
        var document = new Document(title, fileName, contentType, fileSize, filePath, fileHash, createdByUserId, expiresAt: expiresAt);

        // Assert
        document.IsExpired.Should().BeTrue();
    }

    [Test]
    public void Signature_ShouldBeExternal_WhenCreatedForExternalUser()
    {
        // Arrange
        var documentId = Guid.NewGuid();
        var signerName = "Внешний пользователь";
        var signerEmail = new Email("external@example.com");
        var signatureType = SignatureType.SimpleElectronic;
        var signingOrder = 1;

        // Act
        var signature = new Signature(documentId, signerName, signerEmail, signatureType, signingOrder);

        // Assert
        signature.IsExternal.Should().BeTrue();
        signature.SigningToken.Should().NotBeNullOrEmpty();
        signature.Status.Should().Be(SignatureStatus.Pending);
    }

    [Test]
    public void Signature_ShouldSign_WhenValidDataProvided()
    {
        // Arrange
        var documentId = Guid.NewGuid();
        var signerUserId = Guid.NewGuid();
        var signatureType = SignatureType.QualifiedElectronic;
        var signingOrder = 1;
        var signature = new Signature(documentId, signerUserId, signatureType, signingOrder);
        var signatureData = "digital-signature-data";
        var metadata = "{ \"ip\": \"127.0.0.1\" }";

        // Act
        signature.Sign(signatureData, metadata);

        // Assert
        signature.Status.Should().Be(SignatureStatus.Signed);
        signature.SignedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Test]
    public void Signature_ShouldThrowException_WhenSigningExpiredSignature()
    {
        // Arrange
        var documentId = Guid.NewGuid();
        var signerUserId = Guid.NewGuid();
        var signatureType = SignatureType.QualifiedElectronic;
        var signingOrder = 1;
        var expiresAt = DateTime.UtcNow.AddDays(-1);
        var signature = new Signature(documentId, signerUserId, signatureType, signingOrder, expiresAt);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => signature.Sign("data"));
    }
}