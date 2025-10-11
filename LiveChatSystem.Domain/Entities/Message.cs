using System.ComponentModel.DataAnnotations;
using LiveChatSystem.Domain.Enums;

namespace LiveChatSystem.API.Models
{
    public class Message
    {
        public int Id { get; set; }
        [Required]
        public string Content { get; set; } = string.Empty;
        public MessageType Type { get; set; }
        public int SenderId { get; set; }
        public User Sender { get; set; } = null!;
        public int ReceiverId { get; set; }
        public User Receiver { get; set; } = null!;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public DateTime? SeenAt { get; set; }
        public bool IsSent { get; set; } = true;
        public string? FileUrl { get; set; }
        public string? FileName { get; set; }
        public long? FileSize { get; set; }
    }
}
