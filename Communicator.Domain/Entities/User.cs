namespace Communicator.Domain.Entities;

/// <summary>
/// Represents a user in the chat system.
/// SECURITY NOTE: Password is stored in plain text for demo purposes only.
/// In production, use hashed passwords (e.g., BCrypt, PBKDF2).
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;

    // DEMO ONLY: Plain text password
    // Production should use: PasswordHash, Salt, etc.
    public string Password { get; set; } = string.Empty;
}
