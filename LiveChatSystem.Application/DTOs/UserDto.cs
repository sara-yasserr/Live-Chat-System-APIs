namespace LiveChatSystem.API.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
        public bool IsActive { get; set; }
        public DateTime LastActivityTime { get; set; }
        public int UnreadCount { get; set; }
    }
}
