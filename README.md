# Communicator - Simple Chat Application

A minimal real-time chat application built with **ASP.NET Core Web API** (backend) and **React** (frontend), demonstrating clean architecture and logical design principles.

## 🎯 Project Overview

This is a **demo application** designed for clarity and learning, not production use. It implements:

- ✅ User registration and JWT authentication
- ✅ Real-time messaging via SignalR
- ✅ Offline message delivery (messages stored when user is offline)
- ✅ In-memory storage (no database required)
- ✅ Clean, maintainable code with extensive comments

## 🏗️ Architecture

### Backend (ASP.NET Core Web API)
- **Framework**: .NET 8
- **Communication**: REST API + SignalR
- **Authentication**: JWT tokens
- **Storage**: In-memory (ConcurrentDictionary, ConcurrentBag)

### Frontend (React)
- **Framework**: React 19 with Vite
- **Routing**: React Router
- **HTTP Client**: Axios
- **Real-time**: SignalR Client (@microsoft/signalr)

### Project Structure

```
communication App/
├── Backend/
│   ├── Communicator.Api/              # API (Controllers, SignalR Hub, Program.cs)
│   ├── Communicator.Application/      # Application layer (Contracts, DTOs)
│   ├── Communicator.Domain/           # Domain layer (Entities)
│   ├── Communicator.Infrastructure/   # Infrastructure (in-memory stores, JWT)
│   └── Communicator.sln
│
└── Frontend/
    └── communicator-client/           # React app
        ├── src/
        │   ├── components/
        │   ├── pages/
        │   └── services/
        └── package.json
```

## 🔑 Key Features Explained

### 1. **JWT Authentication**
- Users register/login via REST API
- Server returns JWT token containing `userId` and `username`
- Token stored in `localStorage` (demo only - see security notes)
- Axios interceptor automatically adds token to all requests
- SignalR receives token via query string for WebSocket authentication

### 2. **In-Memory Storage**
**Why in-memory?**
- ✅ No database setup required
- ✅ Fast development and testing
- ✅ Perfect for demos and learning
- ❌ Data lost on restart (acceptable for demo)

**Thread Safety:**
- `ConcurrentDictionary<int, User>` for user storage
- `ConcurrentBag<Message>` for message storage
- Thread-safe operations for concurrent access

### 3. **Offline Message Handling**

**How it works:**

1. **User A sends message to User B (offline)**
   - Message saved to `MessageStore`
   - `IsDelivered = false`
   - Message waits in storage

2. **User B comes online**
   - Connects to SignalR hub
   - Hub fetches undelivered messages
   - Messages pushed to User B via SignalR
   - `IsDelivered = true`

3. **User A sends message to User B (online)**
   - Message saved to `MessageStore`
   - Hub checks if User B is connected
   - Message delivered instantly via SignalR
   - `IsDelivered = true`

**Frontend Offline Queue:**
- If SignalR disconnected, messages queued in memory
- Auto-reconnect with exponential backoff (0s, 2s, 10s, 30s)
- Queued messages sent after reconnection

### 4. **SignalR Hub Design**

**Connection Mapping:**
```csharp
ConcurrentDictionary<int, string> _userConnections
// Maps: userId → SignalR connectionId
```

**Message Flow:**
```
Client → SendMessage(receiverId, content)
  ↓
Hub saves to MessageStore
  ↓
Hub checks if receiver online
  ↓
If online: Send via SignalR → ReceiveMessage event
If offline: Store for later delivery
```

## 🚀 How to Run

### Prerequisites
- .NET 8 SDK
- Node.js 18+ and npm

### Step 1: Run Backend

```bash
cd "Backend/Communicator.Api"
dotnet restore
dotnet run
```

Backend runs at:
- **http://localhost:5000**
- **https://localhost:5001**

API Endpoints:
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login
- `GET /api/users` - Get all users (authenticated)
- SignalR Hub: `https://localhost:5001/hubs/chat`

### Step 2: Run Frontend

```bash
cd "Frontend/communicator-client"
npm install
npm run dev
```

Frontend runs at: **http://localhost:5173**

### Step 3: Test the Application

1. **Register Users:**
   - Open http://localhost:5173
   - Register user "Alice"
   - Open incognito/another browser
   - Register user "Bob"

2. **Test Real-time Messaging:**
   - Alice selects Bob from user list
   - Alice sends message to Bob
   - Bob sees message instantly

3. **Test Offline Messages:**
   - Close Bob's browser (disconnect)
   - Alice sends messages to Bob
   - Bob reconnects
   - Bob receives all offline messages automatically

## 🔒 Security Simplifications (DEMO ONLY)

This application makes several security simplifications for clarity:

### ⚠️ What's Simplified

