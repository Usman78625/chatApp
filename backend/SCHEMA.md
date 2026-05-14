# ChatApp Database Schema

## Overview
SQL Server Express database with 5 core entities supporting real-time chat with user presence, group management, and message read receipts.

## Entities

### 1. Users
User accounts with authentication credentials and profile info.

```sql
CREATE TABLE [Users] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    [Username] NVARCHAR(50) NOT NULL UNIQUE,
    [Email] NVARCHAR(100) NOT NULL UNIQUE,
    [PasswordHash] NVARCHAR(MAX) NOT NULL,
    [AvatarColor] NVARCHAR(7) NOT NULL,
    [IsOnline] BIT NOT NULL DEFAULT 0,
    [LastSeen] DATETIME2 NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

CREATE INDEX [IX_Users_Username] ON [Users]([Username]);
CREATE INDEX [IX_Users_Email] ON [Users]([Email]);
```

**Fields:**
- `Id` - GUID primary key with sequential generation
- `Username` - Unique username (required)
- `Email` - Unique email address (required)
- `PasswordHash` - BCrypt hashed password
- `AvatarColor` - Hex color for user avatar (#RRGGBB)
- `IsOnline` - Current online status
- `LastSeen` - Last activity timestamp
- `CreatedAt` - Account creation timestamp

---

### 2. Groups
Chat group management.

```sql
CREATE TABLE [Groups] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    [Name] NVARCHAR(100) NOT NULL,
    [Description] NVARCHAR(500) NULL,
    [CreatedById] UNIQUEIDENTIFIER NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [FK_Groups_CreatedBy] FOREIGN KEY ([CreatedById]) 
        REFERENCES [Users]([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_Groups_CreatedById] ON [Groups]([CreatedById]);
```

**Fields:**
- `Id` - GUID primary key
- `Name` - Group name (required)
- `Description` - Optional description
- `CreatedById` - Reference to creator (User)
- `CreatedAt` - Creation timestamp

**Relationships:**
- 1:N with GroupMembers (one group has many members)
- 1:N with Messages (one group has many messages)

---

### 3. GroupMembers
Junction table for group membership with roles.

```sql
CREATE TABLE [GroupMembers] (
    [GroupId] UNIQUEIDENTIFIER NOT NULL,
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [Role] NVARCHAR(50) NOT NULL DEFAULT 'Member',
    [JoinedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [PK_GroupMembers] PRIMARY KEY ([GroupId], [UserId]),
    CONSTRAINT [FK_GroupMembers_GroupId] FOREIGN KEY ([GroupId]) 
        REFERENCES [Groups]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_GroupMembers_UserId] FOREIGN KEY ([UserId]) 
        REFERENCES [Users]([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_GroupMembers_UserId] ON [GroupMembers]([UserId]);
```

**Fields:**
- `GroupId` - FK to Groups (composite PK)
- `UserId` - FK to Users (composite PK)
- `Role` - Member role (Admin, Owner, Member)
- `JoinedAt` - When user joined group

**Key:** Composite primary key (GroupId, UserId) prevents duplicate membership

---

### 4. Messages
Chat messages for both direct and group messaging.

```sql
CREATE TABLE [Messages] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    [SenderId] UNIQUEIDENTIFIER NOT NULL,
    [GroupId] UNIQUEIDENTIFIER NULL,
    [RecipientId] UNIQUEIDENTIFIER NULL,
    [Content] NVARCHAR(MAX) NOT NULL,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NULL,
    CONSTRAINT [FK_Messages_SenderId] FOREIGN KEY ([SenderId]) 
        REFERENCES [Users]([Id]) ON DELETE RESTRICT,
    CONSTRAINT [FK_Messages_GroupId] FOREIGN KEY ([GroupId]) 
        REFERENCES [Groups]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Messages_RecipientId] FOREIGN KEY ([RecipientId]) 
        REFERENCES [Users]([Id]) ON DELETE RESTRICT,
    CONSTRAINT [CK_Messages_HasTarget] CHECK 
        (([GroupId] IS NOT NULL AND [RecipientId] IS NULL) OR 
         ([GroupId] IS NULL AND [RecipientId] IS NOT NULL))
);

CREATE INDEX [IX_Messages_SenderId] ON [Messages]([SenderId]);
CREATE INDEX [IX_Messages_GroupId] ON [Messages]([GroupId]);
CREATE INDEX [IX_Messages_RecipientId] ON [Messages]([RecipientId]);
```

**Fields:**
- `Id` - GUID primary key
- `SenderId` - Reference to sender (User) - RESTRICT delete
- `GroupId` - NULL if direct message, FK to Group - CASCADE delete
- `RecipientId` - NULL if group message, FK to User - RESTRICT delete
- `Content` - Message text
- `IsDeleted` - Soft delete flag
- `CreatedAt` - Sent timestamp
- `UpdatedAt` - Last edit timestamp

**Constraints:**
- `CK_Messages_HasTarget` - Ensures exactly one of GroupId or RecipientId is set
- `RESTRICT` on User FKs - Prevents accidental user deletion with messages
- `CASCADE` on GroupId - Deletes all messages when group is deleted

---

### 5. MessageReadReceipts
Track which users have read which messages.

```sql
CREATE TABLE [MessageReadReceipts] (
    [MessageId] UNIQUEIDENTIFIER NOT NULL,
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [ReadAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT [PK_MessageReadReceipts] PRIMARY KEY ([MessageId], [UserId]),
    CONSTRAINT [FK_MessageReadReceipts_MessageId] FOREIGN KEY ([MessageId]) 
        REFERENCES [Messages]([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_MessageReadReceipts_UserId] FOREIGN KEY ([UserId]) 
        REFERENCES [Users]([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_MessageReadReceipts_UserId] ON [MessageReadReceipts]([UserId]);
```

**Fields:**
- `MessageId` - FK to Messages (composite PK)
- `UserId` - FK to Users (composite PK)
- `ReadAt` - When message was marked as read

**Key:** Composite PK ensures one read receipt per message per user

---

## Relationships Diagram

```
Users
├── 1:N → GroupMembers (as UserId)
├── 1:N → Messages (as SenderId - RESTRICT)
├── 1:N → Messages (as RecipientId - RESTRICT)
├── 1:N → Groups (as CreatedById - CASCADE)
└── 1:N → MessageReadReceipts (as UserId - CASCADE)

Groups
├── 1:N → GroupMembers (CASCADE)
├── N:M ← Users (through GroupMembers)
└── 1:N → Messages (as GroupId - CASCADE)

GroupMembers
├── N:1 → Groups (CASCADE)
└── N:1 → Users (CASCADE)

Messages
├── N:1 → Users (as SenderId - RESTRICT)
├── N:1 → Users (as RecipientId - RESTRICT)
├── N:1 → Groups (as GroupId - CASCADE)
└── 1:N → MessageReadReceipts (CASCADE)

MessageReadReceipts
├── N:1 → Messages (CASCADE)
└── N:1 → Users (CASCADE)
```

## Key Design Decisions

### 1. NEWSEQUENTIALID() for Primary Keys
- **Why:** Faster inserts than NEWID() (sequential vs. random)
- **Benefit:** Better clustered index performance
- **Usage:** All entities use UNIQUEIDENTIFIER with NEWSEQUENTIALID()

### 2. Soft Deletes (IsDeleted flag)
- **Why:** Preserve data for audit trails
- **Usage:** Messages are soft-deleted, not removed from DB
- **Query Pattern:** Always filter `WHERE IsDeleted = 0`

### 3. Composite Primary Keys for Junction Tables
- **GroupMembers PK:** (GroupId, UserId)
  - Prevents duplicate group membership
  - Natural key without surrogate GUID
- **MessageReadReceipts PK:** (MessageId, UserId)
  - One receipt per message per user
  - Prevents duplicate read status

### 4. Multiple Cascade Paths with RESTRICT
- **Problem:** SQL Server doesn't allow multiple cascade delete paths to same table
- **Solution:** 
  - Message.SenderId → RESTRICT (never delete users with message history)
  - Message.RecipientId → RESTRICT (preserve DM thread)
  - Message.GroupId → CASCADE (delete group = delete its messages)
- **Benefit:** Protects data integrity while allowing logical cascades

### 5. CHECK Constraint on Messages
- **Constraint:** `(GroupId IS NOT NULL AND RecipientId IS NULL) OR (GroupId IS NULL AND RecipientId IS NOT NULL)`
- **Why:** Every message must target exactly one: either a group OR a user
- **Prevents:** Invalid state (both NULL or both set)

### 6. Unique Indexes on User Attributes
- **Username:** Prevents duplicate usernames
- **Email:** Prevents duplicate emails
- **Benefit:** Fast lookup during login, registration validation

## Data Flow Examples

### Sending a Group Message
1. Insert into Messages: SenderId, GroupId, Content
2. SendAsync to group via SignalR
3. On read: Insert into MessageReadReceipts

### Sending a Direct Message
1. Insert into Messages: SenderId, RecipientId, Content
2. SendAsync to recipient + sender (via SignalR)
3. On read: Insert into MessageReadReceipts

### Creating a Group
1. Insert into Groups: Name, CreatedById
2. Insert into GroupMembers: GroupId, CreatedById (creator joins)
3. Add members via separate GroupMembers inserts

### Deleting a Group
1. Delete from Groups WHERE Id = @id
2. CASCADE automatically deletes:
   - All GroupMembers for this group
   - All Messages in this group
   - All MessageReadReceipts for those messages

### Deleting a User
- **NOT CASCADE** due to RESTRICT on Message FKs
- Must manually archive or transfer messages first
- Preserves message history integrity

## Query Performance

### Recommended Indexes (Already Created)
```sql
-- User lookups
CREATE INDEX [IX_Users_Username] ON [Users]([Username]);
CREATE INDEX [IX_Users_Email] ON [Users]([Email]);

-- Message filtering
CREATE INDEX [IX_Messages_SenderId] ON [Messages]([SenderId]);
CREATE INDEX [IX_Messages_GroupId] ON [Messages]([GroupId]);
CREATE INDEX [IX_Messages_RecipientId] ON [Messages]([RecipientId]);

-- Read receipt lookups
CREATE INDEX [IX_MessageReadReceipts_UserId] ON [MessageReadReceipts]([UserId]);
CREATE INDEX [IX_GroupMembers_UserId] ON [GroupMembers]([UserId]);
CREATE INDEX [IX_Groups_CreatedById] ON [Groups]([CreatedById]);
```

## Migrations

### InitialCreate
- Creates all 5 tables
- Adds constraints and indexes
- Seeds 3 test users (alice, bob, carol)
- Creates "Dev Team" group
- Adds seed messages

### To Apply
```bash
dotnet ef database update --project ChatApp.Infrastructure --startup-project ChatApp.API
```

---

**Database:** SQL Server Express  
**Connection:** DESKTOP-USMAN\SQLEXPRESS  
**Version:** EF Core 8.0.10  
**Status:** Production-Ready
