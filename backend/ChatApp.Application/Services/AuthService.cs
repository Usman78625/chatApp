using ChatApp.Application.Common.Interfaces;
using ChatApp.Application.Common.Models;
using ChatApp.Application.DTOs.Auth;
using ChatApp.Application.DTOs.Users;
using ChatApp.Domain.Entities;
using System.Security.Cryptography;
using System.Text;

namespace ChatApp.Application.Services;

public class AuthService : IAuthService
{
    private readonly IAppDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly IPasswordService _passwordService;

    public AuthService(IAppDbContext context, ITokenService tokenService, IPasswordService passwordService)
    {
        _context = context;
        _tokenService = tokenService;
        _passwordService = passwordService;
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request)
    {
        var existingUser = _context.Users.FirstOrDefault(u => u.Email == request.Email || u.Username == request.Username);
        if (existingUser != null)
            return Result<AuthResponse>.BadRequest("Email or username already exists");

        var randomColor = GenerateAvatarColor();
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            PasswordHash = _passwordService.HashPassword(request.Password),
            AvatarColor = randomColor,
            IsOnline = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = _tokenService.GenerateToken(user);
        var userDto = MapToUserDto(user);

        return Result<AuthResponse>.Success(new AuthResponse { Token = token, User = userDto });
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var user = _context.Users.FirstOrDefault(u => u.Email == request.Email);
        if (user == null)
            return Result<AuthResponse>.Unauthorized("Invalid email or password");

        if (!_passwordService.VerifyPassword(request.Password, user.PasswordHash))
            return Result<AuthResponse>.Unauthorized("Invalid email or password");

        var token = _tokenService.GenerateToken(user);
        var userDto = MapToUserDto(user);

        return Result<AuthResponse>.Success(new AuthResponse { Token = token, User = userDto });
    }

    private UserDto MapToUserDto(User user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        AvatarColor = user.AvatarColor,
        IsOnline = user.IsOnline,
        LastSeen = user.LastSeen
    };

    private string GenerateAvatarColor()
    {
        var colors = new[] { "#6366f1", "#f59e0b", "#10b981", "#ef4444", "#3b82f6", "#8b5cf6", "#ec4899", "#f97316" };
        return colors[new Random().Next(colors.Length)];
    }
}
