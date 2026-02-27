using System.Collections.Concurrent;
using Communicator.Application.Contracts;
using Communicator.Domain.Entities;

namespace Communicator.Infrastructure.Services;

public class UserStore : IUserStore
{
    private readonly ConcurrentDictionary<int, User> _users = new();
    private readonly ConcurrentDictionary<string, int> _usernameToId = new();
    private int _nextId = 1;
    private readonly object _lockObj = new();

    public Task<User?> RegisterUserAsync(string username, string password)
    {
        if (_usernameToId.ContainsKey(username.ToLower()))
        {
            return Task.FromResult<User?>(null);
        }

        lock (_lockObj)
        {
            if (_usernameToId.ContainsKey(username.ToLower()))
            {
                return Task.FromResult<User?>(null);
            }

            var user = new User
            {
                Id = _nextId++,
                Username = username,
                Password = password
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
