using Communicator.Api.Models;

namespace Communicator.Api.Services;

public interface IJwtService
{
    string GenerateToken(User user);
}
