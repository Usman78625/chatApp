using ChatApp.Application.Common.Models;
using ChatApp.Application.DTOs.Users;

namespace ChatApp.Application.Common.Interfaces;

public interface IUserService
{
    Task<Result<UserDto>> GetUserByIdAsync(Guid userId);
    Task<Result<List<UserDto>>> SearchUsersAsync(string username);
    Task<Result<List<UserDto>>> GetOnlineUsersAsync();
    Task<Result<List<UserDto>>> GetAllUsersAsync();
}
