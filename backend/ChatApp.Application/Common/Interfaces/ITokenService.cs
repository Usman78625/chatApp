using ChatApp.Domain.Entities;

namespace ChatApp.Application.Common.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}
