using System.Collections.Concurrent;
using Communicator.Api.Models;

namespace Communicator.Api.Services;

/// <summary>
/// In-memory user storage using ConcurrentDictionary for thread safety.
/// 
/// WHY IN-MEMORY:
/// - Simple demo application
/// - No database setup required
/// - Fast development and testing
/// - Data lost on restart (acceptable for demo)
/// 
/// PRODUCTION CONSIDERATIONS:
/// - Use actual database (SQL Server, PostgreSQL, etc.)
/// - Implement proper password hashing
/// - Add user validation and constraints
/// </summary>
public class UserStore : IUserStore
{
    private readonly ConcurrentDictionary<int, User> _users = new();
    private readonly ConcurrentDictionary<string, int> _usernameToId = new();
    private int _nextId = 1;
    private readonly object _lockObj = new();

    public Task<User?> RegisterUserAsync(string username, string password)
    {
        // Check if username already exists
        if (_usernameToId.ContainsKey(username.ToLower()))
        {
            return Task.FromResult<User?>(null);
        }

        lock (_lockObj)
        {
            // Double-check after acquiring lock
            if (_usernameToId.ContainsKey(username.ToLower()))
            {
                return Task.FromResult<User?>(null);
            }

            var user = new User
            {
                Id = _nextId++,
                Username = username,
                Password = password // DEMO ONLY: Plain text
            };

            _users[user.Id] = user;
            _usernameToId[username.ToLower()] = user.Id;

            return Task.FromResult<User?>(user);
        }
    }

    public Task<User?> ValidateLoginAsync(string username, string password)
    {
        if (!_usernameToId.TryGetValue(username.ToLower(), out var userId))
        {
            return Task.FromResult<User?>(null);
        }

        if (!_users.TryGetValue(userId, out var user))
        {
            return Task.FromResult<User?>(null);
        }

        // DEMO ONLY: Plain text comparison
        // Production: Use password hashing comparison
        if (user.Password != password)
        {
            return Task.FromResult<User?>(null);
        }

        return Task.FromResult<User?>(user);
    }

    public Task<User?> GetUserByIdAsync(int userId)
    {
        _users.TryGetValue(userId, out var user);
        return Task.FromResult(user);
    }

    public Task<List<User>> GetAllUsersAsync()
    {
        return Task.FromResult(_users.Values.ToList());
    }
}
