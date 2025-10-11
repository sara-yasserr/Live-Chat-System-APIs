using LiveChatSystem.API.DTOs;
using LiveChatSystem.API.Models;
using LiveChatSystem.Domain.Enums;

namespace LiveChatSystem.API.Services.ChatServices
{
    public interface IChatService
    {
        Task<User> RegisterUserAsync(string name, string connectionId, bool isAdmin);
        Task<Message> SendMessageAsync(int senderId, int receiverId, string content, MessageType type, string? fileUrl, string? fileName, long? fileSize);
        Task<Message?> MarkMessageAsSeenAsync(int messageId, int userId);
        Task<List<MessageDto>> GetChatHistoryAsync(int userId1, int userId2);
        Task<List<UserDto>> GetActiveUsersAsync();
        Task UpdateUserActivityAsync(int userId);
        Task DeactivateUserAsync(int userId);
        Task<List<UserDto>> GetUsersWithUnreadCountAsync(int adminId);
    }
}
