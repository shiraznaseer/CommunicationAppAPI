using Communicator.Domain.Entities;

namespace Communicator.Application.Contracts;

public interface IJwtService
{
    string GenerateToken(User user);
}
