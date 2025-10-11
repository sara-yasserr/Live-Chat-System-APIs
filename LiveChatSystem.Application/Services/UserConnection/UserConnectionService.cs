using System.Collections.Concurrent;

namespace LiveChatSystem.API.Services.UserConnection
{
    public class UserConnectionService : IUserConnectionService
    {
        private readonly ConcurrentDictionary<string, int> _connectionToUser = new();
        private readonly ConcurrentDictionary<int, string> _userToConnection = new();

        public void AddConnection(int userId, string connectionId)
        {
            _connectionToUser[connectionId] = userId;
            _userToConnection[userId] = connectionId;
        }

        public void RemoveConnection(string connectionId)
        {
            if (_connectionToUser.TryRemove(connectionId, out var userId))
            {
                _userToConnection.TryRemove(userId, out _);
            }
        }

        public string? GetConnectionId(int userId)
        {
            _userToConnection.TryGetValue(userId, out var connectionId);
            return connectionId;
        }

        public int? GetUserId(string connectionId)
        {
            if (_connectionToUser.TryGetValue(connectionId, out var userId))
            {
                return userId;
            }
            return null;
        }
    }
}
