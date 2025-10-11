namespace LiveChatSystem.API.Services.UserConnection
{
    public interface IUserConnectionService
    {
        void AddConnection(int userId, string connectionId);
        void RemoveConnection(string connectionId);
        string? GetConnectionId(int userId);
        int? GetUserId(string connectionId);
    }
}
