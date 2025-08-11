using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SignatureFlow.Infrastructure.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SignatureFlow.API.Controllers;

/// <summary>
/// Контроллер для аутентификации и авторизации пользователей
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthController> _logger;

    /// <summary>
    /// Создает новый экземпляр контроллера аутентификации
    /// </summary>
    /// <param name="userManager">Менеджер пользователей</param>
    /// <param name="signInManager">Менеджер входа в систему</param>
    /// <param name="configuration">Конфигурация приложения</param>
    /// <param name="logger">Логгер</param>
    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IConfiguration configuration,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Регистрирует нового пользователя в системе
    /// </summary>
    /// <param name="request">Данные для регистрации</param>
    /// <returns>Результат регистрации</returns>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ErrorResponse("Неверные данные для регистрации", ModelState));

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            return BadRequest(new ErrorResponse("Ошибка при создании пользователя", 
                result.Errors.ToDictionary(e => e.Code, e => e.Description)));
        }

        // Назначение роли по умолчанию
        await _userManager.AddToRoleAsync(user, "User");

        var token = GenerateJwtToken(user);
        
        _logger.LogInformation("Пользователь {Email} успешно зарегистрирован", request.Email);

        return Ok(new AuthResponse
        {
            Token = token,
            User = new UserInfo
            {
                Id = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Roles = new[] { "User" }
            }
        });
    }

    /// <summary>
    /// Выполняет вход пользователя в систему
    /// </summary>
    /// <param name="request">Данные для входа</param>
    /// <returns>Результат входа</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ErrorResponse("Неверные данные для входа", ModelState));

        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null || !user.IsActive)
        {
            return BadRequest(new ErrorResponse("Неверный email или пароль"));
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            if (result.IsLockedOut)
                return BadRequest(new ErrorResponse("Аккаунт заблокирован. Попробуйте позже."));
            
            return BadRequest(new ErrorResponse("Неверный email или пароль"));
        }

        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        var roles = await _userManager.GetRolesAsync(user);
        var token = GenerateJwtToken(user, roles);

        _logger.LogInformation("Пользователь {Email} успешно вошел в систему", request.Email);

        return Ok(new AuthResponse
        {
            Token = token,
            User = new UserInfo
            {
                Id = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Roles = roles.ToArray()
            }
        });
    }

    /// <summary>
    /// Получает информацию о текущем пользователе
    /// </summary>
    /// <returns>Информация о пользователе</returns>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserInfo), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return Unauthorized();

        var roles = await _userManager.GetRolesAsync(user);

        return Ok(new UserInfo
        {
            Id = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = roles.ToArray()
        });
    }

    /// <summary>
    /// Выполняет выход пользователя из системы
    /// </summary>
    /// <returns>Результат выхода</returns>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return Ok(new { message = "Успешный выход из системы" });
    }

    private string GenerateJwtToken(ApplicationUser user, IList<string>? roles = null)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.Name, user.FullName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        if (roles != null)
        {
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        }

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                int.Parse(_configuration["Jwt:AccessTokenExpirationMinutes"]!)),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

/// <summary>
/// Запрос на регистрацию пользователя
/// </summary>
public class RegisterRequest
{
    /// <summary>
    /// Email адрес пользователя
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Пароль пользователя
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Имя пользователя
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Фамилия пользователя
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Номер телефона пользователя
    /// </summary>
    public string? PhoneNumber { get; set; }
}

/// <summary>
/// Запрос на вход в систему
/// </summary>
public class LoginRequest
{
    /// <summary>
    /// Email адрес пользователя
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Пароль пользователя
    /// </summary>
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Ответ на успешную аутентификацию
/// </summary>
public class AuthResponse
{
    /// <summary>
    /// JWT токен доступа
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Информация о пользователе
    /// </summary>
    public UserInfo User { get; set; } = null!;
}

/// <summary>
/// Информация о пользователе
/// </summary>
public class UserInfo
{
    /// <summary>
    /// Идентификатор пользователя
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Email адрес пользователя
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Имя пользователя
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Фамилия пользователя
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Роли пользователя
    /// </summary>
    public string[] Roles { get; set; } = Array.Empty<string>();
}

/// <summary>
/// Ответ с ошибкой
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// Сообщение об ошибке
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// Детали ошибки
    /// </summary>
    public object? Details { get; set; }

    /// <summary>
    /// Создает новый экземпляр ответа с ошибкой
    /// </summary>
    /// <param name="message">Сообщение об ошибке</param>
    /// <param name="details">Детали ошибки</param>
    public ErrorResponse(string message, object? details = null)
    {
        Message = message;
        Details = details;
    }
}