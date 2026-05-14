using ChatApp.Application.Common.Interfaces;
using ChatApp.Application.Common.Models;
using ChatApp.Application.DTOs.Users;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Application.Services;

public class UserService : IUserService
{
    private readonly IAppDbContext _context;

    public UserService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<UserDto>> GetUserByIdAsync(Guid userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            return Result<UserDto>.NotFound("User not found");

        return Result<UserDto>.Success(MapToUserDto(user));
    }

    public async Task<Result<List<UserDto>>> SearchUsersAsync(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return Result<List<UserDto>>.Success([]);

        var users = await _context.Users
            .Where(u => u.Username.Contains(username))
            .Take(10)
            .ToListAsync();

        var userDtos = users.Select(MapToUserDto).ToList();
        return Result<List<UserDto>>.Success(userDtos);
    }

    public async Task<Result<List<UserDto>>> GetOnlineUsersAsync()
    {
        var users = await _context.Users
            .Where(u => u.IsOnline)
            .ToListAsync();

        var userDtos = users.Select(MapToUserDto).ToList();
        return Result<List<UserDto>>.Success(userDtos);
    }

    public async Task<Result<List<UserDto>>> GetAllUsersAsync()
    {
        var users = await _context.Users.ToListAsync();
        var userDtos = users.Select(MapToUserDto).ToList();
        return Result<List<UserDto>>.Success(userDtos);
    }

    private UserDto MapToUserDto(ChatApp.Domain.Entities.User user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        AvatarColor = user.AvatarColor,
        IsOnline = user.IsOnline,
        LastSeen = user.LastSeen
    };
}