| Feature | Demo Implementation | Production Recommendation |
|---------|-------------------|--------------------------|
| **Passwords** | Plain text storage | Hash with BCrypt/PBKDF2 + salt |
| **JWT Secret** | Simple string in code | Strong key in secure config (Azure Key Vault, etc.) |
| **Token Storage** | localStorage | httpOnly cookies or secure token storage |
| **Token Lifetime** | 24 hours | 15 minutes + refresh tokens |
| **CORS** | Allow all origins | Specific allowed origins only |
| **Data Persistence** | In-memory (lost on restart) | Database (SQL Server, PostgreSQL, etc.) |
| **HTTPS** | HTTP only | HTTPS with valid certificates |
| **Input Validation** | Minimal | Comprehensive validation + sanitization |
| **Error Messages** | Detailed errors | Generic errors (don't leak info) |

### 📝 Why These Choices?

**Plain Text Passwords:**
- Makes code easier to understand
- Focuses on architecture, not crypto
- Production: Use `BCrypt.Net-Next` or `AspNetCore.Identity`

**In-Memory Storage:**
- No database setup required
- Instant startup and testing
- Demonstrates storage patterns clearly
- Production: Use Entity Framework Core with SQL Server/PostgreSQL

**Simple JWT:**
- Easy to understand token flow
- No complex refresh token logic
- Production: Add refresh tokens, shorter expiry, key rotation

## 🧪 Testing Scenarios

### Test 1: Basic Chat
1. Register two users
2. Send messages back and forth
3. Verify real-time delivery

### Test 2: Offline Messages
1. User A logs in
2. User B is offline
3. User A sends 5 messages to User B
4. User B logs in
5. Verify User B receives all 5 messages

### Test 3: Reconnection
1. Both users chatting
2. Disconnect internet briefly
3. Connection status shows "Reconnecting..."
4. Internet restored
5. Connection status shows "Connected"
6. Messages sent during disconnect are delivered

### Test 4: Multiple Conversations
1. Register 3+ users
2. User A chats with User B
3. User A switches to chat with User C
4. Verify correct conversation history loads

## 🛠️ Technology Stack

### Backend
- **ASP.NET Core 8.0** - Web API framework
- **SignalR** - Real-time communication
- **JWT Bearer Authentication** - Token-based auth
- **System.Collections.Concurrent** - Thread-safe collections

### Frontend
- **React 19** - UI library
- **Vite** - Build tool and dev server
- **React Router 6** - Client-side routing
- **Axios** - HTTP client
- **@microsoft/signalr** - SignalR client library

## 📚 Learning Points

### Backend Concepts
- ✅ RESTful API design
- ✅ JWT authentication flow
- ✅ SignalR hub implementation
- ✅ Dependency injection
- ✅ Thread-safe in-memory storage
- ✅ CORS configuration
- ✅ Middleware pipeline

### Frontend Concepts
- ✅ React hooks (useState, useEffect, useRef)
- ✅ Protected routes
- ✅ Axios interceptors
- ✅ SignalR client integration
- ✅ Real-time event handling
- ✅ Connection state management
- ✅ Message queuing for offline scenarios

## 🐛 Known Limitations

1. **Data Loss on Restart** - In-memory storage means all data is lost when server restarts
2. **No Message History Pagination** - All messages loaded at once (fine for demo, bad for production)
3. **No User Presence** - No "typing..." indicator or online/offline status
4. **No Message Editing/Deletion** - Messages are permanent once sent
5. **No File Attachments** - Text messages only
6. **No Group Chats** - Only 1-on-1 conversations
7. **No Message Read Receipts** - Can't see if message was read

## 🔧 Troubleshooting

### Backend won't start
- Ensure .NET 8 SDK is installed: `dotnet --version`
- Check port 5000 is not in use
- Run `dotnet restore` to restore packages

### Frontend won't start
- Ensure Node.js 18+ is installed: `node --version`
- Delete `node_modules` and run `npm install` again
- Check port 5173 is not in use

### SignalR connection fails
- Verify backend is running on http://localhost:5000
- Check browser console for CORS errors
- Ensure JWT token is valid (check localStorage)

### Messages not delivering
- Check SignalR connection status (top of chat window)
- Verify both users are registered and logged in
- Check browser console for errors

## 📖 Code Documentation

All code files include extensive comments explaining:
- **Design decisions** - Why certain approaches were chosen
- **Tradeoffs** - What was simplified and why
- **Production considerations** - What should be different in production
- **Logic flow** - How components interact

## 🎓 Next Steps for Learning

To extend this project:

1. **Add Database** - Replace in-memory storage with Entity Framework Core
2. **Hash Passwords** - Implement BCrypt password hashing
3. **Add Refresh Tokens** - Implement token refresh mechanism
4. **User Presence** - Show online/offline status
5. **Group Chats** - Support multiple users in one conversation
6. **Message Reactions** - Add emoji reactions to messages
7. **File Upload** - Support image/file sharing
8. **Push Notifications** - Notify users of new messages when app is closed
9. **Message Search** - Search through conversation history
10. **User Profiles** - Add avatars, bio, etc.

## 📄 License

This is a demo/educational project. Feel free to use and modify as needed.

## 🤝 Contributing

This is a learning project. Feel free to fork and experiment!

---

**Built with ❤️ for learning and clarity**
