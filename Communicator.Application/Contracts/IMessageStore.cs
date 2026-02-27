using Communicator.Domain.Entities;

namespace Communicator.Application.Contracts;

public interface IMessageStore
{
    Task<Message> SaveMessageAsync(int senderId, int receiverId, string content);
    Task<List<Message>> GetConversationAsync(int userId1, int userId2);
    Task<List<Message>> GetUndeliveredMessagesAsync(int receiverId);
    Task MarkMessagesAsDeliveredAsync(List<int> messageIds);
}
