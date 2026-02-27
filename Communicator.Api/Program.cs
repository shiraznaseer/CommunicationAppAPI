using System.Text;
using Communicator.Api.Hubs;
using Communicator.Application.Contracts;
using Communicator.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ===== DEPENDENCY INJECTION =====
// Register services as singletons (in-memory storage persists for app lifetime)
builder.Services.AddSingleton<IUserStore, UserStore>();
builder.Services.AddSingleton<IMessageStore, MessageStore>();
builder.Services.AddScoped<IJwtService, JwtService>();

// ===== CONTROLLERS =====
builder.Services.AddControllers();

// ===== SIGNALR =====
builder.Services.AddSignalR();

// ===== JWT AUTHENTICATION =====
// SECURITY NOTE: This is simplified for demo purposes
// Production should use:
// - Stronger keys stored in secure configuration
// - Shorter token lifetimes with refresh tokens
// - Additional validation parameters
var jwtKey = builder.Configuration["Jwt:Key"] ?? "YourSuperSecretKeyForDemoOnlyMinimum32Characters!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "CommunicatorApi";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "CommunicatorClient";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };

    // Allow JWT token in SignalR query string (for WebSocket connections)
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            
            // If request is for SignalR hub and token is in query string
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/chat"))
            {
                context.Token = accessToken;
            }
            
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

// ===== CORS =====
// Allow React frontend to communicate with API
// SECURITY NOTE: In production, specify exact origins instead of AllowAnyOrigin
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174", "https://communication-app-ui.vercel.app") // Vite default ports
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Required for SignalR
    });
});

// ===== SWAGGER (OPTIONAL) =====
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: Bearer {your JWT token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ===== MIDDLEWARE PIPELINE =====
app.UseSwagger();
app.UseSwaggerUI();

// CORS must be before Authentication/Authorization
app.UseCors("AllowReactApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// ===== SIGNALR HUB ENDPOINT =====
app.MapHub<ChatHub>("/hubs/chat");

app.Run();
