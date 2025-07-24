using System.Net.Http.Json;
using System.Text.Json;

namespace Clinic.Web.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AuthService> _logger;
    private const string ApiBaseUrl = "http://localhost:5001/api/auth";

    public AuthService(HttpClient httpClient, ILogger<AuthService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<AuthResult> RegisterAsync(RegisterRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync($"{ApiBaseUrl}/register", request);
            var content = await response.Content.ReadAsStringAsync();
            
            if (response.IsSuccessStatusCode)
            {
                var result = JsonSerializer.Deserialize<AuthSuccessResponse>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                return new AuthResult 
                { 
                    Success = true, 
                    Message = result?.Message ?? "Rejestracja zakończona pomyślnie",
                    User = result?.User
                };
            }
            else
            {
                var errorResult = JsonSerializer.Deserialize<AuthErrorResponse>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                return new AuthResult 
                { 
                    Success = false, 
                    Message = errorResult?.Message ?? "Wystąpił błąd podczas rejestracji",
                    Errors = errorResult?.Errors ?? new List<string>()
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Błąd podczas rejestracji");
            return new AuthResult 
            { 
                Success = false, 
                Message = "Wystąpił błąd połączenia z serwerem",
                Errors = new List<string> { ex.Message }
            };
        }
    }

    public async Task<AuthResult> LoginAsync(LoginRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync($"{ApiBaseUrl}/login", request);
            var content = await response.Content.ReadAsStringAsync();
            
            if (response.IsSuccessStatusCode)
            {
                var result = JsonSerializer.Deserialize<AuthSuccessResponse>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                // Zapisz token do localStorage będzie obsługiwane w komponencie
                return new AuthResult 
                { 
                    Success = true, 
                    Message = result?.Message ?? "Logowanie zakończone pomyślnie",
                    Token = result?.Token,
                    User = result?.User
                };
            }
            else
            {
                var errorResult = JsonSerializer.Deserialize<AuthErrorResponse>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                return new AuthResult 
                { 
                    Success = false, 
                    Message = errorResult?.Message ?? "Nieprawidłowy email lub hasło",
                    Errors = errorResult?.Errors ?? new List<string>()
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Błąd podczas logowania");
            return new AuthResult 
            { 
                Success = false, 
                Message = "Wystąpił błąd połączenia z serwerem",
                Errors = new List<string> { ex.Message }
            };
        }
    }
}

// DTOs dla komunikacji z API
public class RegisterRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string? PESEL { get; set; }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; } = false;
}

public class AuthResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Token { get; set; }
    public UserInfo? User { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class AuthSuccessResponse
{
    public string Message { get; set; } = string.Empty;
    public string? Token { get; set; }
    public UserInfo? User { get; set; }
}

public class AuthErrorResponse
{
    public string Message { get; set; } = string.Empty;
    public List<string>? Errors { get; set; }
}

public class UserInfo
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
