namespace ChatApp.Application.DTOs.Messages;

public class PagedMessagesResponse
{
    public List<MessageDto> Messages { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
