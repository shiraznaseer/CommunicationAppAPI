using System.Collections.Concurrent;
using Communicator.Application.Contracts;
using Communicator.Domain.Entities;

namespace Communicator.Infrastructure.Services;

public class MessageStore : IMessageStore
{
    private readonly ConcurrentBag<Message> _messages = new();
    private int _nextId = 1;

    public Task<Message> SaveMessageAsync(int senderId, int receiverId, string content)
    {
        var message = new Message
        {
            Id = Interlocked.Increment(ref _nextId),
            SenderId = senderId,
            ReceiverId = receiverId,
            Content = content,
            Timestamp = DateTime.UtcNow,
            IsDelivered = false
        };

        _messages.Add(message);
        return Task.FromResult(message);
    }

    public Task<List<Message>> GetConversationAsync(int userId1, int userId2)
    {
        var conversation = _messages
            .Where(m =>
                (m.SenderId == userId1 && m.ReceiverId == userId2) ||
                (m.SenderId == userId2 && m.ReceiverId == userId1))
            .OrderBy(m => m.Timestamp)
            .ToList();

        return Task.FromResult(conversation);
    }

    public Task<List<Message>> GetUndeliveredMessagesAsync(int receiverId)
    {
        var undelivered = _messages
            .Where(m => m.ReceiverId == receiverId && !m.IsDelivered)
            .OrderBy(m => m.Timestamp)
            .ToList();

        return Task.FromResult(undelivered);
    }

    public Task MarkMessagesAsDeliveredAsync(List<int> messageIds)
    {
        foreach (var message in _messages.Where(m => messageIds.Contains(m.Id)))
        {
            message.IsDelivered = true;
        }

        return Task.CompletedTask;
    }
}
