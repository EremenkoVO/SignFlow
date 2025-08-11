using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SignatureFlow.Application.DTOs;
using System.Security.Claims;

namespace SignatureFlow.API.Controllers;

/// <summary>
/// Контроллер для работы с документами
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class DocumentsController : ControllerBase
{
    private readonly ILogger<DocumentsController> _logger;

    /// <summary>
    /// Создает новый экземпляр контроллера документов
    /// </summary>
    /// <param name="logger">Логгер</param>
    public DocumentsController(ILogger<DocumentsController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Получает список документов текущего пользователя
    /// </summary>
    /// <returns>Список документов</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DocumentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetUserDocuments()
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized();

        // TODO: Реализовать получение документов пользователя через сервис
        var documents = new List<DocumentDto>();

        return Ok(documents);
    }

    /// <summary>
    /// Получает документ по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор документа</param>
    /// <returns>Документ</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetDocument(Guid id)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized();

        // TODO: Реализовать получение документа через сервис
        return NotFound();
    }

    /// <summary>
    /// Создает новый документ
    /// </summary>
    /// <param name="request">Данные для создания документа</param>
    /// <returns>Созданный документ</returns>
    [HttpPost]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateDocument([FromForm] CreateDocumentRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // TODO: Реализовать создание документа через сервис
        
        return BadRequest("Not implemented yet");
    }

    /// <summary>
    /// Отправляет документ на подписание
    /// </summary>
    /// <param name="id">Идентификатор документа</param>
    /// <returns>Результат операции</returns>
    [HttpPost("{id:guid}/send-for-signing")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SendForSigning(Guid id)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized();

        // TODO: Реализовать отправку документа на подписание
        
        return NotFound();
    }

    /// <summary>
    /// Архивирует документ
    /// </summary>
    /// <param name="id">Идентификатор документа</param>
    /// <returns>Результат операции</returns>
    [HttpPost("{id:guid}/archive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ArchiveDocument(Guid id)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized();

        // TODO: Реализовать архивирование документа
        
        return Ok();
    }

    /// <summary>
    /// Поиск документов
    /// </summary>
    /// <param name="query">Поисковый запрос</param>
    /// <returns>Список найденных документов</returns>
    [HttpGet("search")]
    [ProducesResponseType(typeof(IEnumerable<DocumentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SearchDocuments([FromQuery] string query)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(query))
            return BadRequest("Поисковый запрос не может быть пустым");

        // TODO: Реализовать поиск документов через сервис
        var documents = new List<DocumentDto>();

        return Ok(documents);
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}

/// <summary>
/// Запрос на создание документа
/// </summary>
public class CreateDocumentRequest
{
    /// <summary>
    /// Название документа
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Описание документа
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Файл документа
    /// </summary>
    public IFormFile File { get; set; } = null!;

    /// <summary>
    /// Дата истечения срока подписания
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
}