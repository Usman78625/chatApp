using ChatApp.Application.Common.Models;
using ChatApp.Application.DTOs.Messages;

namespace ChatApp.Application.Common.Interfaces;

public interface IMessageService
{
    Task<Result<PagedMessagesResponse>> GetDirectMessagesAsync(Guid userId, Guid otherUserId, int page = 1, int pageSize = 50);
    Task<Result<PagedMessagesResponse>> GetGroupMessagesAsync(Guid groupId, int page = 1, int pageSize = 50);
    Task<Result<bool>> DeleteMessageAsync(Guid messageId, Guid userId);
}
