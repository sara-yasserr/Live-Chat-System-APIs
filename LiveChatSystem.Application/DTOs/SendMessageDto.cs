namespace LiveChatSystem.API.DTOs
{
    public class SendMessageDto
    {
        public string Content { get; set; } = string.Empty;
        public int MessageType { get; set; }
        public int ReceiverId { get; set; }
        public string? FileUrl { get; set; }
        public string? FileName { get; set; }
        public long? FileSize { get; set; }
    }
}
