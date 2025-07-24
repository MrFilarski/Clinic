//
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Clinic.Core.DTOs;
using Clinic.Core.Models;
using Clinic.Data;

namespace Clinic.API.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<UserDto?> GetUserByIdAsync(int userId);
    Task<bool> ConfirmEmailAsync(int userId, string token);
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);

    Task<UserDto?> UpdateProfileAsync(int userId, UpdateProfileDto updateProfileDto);
}
public class AuthService : IAuthService
{
    public Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
        => throw new NotImplementedException();

    public Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        => throw new NotImplementedException();

    public Task<UserDto?> GetUserByIdAsync(int userId)
        => throw new NotImplementedException();

    public Task<bool> ConfirmEmailAsync(int userId, string token)
        => throw new NotImplementedException();

    public Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        => throw new NotImplementedException();

    public Task<UserDto?> UpdateProfileAsync(int userId, UpdateProfileDto updateProfileDto)
        => throw new NotImplementedException();
}

