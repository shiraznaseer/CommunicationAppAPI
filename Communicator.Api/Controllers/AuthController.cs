using Communicator.Api.Hubs;
using Communicator.Application.Contracts;
using Communicator.Application.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Mvc;

namespace Communicator.Api.Controllers;

/// <summary>
/// Handles user registration and login.
/// Returns JWT tokens for authenticated sessions.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserStore _userStore;
    private readonly IJwtService _jwtService;
    private readonly IHubContext<ChatHub> _chatHubContext;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IUserStore userStore,
        IJwtService jwtService,
        IHubContext<ChatHub> chatHubContext,
        ILogger<AuthController> logger)
    {
        _userStore = userStore;
        _jwtService = jwtService;
        _chatHubContext = chatHubContext;
        _logger = logger;
    }

    /// <summary>
    /// Register a new user.
    /// Username must be unique.
    /// </summary>
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Username and password are required" });
        }

        var user = await _userStore.RegisterUserAsync(request.Username, request.Password);
        
        if (user == null)
        {
            return BadRequest(new { message = "Username already exists" });
        }

        var token = _jwtService.GenerateToken(user);

        _logger.LogInformation("User registered: {Username} (ID: {UserId})", user.Username, user.Id);

        await _chatHubContext.Clients.All.SendAsync("UserRegistered", new
        {
            id = user.Id,
            username = user.Username
        });

        return Ok(new AuthResponse
        {
            UserId = user.Id,
            Username = user.Username,
            Token = token
        });
    }

    /// <summary>
    /// Login with existing credentials.
    /// Returns JWT token on success.
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Username and password are required" });
        }

        var user = await _userStore.ValidateLoginAsync(request.Username, request.Password);
        
        if (user == null)
        {
            return Unauthorized(new { message = "Invalid username or password" });
        }

        var token = _jwtService.GenerateToken(user);

        _logger.LogInformation("User logged in: {Username} (ID: {UserId})", user.Username, user.Id);

        return Ok(new AuthResponse
        {
            UserId = user.Id,
            Username = user.Username,
            Token = token
        });
    }
}
