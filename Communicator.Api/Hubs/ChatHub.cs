using System.Collections.Concurrent;
using System.Security.Claims;
using Communicator.Application.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Communicator.Api.Hubs;

/// <summary>
/// SignalR hub for real-time chat messaging.
/// 
/// KEY FEATURES:
/// 1. Maps userId to connectionId for real-time delivery
/// 2. Sends messages instantly if receiver is online
/// 3. Stores messages for offline users
/// 4. Delivers stored messages when user reconnects
/// 
/// DESIGN DECISIONS:
/// - ConcurrentDictionary for thread-safe connection tracking
/// - Messages always saved to store (even if delivered in real-time)
/// - IsDelivered flag distinguishes real-time vs stored delivery
/// </summary>
[Authorize]
public class ChatHub : Hub
{
    private readonly IMessageStore _messageStore;
    private readonly IUserStore _userStore;
    private readonly ILogger<ChatHub> _logger;
    
    // Maps userId to SignalR connectionId
    // Allows us to find if a user is currently online
    private static readonly ConcurrentDictionary<int, string> _userConnections = new();

    public ChatHub(
        IMessageStore messageStore,
        IUserStore userStore,
        ILogger<ChatHub> logger)
    {
        _messageStore = messageStore;
        _userStore = userStore;
        _logger = logger;
    }

    /// <summary>
    /// Called when user connects to SignalR hub.
    /// Registers connection and delivers any offline messages.
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            await base.OnConnectedAsync();
            return;
        }

        // Register this user's connection
        _userConnections[userId.Value] = Context.ConnectionId;
        _logger.LogInformation("User {UserId} connected with connection {ConnectionId}", userId.Value, Context.ConnectionId);

        // Deliver any messages that arrived while user was offline
        await DeliverOfflineMessages(userId.Value);

        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Called when user disconnects.
    /// Removes connection mapping.
    /// </summary>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = GetCurrentUserId();
        if (userId != null)
        {
            _userConnections.TryRemove(userId.Value, out _);
            _logger.LogInformation("User {UserId} disconnected", userId.Value);
        }

        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Send a message to another user.
    /// 
    /// LOGIC:
    /// 1. Save message to store (always)
    /// 2. If receiver is online → send instantly + mark delivered
    /// 3. If receiver is offline → message waits in store
    /// </summary>
    public async Task SendMessage(int receiverId, string content)
    {
        var senderId = GetCurrentUserId();
        if (senderId == null)
        {
            _logger.LogWarning("Unauthorized send message attempt");
            return;
        }

        // Validate receiver exists
        var receiver = await _userStore.GetUserByIdAsync(receiverId);
        if (receiver == null)
        {
            await Clients.Caller.SendAsync("Error", "Receiver not found");
            return;
        }

        // Save message to store
        var message = await _messageStore.SaveMessageAsync(senderId.Value, receiverId, content);
        _logger.LogInformation("Message {MessageId} saved: {SenderId} → {ReceiverId}", message.Id, senderId.Value, receiverId);

        // Check if receiver is currently online
        if (_userConnections.TryGetValue(receiverId, out var receiverConnectionId))
        {
            // Receiver is online - deliver instantly
            await Clients.Client(receiverConnectionId).SendAsync("ReceiveMessage", new
            {
                id = message.Id,
                senderId = message.SenderId,
                receiverId = message.ReceiverId,
                content = message.Content,
                timestamp = message.Timestamp
            });

            // Mark as delivered in real-time
            await _messageStore.MarkMessagesAsDeliveredAsync(new List<int> { message.Id });
            _logger.LogInformation("Message {MessageId} delivered in real-time to user {ReceiverId}", message.Id, receiverId);
        }
        else
        {
            // Receiver is offline - message stored for later delivery
            _logger.LogInformation("Message {MessageId} stored for offline user {ReceiverId}", message.Id, receiverId);
        }

        // Confirm to sender
        await Clients.Caller.SendAsync("MessageSent", new
        {
            id = message.Id,
            senderId = message.SenderId,
            receiverId = message.ReceiverId,
            content = message.Content,
            timestamp = message.Timestamp
        });
    }

    /// <summary>
    /// Get conversation history between current user and another user.
    /// </summary>
    public async Task GetConversation(int otherUserId)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return;

        var messages = await _messageStore.GetConversationAsync(userId.Value, otherUserId);
        
        await Clients.Caller.SendAsync("ConversationHistory", messages.Select(m => new
        {
            id = m.Id,
            senderId = m.SenderId,
            receiverId = m.ReceiverId,
            content = m.Content,
            timestamp = m.Timestamp
        }));
    }

    /// <summary>
    /// Deliver messages that arrived while user was offline.
    /// Called automatically when user connects.
    /// </summary>
    private async Task DeliverOfflineMessages(int userId)
    {
        var undeliveredMessages = await _messageStore.GetUndeliveredMessagesAsync(userId);
        
        if (undeliveredMessages.Any())
        {
            _logger.LogInformation("Delivering {Count} offline messages to user {UserId}", undeliveredMessages.Count, userId);

            foreach (var message in undeliveredMessages)
            {
                await Clients.Caller.SendAsync("ReceiveMessage", new
                {
                    id = message.Id,
                    senderId = message.SenderId,
                    receiverId = message.ReceiverId,
                    content = message.Content,
                    timestamp = message.Timestamp
                });
            }

            // Mark all as delivered
            var messageIds = undeliveredMessages.Select(m => m.Id).ToList();
            await _messageStore.MarkMessagesAsDeliveredAsync(messageIds);
        }
    }

    /// <summary>
    /// Extract current user ID from JWT claims.
    /// </summary>
    private int? GetCurrentUserId()
    {
        var userIdClaim = Context.User?.FindFirst("userId")?.Value;
        if (userIdClaim != null && int.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }
        return null;
    }
}
