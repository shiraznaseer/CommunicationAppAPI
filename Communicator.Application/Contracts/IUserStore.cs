using Communicator.Domain.Entities;

namespace Communicator.Application.Contracts;

public interface IUserStore
{
    Task<User?> RegisterUserAsync(string username, string password);
    Task<User?> ValidateLoginAsync(string username, string password);
    Task<User?> GetUserByIdAsync(int userId);
    Task<List<User>> GetAllUsersAsync();
}
