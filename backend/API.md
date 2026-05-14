# ChatApp API Documentation

## Base URL
```
https://localhost:7001/api
```

## Authentication
All endpoints except `/auth/register` and `/auth/login` require JWT Bearer token:

```
Authorization: Bearer <token>
```

Token valid for **7 days** from issue.

---

## Authentication Endpoints

### Register User
Create a new user account.

**Endpoint:** `POST /auth/register`

**Request Body:**
```json
{
  "username": "string (2-50 chars)",
  "email": "string (valid email)",
  "password": "string (min 8 chars, uppercase, lowercase, number, special)"
}
```

**Success Response (200):**
```json
{
  "user": {
    "id": "uuid",
    "username": "alice",
    "email": "alice@example.com",
    "avatarColor": "#FF5733",
    "isOnline": true,
    "lastSeen": "2026-04-17T10:30:00Z",
    "createdAt": "2026-04-17T10:30:00Z"
  },
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Error Response (400):**
```json
{
  "error": "Email already registered"
}
```

---

### Login User
Authenticate and receive JWT token.

**Endpoint:** `POST /auth/login`

**Request Body:**
```json
{
  "email": "alice@example.com",
  "password": "Password123!"
}
```

**Success Response (200):**
```json
{
  "user": {
    "id": "uuid",
    "username": "alice",
    "email": "alice@example.com",
    "avatarColor": "#FF5733",
    "isOnline": true,
    "lastSeen": "2026-04-17T10:30:00Z",
    "createdAt": "2026-04-17T10:00:00Z"
  },
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Error Response (401):**
```json
{
  "error": "Invalid credentials"
}
```

---

### Get Current User
Retrieve authenticated user info.

**Endpoint:** `GET /auth/me`

**Authorization:** Required ✅

**Success Response (200):**
```json
{
  "id": "uuid",
  "username": "alice",
  "email": "alice@example.com",
  "avatarColor": "#FF5733",
  "isOnline": true,
  "lastSeen": "2026-04-17T10:30:00Z",
  "createdAt": "2026-04-17T10:00:00Z"
}
```

---

## User Endpoints

### Search Users
Find users by username (partial match).

**Endpoint:** `GET /users/search?username=al`

**Authorization:** Required ✅

**Query Parameters:**
- `username` (required) - Search term (2+ chars)

**Success Response (200):**
```json
[
  {
    "id": "uuid",
    "username": "alice",
    "email": "alice@example.com",
    "avatarColor": "#FF5733",
    "isOnline": true,
    "lastSeen": "2026-04-17T10:30:00Z",
    "createdAt": "2026-04-17T10:00:00Z"
  }
]
```

---

### Get Online Users
List all currently online users.

**Endpoint:** `GET /users/online`

**Authorization:** Required ✅

**Success Response (200):**
```json
[
  {
    "id": "uuid",
    "username": "bob",
    "email": "bob@example.com",
    "avatarColor": "#33FF57",
    "isOnline": true,
    "lastSeen": "2026-04-17T10:40:00Z",
    "createdAt": "2026-04-17T10:00:00Z"
  }
]
```

---

### Get User by ID
Retrieve specific user info.

**Endpoint:** `GET /users/{id}`

**Authorization:** Required ✅

**URL Parameters:**
- `id` - User GUID

**Success Response (200):**
```json
{
  "id": "uuid",
  "username": "alice",
  "email": "alice@example.com",
  "avatarColor": "#FF5733",
  "isOnline": true,
  "lastSeen": "2026-04-17T10:30:00Z",
  "createdAt": "2026-04-17T10:00:00Z"
}
```

---

## Group Endpoints

### Create Group
Create new chat group.

**Endpoint:** `POST /groups`

**Authorization:** Required ✅

**Request Body:**
```json
{
  "name": "Dev Team",
  "description": "Backend developers",
  "memberIds": ["uuid1", "uuid2"]
}
```

**Success Response (201):**
```json
{
  "id": "uuid",
  "name": "Dev Team",
  "description": "Backend developers",
  "createdById": "uuid",
  "createdAt": "2026-04-17T10:30:00Z",
  "memberCount": 3
}
```

---

### Get User's Groups
List all groups user is member of.

**Endpoint:** `GET /groups`

**Authorization:** Required ✅

**Success Response (200):**
```json
[
  {
    "id": "uuid",
    "name": "Dev Team",
    "description": "Backend developers",
    "createdById": "uuid",
    "createdAt": "2026-04-17T10:00:00Z",
    "memberCount": 3
  }
]
```

---

### Get Group Details
Retrieve group with member list.

**Endpoint:** `GET /groups/{id}`

**Authorization:** Required ✅

**URL Parameters:**
- `id` - Group GUID

**Success Response (200):**
```json
{
  "id": "uuid",
  "name": "Dev Team",
  "description": "Backend developers",
  "createdById": "uuid",
  "createdAt": "2026-04-17T10:00:00Z",
  "members": [
    {
      "id": "uuid",
      "username": "alice",
      "role": "Owner",
      "joinedAt": "2026-04-17T10:00:00Z"
    }
  ]
}
```

---

### Add Group Member
Add user to group.

**Endpoint:** `POST /groups/{id}/members`

**Authorization:** Required ✅

**URL Parameters:**
- `id` - Group GUID

**Request Body:**
```json
{
  "userId": "uuid"
}
```

**Success Response (200):**
```json
{
  "message": "Member added successfully"
}
```

---

### Remove Group Member
Remove user from group.

**Endpoint:** `DELETE /groups/{id}/members/{userId}`

**Authorization:** Required ✅

**URL Parameters:**
- `id` - Group GUID
- `userId` - User GUID to remove

**Success Response (200):**
```json
{
  "message": "Member removed successfully"
}
```

---

## Message Endpoints

### Get Group Messages
Retrieve messages for a group (paginated).

**Endpoint:** `GET /messages/group/{groupId}`

**Authorization:** Required ✅

**URL Parameters:**
- `groupId` - Group GUID

**Query Parameters:**
- `page` (default: 1)
- `pageSize` (default: 50, max: 100)

**Success Response (200):**
```json
{
  "messages": [
    {
      "id": "uuid",
      "senderId": "uuid",
      "senderUsername": "alice",
      "groupId": "uuid",
      "recipientId": null,
      "content": "Hello world!",
      "isDeleted": false,
      "createdAt": "2026-04-17T10:30:00Z",
      "updatedAt": null,
      "readReceipts": [
        {
          "userId": "uuid",
          "username": "bob",
          "readAt": "2026-04-17T10:35:00Z"
        }
      ]
    }
  ],
  "totalCount": 150,
  "page": 1,
  "pageSize": 50
}
```

---

### Get Direct Messages
Retrieve DM thread with user (paginated).

**Endpoint:** `GET /messages/direct/{userId}`

**Authorization:** Required ✅

**URL Parameters:**
- `userId` - User GUID to get DMs with

**Query Parameters:**
- `page` (default: 1)
- `pageSize` (default: 50, max: 100)

**Success Response (200):**
```json
{
  "messages": [
    {
      "id": "uuid",
      "senderId": "uuid",
      "senderUsername": "alice",
      "groupId": null,
      "recipientId": "uuid",
      "content": "Hey, how are you?",
      "isDeleted": false,
      "createdAt": "2026-04-17T10:30:00Z",
      "updatedAt": null,
      "readReceipts": []
    }
  ],
  "totalCount": 25,
  "page": 1,
  "pageSize": 50
}
```

---

## SignalR Hub Events

### Connection
WebSocket hub for real-time communication.

**Hub URL:** `/hubs/chat`

**Authentication:** JWT token via query string: `?access_token=<token>`

---

### Server-to-Client Events

#### ReceiveDirectMessage
New direct message received.

```typescript
client.on('ReceiveDirectMessage', (message: Message) => {
  // Handle DM
});
```

**Message Object:**
```json
{
  "id": "uuid",
  "senderId": "uuid",
  "senderUsername": "alice",
  "recipientId": "uuid",
  "content": "Hello!",
  "isDeleted": false,
  "createdAt": "2026-04-17T10:30:00Z",
  "readReceipts": []
}
```

---

#### ReceiveGroupMessage
New group message received.

```typescript
client.on('ReceiveGroupMessage', (message: Message) => {
  // Handle group message
});
```

---

#### MessageEdited
Message was edited.

```typescript
client.on('MessageEdited', (messageId: string, newContent: string) => {
  // Update message content
});
```

---

#### MessageDeleted
Message was deleted (soft).

```typescript
client.on('MessageDeleted', (messageId: string) => {
  // Mark message as deleted
});
```

---

#### UserOnline
User came online.

```typescript
client.on('UserOnline', (userId: string) => {
  // Update user status to online
});
```

---

#### UserOffline
User went offline.

```typescript
client.on('UserOffline', (userId: string) => {
  // Update user status to offline
});
```

---

#### TypingStarted
User started typing.

```typescript
client.on('TypingStarted', (data: { userId: string; conversationId: string }) => {
  // Show typing indicator
});
```

---

#### TypingStopped
User stopped typing.

```typescript
client.on('TypingStopped', (data: { userId: string; conversationId: string }) => {
  // Hide typing indicator
});
```

---

### Client-to-Server Methods

#### JoinGroup(groupId)
Subscribe to group messages.

```typescript
await connection.invoke('JoinGroup', groupId);
```

---

#### LeaveGroup(groupId)
Unsubscribe from group messages.

```typescript
await connection.invoke('LeaveGroup', groupId);
```

---

#### SendDirectMessage(recipientId, content)
Send DM.

```typescript
await connection.invoke('SendDirectMessage', recipientId, 'Hello!');
```

---

#### SendGroupMessage(groupId, content)
Send group message.

```typescript
await connection.invoke('SendGroupMessage', groupId, 'Hello everyone!');
```

---

#### EditMessage(messageId, newContent)
Edit message.

```typescript
await connection.invoke('EditMessage', messageId, 'Edited text');
```

---

#### DeleteMessage(messageId)
Delete message (soft delete).

```typescript
await connection.invoke('DeleteMessage', messageId);
```

---

#### MarkAsRead(messageId)
Mark message as read.

```typescript
await connection.invoke('MarkAsRead', messageId);
```

---

#### StartTyping(conversationId)
Notify typing started.

```typescript
await connection.invoke('StartTyping', conversationId);
```

---

#### StopTyping(conversationId)
Notify typing stopped.

```typescript
await connection.invoke('StopTyping', conversationId);
```

---

## Error Handling

### HTTP Error Responses

**400 Bad Request**
```json
{
  "error": "Validation error message"
}
```

**401 Unauthorized**
```json
{
  "error": "Invalid or expired token"
}
```

**403 Forbidden**
```json
{
  "error": "User does not have permission"
}
```

**404 Not Found**
```json
{
  "error": "Resource not found"
}
```

**500 Internal Server Error**
```json
{
  "error": "An unexpected error occurred"
}
```

---

## Rate Limiting
No rate limiting configured (development).

For production, implement:
- Per-user API call limits
- SignalR connection limits
- Message rate limits (anti-spam)

---

## CORS Configuration

**Allowed Origin:** `http://localhost:4200`

**Allowed Methods:** GET, POST, PUT, DELETE, OPTIONS

**Allowed Headers:** Content-Type, Authorization

**Credentials:** Enabled

---

**API Version:** 1.0.0  
**Last Updated:** 2026-04-17  
**Status:** Production-Ready
