# 💬 ChatApp - Real-Time Chat Application

A full-stack real-time chat application built with **Angular**, **.NET 8**, **SignalR**, and **SQL Server**. Features include direct messaging, group chats, typing indicators, online status, and message read receipts.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![Angular](https://img.shields.io/badge/Angular-18.2-DD0031?logo=angular)
![SignalR](https://img.shields.io/badge/SignalR-8.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2019+-CC2927?logo=microsoft-sql-server)

---

## 📋 Table of Contents

- [Features](#-features)
- [Tech Stack](#-tech-stack)
- [Architecture](#-architecture)
- [Prerequisites](#-prerequisites)
- [Installation](#-installation)
- [Configuration](#-configuration)
- [Running the Application](#-running-the-application)
- [API Documentation](#-api-documentation)
- [Project Structure](#-project-structure)
- [Contributing](#-contributing)
- [License](#-license)

---

## ✨ Features

### 🔐 Authentication & Authorization
- User registration with email validation
- JWT-based authentication (7-day token validity)
- Secure password hashing with BCrypt
- Protected API endpoints

### 💬 Messaging
- **Direct Messages (DM)** - One-on-one private conversations
- **Group Chats** - Create and manage group conversations
- **Real-time delivery** via SignalR WebSockets
- **Message editing** - Edit sent messages
- **Message deletion** - Soft delete messages
- **Pagination** - Efficient message loading (50 messages per page)

### 👥 User Management
- User search functionality
- Online/offline status tracking
- Avatar color assignment
- Last seen timestamps
- User profiles

### 🎯 Real-Time Features
- **Typing indicators** - See when others are typing
- **Online status** - Real-time user presence
- **Read receipts** - Track message read status
- **Instant notifications** - WebSocket-based updates

### 🏗️ Technical Features
- Clean Architecture pattern
- Entity Framework Core with SQL Server
- CORS configuration for Angular frontend
- Comprehensive error handling
- Structured logging with Serilog
- Swagger/OpenAPI documentation

---

## 🛠️ Tech Stack

### Backend
- **.NET 8** - Web API framework
- **ASP.NET Core** - Web framework
- **Entity Framework Core 8** - ORM
- **SignalR** - Real-time communication
- **SQL Server** - Database
- **JWT** - Authentication
- **BCrypt** - Password hashing
- **Serilog** - Logging
- **Swagger** - API documentation

### Frontend
- **Angular 18.2** - Frontend framework
- **TypeScript 5.5** - Programming language
- **RxJS 7.8** - Reactive programming
- **SignalR Client** - WebSocket client
- **Tailwind CSS 3.4** - Styling
- **Angular Router** - Navigation

---

## 🏛️ Architecture

The backend follows **Clean Architecture** principles with clear separation of concerns:

```
backend/
├── ChatApp.API/              # Presentation Layer
│   ├── Controllers/          # API endpoints
│   ├── Middleware/           # Exception handling
│   └── Program.cs            # App configuration
│
├── ChatApp.Application/      # Application Layer
│   ├── Common/
│   │   ├── Interfaces/       # Service contracts
│   │   └── Models/           # Result patterns
│   └── DTOs/                 # Data transfer objects
│
├── ChatApp.Domain/           # Domain Layer
│   └── Entities/             # Domain models
│
└── ChatApp.Infrastructure/   # Infrastructure Layer
    ├── Data/                 # DbContext & migrations
    ├── Services/             # Service implementations
    └── Hubs/                 # SignalR hubs
```

---

## 📦 Prerequisites

Before you begin, ensure you have the following installed:

### Backend Requirements
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (8.0 or later)
- [SQL Server 2019+](https://www.microsoft.com/sql-server/sql-server-downloads) or SQL Server Express
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (optional, recommended) or VS Code

### Frontend Requirements
- [Node.js](https://nodejs.org/) (18.x or later)
- [npm](https://www.npmjs.com/) (comes with Node.js)
- [Angular CLI](https://angular.io/cli) (18.x)

### Tools
- [Git](https://git-scm.com/)
- [Postman](https://www.postman.com/) (optional, for API testing)

---

## 🚀 Installation

### 1. Clone the Repository

```bash
git clone https://github.com/Usman78625/chatApp.git
cd chatApp
```

### 2. Backend Setup

#### Install Dependencies
```bash
cd backend
dotnet restore
```

#### Configure Database Connection
Edit `backend/ChatApp.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ChatAppDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

For SQL Server Authentication:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ChatAppDb;User Id=your_username;Password=your_password;TrustServerCertificate=True;"
  }
}
```

#### Configure JWT Settings
Edit `backend/ChatApp.API/appsettings.json`:

```json
{
  "Jwt": {
    "Key": "your-super-secret-key-min-32-characters-long",
    "Issuer": "ChatApp",
    "Audience": "ChatAppUsers",
    "ExpiryInDays": 7
  }
}
```

⚠️ **Important**: Use a strong, unique secret key in production!

#### Apply Database Migrations
```bash
cd ChatApp.API
dotnet ef database update
```

If `dotnet ef` is not installed:
```bash
dotnet tool install --global dotnet-ef
```

### 3. Frontend Setup

```bash
cd frontend
npm install
```

#### Configure API Endpoint
Edit `frontend/src/environments/environment.ts`:

```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:7001/api',
  hubUrl: 'https://localhost:7001/hubs/chat'
};
```

---

## ⚙️ Configuration

### Backend Configuration Files

#### `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ChatAppDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "your-super-secret-key-min-32-characters-long",
    "Issuer": "ChatApp",
    "Audience": "ChatAppUsers",
    "ExpiryInDays": 7
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "Cors": {
    "AllowedOrigins": ["http://localhost:4200"]
  }
}
```

#### `appsettings.Development.json`
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information"
    }
  }
}
```

### Frontend Configuration

#### Environment Files
- `environment.ts` - Development configuration
- `environment.prod.ts` - Production configuration

---

## 🏃 Running the Application

### Start Backend (API)

#### Option 1: Using .NET CLI
```bash
cd backend/ChatApp.API
dotnet run
```

The API will start at:
- HTTPS: `https://localhost:7001`
- HTTP: `http://localhost:5000`

#### Option 2: Using Visual Studio
1. Open `backend/ChatApp.sln`
2. Set `ChatApp.API` as startup project
3. Press `F5` or click "Run"

### Start Frontend (Angular)

```bash
cd frontend
npm start
# or
ng serve
```

The app will open at: `http://localhost:4200`

### Access Swagger Documentation

Once the backend is running, visit:
```
https://localhost:7001/swagger
```

---

## 📚 API Documentation

### Base URL
```
https://localhost:7001/api
```

### Authentication

All endpoints except `/auth/register` and `/auth/login` require JWT Bearer token:

```http
Authorization: Bearer <your-jwt-token>
```

### Endpoints Overview

#### Authentication
- `POST /auth/register` - Register new user
- `POST /auth/login` - Login user
- `GET /auth/me` - Get current user

#### Users
- `GET /users/search?username={query}` - Search users
- `GET /users/online` - Get online users
- `GET /users/{id}` - Get user by ID

#### Groups
- `POST /groups` - Create group
- `GET /groups` - Get user's groups
- `GET /groups/{id}` - Get group details
- `POST /groups/{id}/members` - Add member
- `DELETE /groups/{id}/members/{userId}` - Remove member

#### Messages
- `GET /messages/group/{groupId}` - Get group messages (paginated)
- `GET /messages/direct/{userId}` - Get direct messages (paginated)

### SignalR Hub

**Hub URL**: `wss://localhost:7001/hubs/chat?access_token=<jwt-token>`

#### Client-to-Server Methods
- `JoinGroup(groupId)` - Join group chat
- `LeaveGroup(groupId)` - Leave group chat
- `SendDirectMessage(recipientId, content)` - Send DM
- `SendGroupMessage(groupId, content)` - Send group message
- `EditMessage(messageId, newContent)` - Edit message
- `DeleteMessage(messageId)` - Delete message
- `MarkAsRead(messageId)` - Mark as read
- `StartTyping(conversationId)` - Start typing indicator
- `StopTyping(conversationId)` - Stop typing indicator

#### Server-to-Client Events
- `ReceiveDirectMessage` - New DM received
- `ReceiveGroupMessage` - New group message
- `MessageEdited` - Message edited
- `MessageDeleted` - Message deleted
- `UserOnline` - User came online
- `UserOffline` - User went offline
- `TypingStarted` - User started typing
- `TypingStopped` - User stopped typing

For detailed API documentation, see [backend/API.md](backend/API.md)

---

## 📁 Project Structure

### Backend Structure

```
backend/
├── ChatApp.API/                      # Web API Project
│   ├── Controllers/
│   │   ├── AuthController.cs         # Authentication endpoints
│   │   ├── UsersController.cs        # User management
│   │   ├── GroupsController.cs       # Group management
│   │   └── MessagesController.cs     # Message retrieval
│   ├── Middleware/
│   │   └── ExceptionMiddleware.cs    # Global error handling
│   ├── Program.cs                    # App configuration
│   └── appsettings.json              # Configuration
│
├── ChatApp.Application/              # Application Layer
│   ├── Common/
│   │   ├── Interfaces/               # Service interfaces
│   │   └── Models/                   # Result models
│   └── DTOs/                         # Data transfer objects
│
├── ChatApp.Domain/                   # Domain Layer
│   └── Entities/                     # Domain entities
│       ├── User.cs
│       ├── Message.cs
│       ├── Group.cs
│       └── GroupMember.cs
│
└── ChatApp.Infrastructure/           # Infrastructure Layer
    ├── Data/
    │   ├── AppDbContext.cs           # EF Core context
    │   └── Migrations/               # Database migrations
    ├── Services/                     # Service implementations
    │   ├── AuthService.cs
    │   ├── UserService.cs
    │   ├── GroupService.cs
    │   ├── MessageService.cs
    │   ├── TokenService.cs
    │   └── PasswordService.cs
    └── Hubs/
        └── ChatHub.cs                # SignalR hub
```

### Frontend Structure

```
frontend/
├── src/
│   ├── app/
│   │   ├── components/               # UI components
│   │   ├── services/                 # Angular services
│   │   ├── models/                   # TypeScript interfaces
│   │   ├── guards/                   # Route guards
│   │   └── interceptors/             # HTTP interceptors
│   ├── assets/                       # Static assets
│   ├── environments/                 # Environment configs
│   └── styles.css                    # Global styles
├── angular.json                      # Angular configuration
├── package.json                      # Dependencies
└── tailwind.config.js                # Tailwind configuration
```

---

## 🧪 Testing

### Backend Tests
```bash
cd backend
dotnet test
```

### Frontend Tests
```bash
cd frontend
npm test
```

---

## 🔒 Security Features

- **Password Hashing**: BCrypt with salt rounds
- **JWT Authentication**: Secure token-based auth
- **CORS Protection**: Configured allowed origins
- **SQL Injection Prevention**: EF Core parameterized queries
- **XSS Protection**: Input validation and sanitization
- **HTTPS**: Enforced in production

---

## 🚢 Deployment

### Backend Deployment

#### Publish the API
```bash
cd backend/ChatApp.API
dotnet publish -c Release -o ./publish
```

#### Update Production Settings
- Set strong JWT secret key
- Configure production database connection
- Update CORS allowed origins
- Enable HTTPS redirection

### Frontend Deployment

#### Build for Production
```bash
cd frontend
ng build --configuration production
```

Output will be in `frontend/dist/`

#### Deploy to:
- **Azure App Service**
- **AWS Elastic Beanstalk**
- **Heroku**
- **Netlify** (frontend)
- **Vercel** (frontend)

---

## 🐛 Troubleshooting

### Database Connection Issues
```bash
# Test SQL Server connection
sqlcmd -S localhost -U your_username -P your_password

# Recreate database
dotnet ef database drop
dotnet ef database update
```

### CORS Errors
- Ensure frontend URL is in `appsettings.json` CORS settings
- Check browser console for specific CORS errors
- Verify API is running on correct port

### SignalR Connection Issues
- Check JWT token is valid
- Verify WebSocket support in browser
- Check firewall/proxy settings

### Port Already in Use
```bash
# Backend (Windows)
netstat -ano | findstr :7001
taskkill /PID <PID> /F

# Frontend
# Change port in angular.json or use:
ng serve --port 4300
```

---

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

### Coding Standards
- Follow C# coding conventions for backend
- Follow Angular style guide for frontend
- Write meaningful commit messages
- Add tests for new features
- Update documentation

---

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 👨‍💻 Author

**Muhammad Usman**
- GitHub: [@Usman78625](https://github.com/Usman78625)

---

## 🙏 Acknowledgments

- [Angular](https://angular.io/)
- [.NET](https://dotnet.microsoft.com/)
- [SignalR](https://dotnet.microsoft.com/apps/aspnet/signalr)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [Tailwind CSS](https://tailwindcss.com/)

---

## 📞 Support

If you have any questions or issues, please:
1. Check the [API Documentation](backend/API.md)
2. Search existing [Issues](https://github.com/Usman78625/chatApp/issues)
3. Create a new issue if needed

---

## 🗺️ Roadmap

- [ ] File/image sharing
- [ ] Voice/video calls
- [ ] Message reactions (emoji)
- [ ] User blocking
- [ ] Message search
- [ ] Push notifications
- [ ] Dark mode
- [ ] Mobile app (React Native)
- [ ] End-to-end encryption
- [ ] Message threading

---

**⭐ If you find this project useful, please consider giving it a star!**
