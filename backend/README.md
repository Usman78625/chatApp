# ChatApp Backend - .NET Core 8 Web API

## Overview
Full-stack real-time chat application backend built with .NET Core 8, Entity Framework Core, and SignalR.

## Architecture

```
ChatApp.Domain
    ↓ (pure C# entities)
ChatApp.Application
    ↓ (interfaces, DTOs, services - no EF)
ChatApp.Infrastructure
    ↓ (EF Core, repositories, SignalR implementation)
ChatApp.API
    ↓ (controllers, middleware, Program.cs)
```

## Tech Stack

- **.NET Core 8** - Web framework
- **Entity Framework Core 8.0.10** - ORM and database management
- **SignalR** - Real-time WebSocket communication
- **JWT (JSON Web Tokens)** - Authentication
- **BCrypt.Net-Next** - Password hashing
- **FluentValidation** - Request validation
- **SQL Server Express** - Database
- **Serilog** - Structured logging
- **Swagger/OpenAPI** - API documentation

## Project Structure

### ChatApp.Domain
Core business entities with no external dependencies:
- **Entities:** User, Group, GroupMember, Message, MessageReadReceipt
- **Enums:** GroupRole, MessageType

### ChatApp.Application
Application logic layer:
- **Services:** AuthService, UserService, GroupService, MessageService
- **Interfaces:** IAuthService, IUserService, IGroupService, IMessageService, ITokenService, IPasswordService
- **DTOs:** Request/response models for all endpoints
- **Validators:** FluentValidation validators for each request type

### ChatApp.Infrastructure
Infrastructure implementation:
- **DbContext:** AppDbContext with Fluent API configurations
- **Services:** TokenService (JWT), PasswordService (BCrypt), CurrentUserService
- **Hubs:** ChatHub for SignalR real-time communication
- **Persistence:** EF Core migrations, seed data

### ChatApp.API
API layer:
- **Controllers:** Auth, Users, Groups, Messages
- **Middleware:** ExceptionMiddleware for global error handling
- **Configuration:** CORS, JWT authentication, SignalR setup

## Setup & Installation

### Prerequisites
- .NET 8 SDK
- SQL Server Express (local instance: `DESKTOP-USMAN`)
- Visual Studio or VS Code

### Steps

1. **Clone and navigate to backend:**
   ```bash
   cd D:\backend
   ```

2. **Restore NuGet packages:**
   ```bash
   dotnet restore
   ```

3. **Update database:**
   ```bash
   dotnet ef database update --project ChatApp.Infrastructure --startup-project ChatApp.API
   ```

4. **Run the application:**
   ```bash
   dotnet run --project ChatApp.API
   ```

The API will start on `https://localhost:7001`

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login user
- `GET /api/auth/me` - Get current user (requires auth)

### Users
- `GET /api/users/search?username=...` - Search users
- `GET /api/users/online` - Get online users
- `GET /api/users/{id}` - Get user by ID

### Groups
- `POST /api/groups` - Create group
- `GET /api/groups` - Get user's groups
- `POST /api/groups/{id}/members` - Add member to group
- `DELETE /api/groups/{id}/members/{userId}` - Remove member

### Messages
- `GET /api/messages/group/{groupId}` - Get group messages
- `GET /api/messages/direct/{userId}` - Get direct messages
- `POST /api/messages/group/{groupId}` - Send group message
- `POST /api/messages/direct/{recipientId}` - Send direct message

### SignalR Hub Events

**Client → Server:**
- `JoinGroup(groupId)` - Join group for real-time updates
- `LeaveGroup(groupId)` - Leave group
- `SendDirectMessage(recipientId, content)` - Send DM
- `SendGroupMessage(groupId, content)` - Send group message
- `EditMessage(messageId, newContent)` - Edit message
- `DeleteMessage(messageId)` - Delete message
- `MarkAsRead(messageId)` - Mark message as read
- `StartTyping(conversationId)` - Notify typing started
- `StopTyping(conversationId)` - Notify typing stopped

**Server → Client:**
- `ReceiveDirectMessage(message)` - Receive DM
- `ReceiveGroupMessage(message)` - Receive group message
- `MessageEdited(messageId, newContent)` - Message was edited
- `MessageDeleted(messageId)` - Message was deleted
- `UserOnline(userId)` - User came online
- `UserOffline(userId)` - User went offline
- `TypingStarted(userId, conversationId)` - User typing
- `TypingStopped(userId, conversationId)` - User stopped typing

## Database Schema

See [SCHEMA.md](./SCHEMA.md) for detailed database structure.

## Configuration

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=DESKTOP-USMAN;Database=ChatAppDb;Trusted_Connection=True;"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyThatIsAtLeast32CharsLong!",
    "Issuer": "ChatApp.API",
    "Audience": "ChatApp.Client"
  }
}
```

## Authentication

- **JWT Token Expiry:** 7 days
- **Signing Algorithm:** HS256
- **Token Storage:** HTTP headers (Bearer scheme) + Query string for SignalR

## Security Features

- ✅ BCrypt password hashing
- ✅ JWT token-based authentication
- ✅ CORS configured for frontend origin
- ✅ SignalR JWT authentication via query string
- ✅ SQL injection prevention via EF Core parameterized queries
- ✅ Cascade delete restrictions to prevent data loss
- ✅ Authorization guards on protected endpoints

## Running Tests

```bash
# Backend builds
dotnet build

# API health check
curl https://localhost:7001/swagger
```

## Deployment

For production deployment:
1. Update connection string in appsettings.json
2. Update JWT secret key
3. Configure CORS for production frontend URL
4. Build: `dotnet build -c Release`
5. Publish: `dotnet publish -c Release`

## Troubleshooting

| Issue | Solution |
|-------|----------|
| SignalR connection fails | Check CORS policy, verify JWT secret matches frontend |
| Migrations fail | Ensure SQL Server instance is running (`DESKTOP-USMAN`) |
| JWT token invalid | Verify JWT:Key in appsettings matches frontend expectations |
| Port 7001 in use | Kill process: `netstat -ano \| findstr :7001` |

## License

Portfolio project - MIT License

---

**Generated:** 2026-04-17  
**Framework:** .NET 8 + Angular 18  
**Status:** Production-Ready
