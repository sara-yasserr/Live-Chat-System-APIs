using LiveChatSystem.API.Data;
using LiveChatSystem.API.DTOs;
using LiveChatSystem.API.Models;
using LiveChatSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LiveChatSystem.API.Services.ChatServices
{
    public class ChatService : IChatService
    {
        private readonly ChatDbContext _context;

        public ChatService(ChatDbContext context)
        {
            _context = context;
        }

        public async Task<User> RegisterUserAsync(string name, string connectionId, bool isAdmin)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.ConnectionId == connectionId);

            if (existingUser != null)
            {
                existingUser.IsActive = true;
                existingUser.LastActivityTime = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return existingUser;
            }

            var user = new User
            {
                Name = name,
                ConnectionId = connectionId,
                IsAdmin = isAdmin,
                IsActive = true,
                LastActivityTime = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<Message> SendMessageAsync(int senderId, int receiverId, string content, MessageType type, string? fileUrl, string? fileName, long? fileSize)
        {
            var message = new Message
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Content = content,
                Type = type,
                IsSent = true,
                FileUrl = fileUrl,
                FileName = fileName,
                FileSize = fileSize
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            await _context.Entry(message).Reference(m => m.Sender).LoadAsync();
            await _context.Entry(message).Reference(m => m.Receiver).LoadAsync();

            return message;
        }

        public async Task<Message?> MarkMessageAsSeenAsync(int messageId, int userId)
        {
            var message = await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .FirstOrDefaultAsync(m => m.Id == messageId && m.ReceiverId == userId);

            if (message != null && message.SeenAt == null)
            {
                message.SeenAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            return message;
        }

        public async Task<List<MessageDto>> GetChatHistoryAsync(int userId1, int userId2)
        {
            var messages = await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Where(m => m.SenderId == userId1 && m.ReceiverId == userId2 ||
                           m.SenderId == userId2 && m.ReceiverId == userId1)
                .OrderBy(m => m.SentAt)
                .Select(m => new MessageDto
                {
                    Id = m.Id,
                    Content = m.Content,
                    Type = (int)m.Type,
                    SenderId = m.SenderId,
                    SenderName = m.Sender.Name,
                    ReceiverId = m.ReceiverId,
                    ReceiverName = m.Receiver.Name,
                    SentAt = m.SentAt,
                    SeenAt = m.SeenAt,
                    IsSent = m.IsSent,
                    FileUrl = m.FileUrl,
                    FileName = m.FileName,
                    FileSize = m.FileSize
                })
                .ToListAsync();

            return messages;
        }

        public async Task<List<UserDto>> GetActiveUsersAsync()
        {
            var users = await _context.Users
                .Where(u => u.IsActive)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    IsAdmin = u.IsAdmin,
                    IsActive = u.IsActive,
                    LastActivityTime = u.LastActivityTime
                })
                .ToListAsync();

            return users;
        }

        public async Task UpdateUserActivityAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.LastActivityTime = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeactivateUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.IsActive = false;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<UserDto>> GetUsersWithUnreadCountAsync(int adminId)
        {
            var users = await _context.Users
                .Where(u => u.IsActive && !u.IsAdmin)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    IsAdmin = u.IsAdmin,
                    IsActive = u.IsActive,
                    LastActivityTime = u.LastActivityTime,
                    UnreadCount = _context.Messages.Count(m => m.SenderId == u.Id && m.ReceiverId == adminId && m.SeenAt == null)
                })
                .ToListAsync();

            return users;
        }

    }
}

