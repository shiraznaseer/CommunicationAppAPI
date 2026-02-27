namespace Communicator.Domain.Entities;

/// <summary>
/// Represents a chat message between two users.
/// Messages are stored even when receiver is offline.
/// </summary>
public class Message
{
    public int Id { get; set; }
    public int SenderId { get; set; }
    public int ReceiverId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }

    // Tracks whether message was delivered to receiver in real-time
    // False = stored for later delivery when user comes online
    public bool IsDelivered { get; set; }
}
