using System.Security.Claims;
using Communicator.Application.Contracts;
using Communicator.Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Communicator.Api.Controllers;

/// <summary>
/// Provides access to user list.
/// All endpoints require authentication.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserStore _userStore;

    public UsersController(IUserStore userStore)
    {
        _userStore = userStore;
    }

    /// <summary>
    /// Get all users except the current user.
    /// Used to display available chat contacts.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetUsers()
    {
        // Get current user ID from JWT claims
        var currentUserIdClaim = User.FindFirst("userId")?.Value;
        if (currentUserIdClaim == null || !int.TryParse(currentUserIdClaim, out var currentUserId))
        {
            return Unauthorized();
        }

        var allUsers = await _userStore.GetAllUsersAsync();
        
        // Return all users except current user (no need to chat with yourself)
        var otherUsers = allUsers
            .Where(u => u.Id != currentUserId)
            .Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.Username
            })
            .ToList();

        return Ok(otherUsers);
    }
}
