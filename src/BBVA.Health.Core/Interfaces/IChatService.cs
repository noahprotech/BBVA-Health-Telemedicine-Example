using BBVA.Health.Core.Entities;

namespace BBVA.Health.Core.Interfaces;

public interface IChatService
{
    Task<ChatMessage> SendMessageAsync(string senderId, string receiverId, string content, MessageType type);
    Task<IEnumerable<ChatMessage>> GetMessagesAsync(string senderId, string receiverId, int page = 1, int pageSize = 50);
    Task<IEnumerable<ChatMessage>> GetConversationAsync(string userId1, string userId2, int page = 1, int pageSize = 50);
    Task<bool> MarkAsReadAsync(string messageId, string userId);
    Task<int> GetUnreadCountAsync(string userId);
    Task<IEnumerable<ChatConversation>> GetConversationsAsync(string userId);
}

public class ChatMessage
{
    public int Id { get; set; }
    public string SenderId { get; set; } = string.Empty;
    public string ReceiverId { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public MessageType Type { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; }
    public string? AttachmentUrl { get; set; }
}

public class ChatConversation
{
    public string OtherUserId { get; set; } = string.Empty;
    public string OtherUserName { get; set; } = string.Empty;
    public string? LastMessage { get; set; }
    public DateTime? LastMessageTime { get; set; }
    public int UnreadCount { get; set; }
}

public enum MessageType
{
    Text = 0,
    Image = 1,
    File = 2,
    Prescription = 3,
    Appointment = 4
}
