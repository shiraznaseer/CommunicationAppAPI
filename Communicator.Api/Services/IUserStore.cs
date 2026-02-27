using Communicator.Api.Models;

namespace Communicator.Api.Services;

/// <summary>
/// Interface for user storage operations.
/// </summary>
public interface IUserStore
{
    Task<User?> RegisterUserAsync(string username, string password);
    Task<User?> ValidateLoginAsync(string username, string password);
    Task<User?> GetUserByIdAsync(int userId);
    Task<List<User>> GetAllUsersAsync();
}
