using System.ComponentModel.DataAnnotations;

namespace Clinic.Core.DTOs;

public class RegisterDto
{
    [Required(ErrorMessage = "Imię jest wymagane")]
    [StringLength(100, ErrorMessage = "Imię nie może być dłuższe niż 100 znaków")]
    public string FirstName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Nazwisko jest wymagane")]
    [StringLength(100, ErrorMessage = "Nazwisko nie może być dłuższe niż 100 znaków")]
    public string LastName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Email jest wymagany")]
    [EmailAddress(ErrorMessage = "Nieprawidłowy format email")]
    public string Email { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Hasło jest wymagane")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Hasło musi mieć minimum 6 znaków")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]", 
        ErrorMessage = "Hasło musi zawierać małą literę, dużą literę, cyfrę i znak specjalny")]
    public string Password { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Potwierdzenie hasła jest wymagane")]
    [Compare("Password", ErrorMessage = "Hasła nie są identyczne")]
    public string ConfirmPassword { get; set; } = string.Empty;
    
    [Phone(ErrorMessage = "Nieprawidłowy format numeru telefonu")]
    public string? PhoneNumber { get; set; }
    
    [Required(ErrorMessage = "Data urodzenia jest wymagana")]
    public DateTime DateOfBirth { get; set; }
    
    [StringLength(11, MinimumLength = 11, ErrorMessage = "PESEL musi mieć 11 cyfr")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "PESEL może zawierać tylko cyfry")]
    public string? PESEL { get; set; }
}

public class LoginDto
{
    [Required(ErrorMessage = "Email jest wymagany")]
    [EmailAddress(ErrorMessage = "Nieprawidłowy format email")]
    public string Email { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Hasło jest wymagane")]
    public string Password { get; set; } = string.Empty;
    
    public bool RememberMe { get; set; } = false;
}

public class UserDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string? PESEL { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool IsEmailConfirmed { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public bool IsActive { get; set; }
}

public class AuthResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Token { get; set; }
    public UserDto? User { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class UpdateProfileDto
{
    [Required(ErrorMessage = "Imię jest wymagane")]
    [StringLength(100, ErrorMessage = "Imię nie może być dłuższe niż 100 znaków")]
    public string FirstName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Nazwisko jest wymagane")]
    [StringLength(100, ErrorMessage = "Nazwisko nie może być dłuższe niż 100 znaków")]
    public string LastName { get; set; } = string.Empty;
    
    [Phone(ErrorMessage = "Nieprawidłowy format numeru telefonu")]
    public string? PhoneNumber { get; set; }
    
    [Required(ErrorMessage = "Data urodzenia jest wymagana")]
    public DateTime DateOfBirth { get; set; }
}

public class ChangePasswordDto
{
    [Required(ErrorMessage = "Aktualne hasło jest wymagane")]
    public string CurrentPassword { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Nowe hasło jest wymagane")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Hasło musi mieć minimum 6 znaków")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]", 
        ErrorMessage = "Hasło musi zawierać małą literę, dużą literę, cyfrę i znak specjalny")]
    public string NewPassword { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Potwierdzenie nowego hasła jest wymagane")]
    [Compare("NewPassword", ErrorMessage = "Hasła nie są identyczne")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
