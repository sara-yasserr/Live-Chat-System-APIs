using LiveChatSystem.API.DTOs;
using LiveChatSystem.API.Services.ChatServices;
using LiveChatSystem.API.Services.UserConnection;
using LiveChatSystem.Domain.Enums;
using Microsoft.AspNetCore.SignalR;

namespace LiveChatSystem.API.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;
        private readonly IUserConnectionService _userConnectionService;

        public ChatHub(IChatService chatService, IUserConnectionService userConnectionService)
        {
            _chatService = chatService;
            _userConnectionService = userConnectionService;
        }

        public async Task RegisterUser(string userName, bool isAdmin)
        {
            var user = await _chatService.RegisterUserAsync(userName, Context.ConnectionId, isAdmin);
            _userConnectionService.AddConnection(user.Id, Context.ConnectionId);

            await Clients.Caller.SendAsync("UserRegistered", new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                IsAdmin = user.IsAdmin,
                IsActive = user.IsActive,
                LastActivityTime = user.LastActivityTime
            });

            var activeUsers = await _chatService.GetActiveUsersAsync();
            await Clients.All.SendAsync("ActiveUsersUpdated", activeUsers);
        }

        public async Task SendMessage(SendMessageDto messageDto)
        {
            var senderId = _userConnectionService.GetUserId(Context.ConnectionId);
            if (senderId == null) return;

            var message = await _chatService.SendMessageAsync(
                senderId.Value,
                messageDto.ReceiverId,
                messageDto.Content,
                (MessageType)messageDto.MessageType,
                messageDto.FileUrl,
                messageDto.FileName,
                messageDto.FileSize
            );

            var messageResult = new MessageDto
            {
                Id = message.Id,
                Content = message.Content,
                Type = (int)message.Type,
                SenderId = message.SenderId,
                SenderName = message.Sender.Name,
                ReceiverId = message.ReceiverId,
                ReceiverName = message.Receiver.Name,
                SentAt = message.SentAt,
                SeenAt = message.SeenAt,
                IsSent = message.IsSent,
                FileUrl = message.FileUrl,
                FileName = message.FileName,
                FileSize = message.FileSize
            };

            var receiverConnectionId = _userConnectionService.GetConnectionId(messageDto.ReceiverId);
            if (receiverConnectionId != null)
            {
                await Clients.Client(receiverConnectionId).SendAsync("ReceiveMessage", messageResult);
            }

            await Clients.Caller.SendAsync("MessageSent", messageResult);
            await _chatService.UpdateUserActivityAsync(senderId.Value);
        }

        public async Task MarkMessageAsSeen(int messageId)
        {
            var userId = _userConnectionService.GetUserId(Context.ConnectionId);
            if (userId == null) return;

            var message = await _chatService.MarkMessageAsSeenAsync(messageId, userId.Value);
            if (message != null)
            {
                var senderConnectionId = _userConnectionService.GetConnectionId(message.SenderId);
                if (senderConnectionId != null)
                {
                    await Clients.Client(senderConnectionId).SendAsync("MessageSeen", messageId, message.SeenAt);
                }
            }
        }

        public async Task GetChatHistory(int otherUserId)
        {
            var userId = _userConnectionService.GetUserId(Context.ConnectionId);
            if (userId == null) return;

            var messages = await _chatService.GetChatHistoryAsync(userId.Value, otherUserId);
            await Clients.Caller.SendAsync("ChatHistory", messages);
        }

        public async Task UpdateActivity()
        {
            var userId = _userConnectionService.GetUserId(Context.ConnectionId);
            if (userId == null) return;

            await _chatService.UpdateUserActivityAsync(userId.Value);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = _userConnectionService.GetUserId(Context.ConnectionId);
            if (userId != null)
            {
                await _chatService.DeactivateUserAsync(userId.Value);
                _userConnectionService.RemoveConnection(Context.ConnectionId);

                var activeUsers = await _chatService.GetActiveUsersAsync();
                await Clients.All.SendAsync("ActiveUsersUpdated", activeUsers);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
