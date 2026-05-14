using ChatApp.Application.Common.Models;
using ChatApp.Application.DTOs.Auth;

namespace ChatApp.Application.Common.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request);
    Task<Result<AuthResponse>> LoginAsync(LoginRequest request);
}
