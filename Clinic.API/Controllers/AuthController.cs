using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using Clinic.API.Services;
using Clinic.Core.DTOs;

namespace Clinic.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Aktualizacja profilu zalogowanego użytkownika
    /// </summary>
    /// <param name="updateProfileDto">Nowe dane profilu</param>
    /// <returns>Zaktualizowany profil</returns>
    [HttpPut("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserDto), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<UserDto>> UpdateProfile([FromBody] UpdateProfileDto updateProfileDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userIdClaim = User.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Nieprawidłowy token" });
            }

            var updatedUser = await _authService.UpdateProfileAsync(userId, updateProfileDto);
            if (updatedUser == null)
            {
                return NotFound(new { message = "Użytkownik nie został znaleziony" });
            }

            return Ok(updatedUser);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in UpdateProfile endpoint");
            return StatusCode(500, new { message = "Wystąpił błąd serwera" });
        }
    }

    /// <summary>
    /// Rejestracja nowego użytkownika
    /// </summary>
    /// <param name="registerDto">Dane rejestracyjne</param>
    /// <returns>Rezultat rejestracji</returns>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponseDto), 200)]
    [ProducesResponseType(typeof(AuthResponseDto), 400)]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto registerDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new AuthResponseDto
                {
                    Success = false,
                    Message = "Dane są nieprawidłowe",
                    Errors = errors
                });
            }

            var result = await _authService.RegisterAsync(registerDto);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Register endpoint");
            return StatusCode(500, new AuthResponseDto
            {
                Success = false,
                Message = "Wystąpił błąd serwera",
                Errors = new List<string> { "Błąd wewnętrzny serwera" }
            });
        }
    }

    /// <summary>
    /// Logowanie użytkownika
    /// </summary>
    /// <param name="loginDto">Dane logowania</param>
    /// <returns>Token JWT i dane użytkownika</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), 200)]
    [ProducesResponseType(typeof(AuthResponseDto), 400)]
    [ProducesResponseType(typeof(AuthResponseDto), 401)]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new AuthResponseDto
                {
                    Success = false,
                    Message = "Dane są nieprawidłowe",
                    Errors = errors
                });
            }

            var result = await _authService.LoginAsync(loginDto);

            if (!result.Success)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Login endpoint");
            return StatusCode(500, new AuthResponseDto
            {
                Success = false,
                Message = "Wystąpił błąd serwera",
                Errors = new List<string> { "Błąd wewnętrzny serwera" }
            });
        }
    }

    /// <summary>
    /// Pobieranie danych aktualnie zalogowanego użytkownika
    /// </summary>
    /// <returns>Dane użytkownika</returns>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        try
        {
            var userIdClaim = User.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Nieprawidłowy token" });
            }

            var user = await _authService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new { message = "Użytkownik nie został znaleziony" });
            }

            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetCurrentUser endpoint");
            return StatusCode(500, new { message = "Wystąpił błąd serwera" });
        }
    }

    /// <summary>
    /// Wylogowanie użytkownika (invalidacja tokenu po stronie klienta)
    /// </summary>
    /// <returns>Potwierdzenie wylogowania</returns>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(200)]
    public ActionResult Logout()
    {
        // W przypadku JWT tokenu, wylogowanie odbywa się po stronie klienta
        // poprzez usunięcie tokenu z local storage
        return Ok(new { message = "Wylogowano pomyślnie" });
    }

    /// <summary>
    /// Zmiana hasła użytkownika
    /// </summary>
    /// <param name="changePasswordDto">Dane do zmiany hasła</param>
    /// <returns>Rezultat zmiany hasła</returns>
    [HttpPost("change-password")]
    [Authorize]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<ActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userIdClaim = User.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Nieprawidłowy token" });
            }

            var result = await _authService.ChangePasswordAsync(
                userId, 
                changePasswordDto.CurrentPassword, 
                changePasswordDto.NewPassword);

            if (!result)
            {
                return BadRequest(new { message = "Nieprawidłowe aktualne hasło" });
            }

            return Ok(new { message = "Hasło zostało zmienione pomyślnie" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ChangePassword endpoint");
            return StatusCode(500, new { message = "Wystąpił błąd serwera" });
        }
    }
}

public class ChangePasswordDto
{
    [Required(ErrorMessage = "Aktualne hasło jest wymagane")]
    public string CurrentPassword { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Nowe hasło jest wymagane")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Hasło musi mieć minimum 6 znaków")]
    public string NewPassword { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Potwierdzenie hasła jest wymagane")]
    [Compare("NewPassword", ErrorMessage = "Hasła nie są identyczne")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
