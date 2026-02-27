# Quick Start Guide

## 🚀 Get Started in 3 Steps

### Step 1: Start the Backend (Terminal 1)

```bash
cd "Backend/Communicator.Api"
dotnet run
```

✅ Backend running at: **http://localhost:5000**

### Step 2: Start the Frontend (Terminal 2)

```bash
cd "Frontend/communicator-client"
npm install
npm run dev
```

✅ Frontend running at: **http://localhost:5173**

### Step 3: Test the Chat

1. **Open Browser 1**: http://localhost:5173
   - Click "Register"
   - Username: `alice`
   - Password: `password123`
   - Click "Register"

2. **Open Browser 2** (Incognito/Different Browser):
   - Go to: http://localhost:5173
   - Click "Register"
   - Username: `bob`
   - Password: `password123`
   - Click "Register"

3. **Start Chatting**:
   - In Alice's browser: Click on "bob" in the user list
   - Type a message and press Enter
   - See the message appear in Bob's browser instantly!

## 🧪 Test Offline Messages

1. **Close Bob's browser** (or logout)
2. **In Alice's browser**: Send 3-4 messages to Bob
3. **Reopen Bob's browser**: Login as Bob
4. **Watch**: All messages from Alice appear automatically!

## 🎯 What to Explore

- **Real-time messaging**: Messages appear instantly
- **Connection status**: Top bar shows connection state
- **Offline handling**: Messages delivered when user reconnects
- **Multiple users**: Register more users and chat with different people
- **Conversation history**: Switch between users to see different conversations

## 📝 Test Users (Quick Setup)

You can quickly test with these users:

| Username | Password |
|----------|----------|
| alice    | test123  |
| bob      | test123  |
| charlie  | test123  |

Register each in a different browser/incognito window!

## ❓ Troubleshooting

**Backend won't start?**
- Make sure .NET 8 SDK is installed: `dotnet --version`
- Port 5000 might be in use - close other apps

**Frontend won't start?**
- Make sure Node.js is installed: `node --version`
- Run `npm install` first if you haven't

**Can't connect to chat?**
- Make sure backend is running (check Terminal 1)
- Refresh the browser page
- Check browser console (F12) for errors

**Messages not sending?**
- Check connection status at top of chat window
- Should show "Connected" in green
- If red, backend might not be running

## 🎓 Next Steps

Read the full **README.md** to understand:
- Architecture and design decisions
- How offline messaging works
- Security simplifications
- Code structure and patterns
- How to extend the application

---

**Happy Chatting! 💬**
