using Communicator.Api.Models;

namespace Communicator.Api.Services;

/// <summary>
/// Interface for message storage operations.
/// </summary>
public interface IMessageStore
{
    Task<Message> SaveMessageAsync(int senderId, int receiverId, string content);
    Task<List<Message>> GetMessagesForUserAsync(int userId);
    Task<List<Message>> GetUndeliveredMessagesAsync(int receiverId);
    Task MarkMessagesAsDeliveredAsync(List<int> messageIds);
    Task<List<Message>> GetConversationAsync(int userId1, int userId2);
}
