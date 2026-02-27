namespace Communicator.Application.Models;

/// <summary>
/// Data transfer object for user information (without password).
/// </summary>
public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
}
