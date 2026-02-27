using System.Collections.Concurrent;
using Communicator.Api.Models;

namespace Communicator.Api.Services;

/// <summary>
/// In-memory message storage using thread-safe collections.
/// 
/// WHY IN-MEMORY:
/// - Simple demo without database complexity
/// - Messages persist during app runtime
/// - Sufficient for testing offline message delivery
/// 
/// DESIGN DECISION:
/// - Messages stored even when receiver offline
/// - IsDelivered flag tracks real-time delivery status
/// - Undelivered messages sent when user reconnects
/// 
/// PRODUCTION CONSIDERATIONS:
/// - Use database for persistence
/// - Add message retention policies
/// - Implement pagination for large conversations
/// </summary>
public class MessageStore : IMessageStore
{
    private readonly ConcurrentBag<Message> _messages = new();
    private int _nextId = 1;
    private readonly object _lockObj = new();

    public Task<Message> SaveMessageAsync(int senderId, int receiverId, string content)
    {
        var message = new Message
        {
            Id = Interlocked.Increment(ref _nextId),
            SenderId = senderId,
            ReceiverId = receiverId,
            Content = content,
            Timestamp = DateTime.UtcNow,
            IsDelivered = false // Will be set to true when delivered in real-time
        };

        _messages.Add(message);
        return Task.FromResult(message);
    }

    public Task<List<Message>> GetMessagesForUserAsync(int userId)
    {
        // Get all messages where user is sender or receiver
        var messages = _messages
            .Where(m => m.SenderId == userId || m.ReceiverId == userId)
            .OrderBy(m => m.Timestamp)
            .ToList();

        return Task.FromResult(messages);
    }

    public Task<List<Message>> GetUndeliveredMessagesAsync(int receiverId)
    {
        // Get messages sent to this user that weren't delivered in real-time
        var undelivered = _messages
            .Where(m => m.ReceiverId == receiverId && !m.IsDelivered)
            .OrderBy(m => m.Timestamp)
            .ToList();

        return Task.FromResult(undelivered);
    }

    public Task MarkMessagesAsDeliveredAsync(List<int> messageIds)
    {
        // Mark messages as delivered
        // Note: ConcurrentBag doesn't support modification, so we work with references
        foreach (var message in _messages.Where(m => messageIds.Contains(m.Id)))
        {
            message.IsDelivered = true;
        }

        return Task.CompletedTask;
    }

    public Task<List<Message>> GetConversationAsync(int userId1, int userId2)
    {
        // Get all messages between two users
        var conversation = _messages
            .Where(m => 
                (m.SenderId == userId1 && m.ReceiverId == userId2) ||
                (m.SenderId == userId2 && m.ReceiverId == userId1))
            .OrderBy(m => m.Timestamp)
            .ToList();

        return Task.FromResult(conversation);
    }
}
