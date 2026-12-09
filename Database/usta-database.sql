IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] int NOT NULL IDENTITY,
        [FullName] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [Roles] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [ServiceCategories] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_ServiceCategories] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [UserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_UserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [UserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] int NOT NULL,
        CONSTRAINT [PK_UserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_UserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [UserTokens] (
        [UserId] int NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_UserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_UserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [RoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_RoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleClaims_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [UserRoles] (
        [UserId] int NOT NULL,
        [RoleId] int NOT NULL,
        CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_UserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [TechnicianProfiles] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [CategoryId] int NOT NULL,
        [DisplayName] nvarchar(150) NOT NULL,
        [Bio] nvarchar(1000) NULL,
        [WorkArea] nvarchar(200) NOT NULL,
        [Latitude] float NULL,
        [Longitude] float NULL,
        [ContactPhone] nvarchar(20) NOT NULL,
        [ApprovalStatus] nvarchar(30) NOT NULL DEFAULT N'Pending',
        [ReviewedAt] datetime2 NULL,
        [CancellationsCount] int NOT NULL DEFAULT 0,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_TechnicianProfiles] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_TechnicianProfiles_CancellationsCount] CHECK ([CancellationsCount] >= 0),
        CONSTRAINT [CK_TechnicianProfiles_Latitude] CHECK ([Latitude] IS NULL OR ([Latitude] >= -90 AND [Latitude] <= 90)),
        CONSTRAINT [CK_TechnicianProfiles_Longitude] CHECK ([Longitude] IS NULL OR ([Longitude] >= -180 AND [Longitude] <= 180)),
        CONSTRAINT [FK_TechnicianProfiles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TechnicianProfiles_ServiceCategories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [ServiceCategories] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [PortfolioPhotos] (
        [Id] int NOT NULL IDENTITY,
        [TechnicianProfileId] int NOT NULL,
        [FilePath] nvarchar(500) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_PortfolioPhotos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PortfolioPhotos_TechnicianProfiles_TechnicianProfileId] FOREIGN KEY ([TechnicianProfileId]) REFERENCES [TechnicianProfiles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [ProfileEditRequests] (
        [Id] int NOT NULL IDENTITY,
        [TechnicianProfileId] int NOT NULL,
        [CategoryId] int NOT NULL,
        [DisplayName] nvarchar(150) NOT NULL,
        [Bio] nvarchar(1000) NULL,
        [WorkArea] nvarchar(200) NOT NULL,
        [Latitude] float NULL,
        [Longitude] float NULL,
        [ContactPhone] nvarchar(20) NOT NULL,
        [Status] nvarchar(30) NOT NULL DEFAULT N'Pending',
        [ReviewedAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_ProfileEditRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ProfileEditRequests_Latitude] CHECK ([Latitude] IS NULL OR ([Latitude] >= -90 AND [Latitude] <= 90)),
        CONSTRAINT [CK_ProfileEditRequests_Longitude] CHECK ([Longitude] IS NULL OR ([Longitude] >= -180 AND [Longitude] <= 180)),
        CONSTRAINT [FK_ProfileEditRequests_ServiceCategories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [ServiceCategories] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ProfileEditRequests_TechnicianProfiles_TechnicianProfileId] FOREIGN KEY ([TechnicianProfileId]) REFERENCES [TechnicianProfiles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [ServiceRequests] (
        [Id] int NOT NULL IDENTITY,
        [CustomerId] int NOT NULL,
        [TechnicianProfileId] int NOT NULL,
        [Description] nvarchar(2000) NOT NULL,
        [Status] nvarchar(30) NOT NULL DEFAULT N'Pending',
        [CancelledByUserId] int NULL,
        [FinalPrice] decimal(18,2) NULL,
        [CancellationReason] nvarchar(500) NULL,
        [Latitude] float NOT NULL,
        [Longitude] float NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_ServiceRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ServiceRequests_FinalPrice] CHECK ([FinalPrice] IS NULL OR [FinalPrice] >= 0),
        CONSTRAINT [CK_ServiceRequests_Latitude] CHECK ([Latitude] >= -90 AND [Latitude] <= 90),
        CONSTRAINT [CK_ServiceRequests_Longitude] CHECK ([Longitude] >= -180 AND [Longitude] <= 180),
        CONSTRAINT [FK_ServiceRequests_AspNetUsers_CancelledByUserId] FOREIGN KEY ([CancelledByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ServiceRequests_AspNetUsers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ServiceRequests_TechnicianProfiles_TechnicianProfileId] FOREIGN KEY ([TechnicianProfileId]) REFERENCES [TechnicianProfiles] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [TechnicianDocuments] (
        [Id] int NOT NULL IDENTITY,
        [TechnicianProfileId] int NOT NULL,
        [DocumentType] nvarchar(30) NOT NULL,
        [FilePath] nvarchar(500) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_TechnicianDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TechnicianDocuments_TechnicianProfiles_TechnicianProfileId] FOREIGN KEY ([TechnicianProfileId]) REFERENCES [TechnicianProfiles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [TechnicianServices] (
        [Id] int NOT NULL IDENTITY,
        [TechnicianProfileId] int NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_TechnicianServices] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_TechnicianServices_Price] CHECK ([Price] > 0),
        CONSTRAINT [FK_TechnicianServices_TechnicianProfiles_TechnicianProfileId] FOREIGN KEY ([TechnicianProfileId]) REFERENCES [TechnicianProfiles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [WorkingHours] (
        [Id] int NOT NULL IDENTITY,
        [TechnicianProfileId] int NOT NULL,
        [DayOfWeek] int NOT NULL,
        [IsDayOff] bit NOT NULL DEFAULT CAST(0 AS bit),
        [StartTime] time NULL,
        [EndTime] time NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_WorkingHours] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_WorkingHours_TechnicianProfiles_TechnicianProfileId] FOREIGN KEY ([TechnicianProfileId]) REFERENCES [TechnicianProfiles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [ChatMessages] (
        [Id] int NOT NULL IDENTITY,
        [SenderId] int NOT NULL,
        [ReceiverId] int NOT NULL,
        [ServiceRequestId] int NOT NULL,
        [Body] nvarchar(2000) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_ChatMessages] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ChatMessages_DifferentUsers] CHECK ([SenderId] <> [ReceiverId]),
        CONSTRAINT [FK_ChatMessages_AspNetUsers_ReceiverId] FOREIGN KEY ([ReceiverId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ChatMessages_AspNetUsers_SenderId] FOREIGN KEY ([SenderId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ChatMessages_ServiceRequests_ServiceRequestId] FOREIGN KEY ([ServiceRequestId]) REFERENCES [ServiceRequests] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [Complaints] (
        [Id] int NOT NULL IDENTITY,
        [SubmittedByUserId] int NOT NULL,
        [ServiceRequestId] int NULL,
        [Subject] nvarchar(200) NOT NULL,
        [Details] nvarchar(2000) NOT NULL,
        [Status] nvarchar(30) NOT NULL DEFAULT N'Open',
        [AdminResponse] nvarchar(2000) NULL,
        [ActionTaken] nvarchar(500) NULL,
        [HandledByAdminId] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Complaints] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Complaints_AspNetUsers_HandledByAdminId] FOREIGN KEY ([HandledByAdminId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Complaints_AspNetUsers_SubmittedByUserId] FOREIGN KEY ([SubmittedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Complaints_ServiceRequests_ServiceRequestId] FOREIGN KEY ([ServiceRequestId]) REFERENCES [ServiceRequests] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [Payments] (
        [Id] int NOT NULL IDENTITY,
        [ServiceRequestId] int NOT NULL,
        [Method] nvarchar(30) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [PaidAt] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Payments] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Payments_Amount] CHECK ([Amount] >= 0),
        CONSTRAINT [FK_Payments_ServiceRequests_ServiceRequestId] FOREIGN KEY ([ServiceRequestId]) REFERENCES [ServiceRequests] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE TABLE [Reviews] (
        [Id] int NOT NULL IDENTITY,
        [ServiceRequestId] int NOT NULL,
        [CustomerId] int NOT NULL,
        [TechnicianProfileId] int NOT NULL,
        [Stars] int NOT NULL,
        [Comment] nvarchar(1000) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Reviews] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Reviews_Stars] CHECK ([Stars] >= 1 AND [Stars] <= 5),
        CONSTRAINT [FK_Reviews_AspNetUsers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Reviews_ServiceRequests_ServiceRequestId] FOREIGN KEY ([ServiceRequestId]) REFERENCES [ServiceRequests] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Reviews_TechnicianProfiles_TechnicianProfileId] FOREIGN KEY ([TechnicianProfileId]) REFERENCES [TechnicianProfiles] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ChatMessages_ReceiverId] ON [ChatMessages] ([ReceiverId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ChatMessages_SenderId] ON [ChatMessages] ([SenderId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ChatMessages_ServiceRequestId] ON [ChatMessages] ([ServiceRequestId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Complaints_HandledByAdminId] ON [Complaints] ([HandledByAdminId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Complaints_ServiceRequestId] ON [Complaints] ([ServiceRequestId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Complaints_SubmittedByUserId] ON [Complaints] ([SubmittedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Payments_ServiceRequestId] ON [Payments] ([ServiceRequestId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PortfolioPhotos_TechnicianProfileId] ON [PortfolioPhotos] ([TechnicianProfileId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ProfileEditRequests_CategoryId] ON [ProfileEditRequests] ([CategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_ProfileEditRequests_TechnicianProfileId] ON [ProfileEditRequests] ([TechnicianProfileId]) WHERE [Status] = ''Pending''');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reviews_CustomerId] ON [Reviews] ([CustomerId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Reviews_ServiceRequestId] ON [Reviews] ([ServiceRequestId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reviews_TechnicianProfileId] ON [Reviews] ([TechnicianProfileId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RoleClaims_RoleId] ON [RoleClaims] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [Roles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ServiceRequests_CancelledByUserId] ON [ServiceRequests] ([CancelledByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ServiceRequests_CustomerId] ON [ServiceRequests] ([CustomerId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ServiceRequests_TechnicianProfileId] ON [ServiceRequests] ([TechnicianProfileId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TechnicianDocuments_TechnicianProfileId] ON [TechnicianDocuments] ([TechnicianProfileId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TechnicianProfiles_CategoryId] ON [TechnicianProfiles] ([CategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TechnicianProfiles_UserId] ON [TechnicianProfiles] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TechnicianServices_TechnicianProfileId] ON [TechnicianServices] ([TechnicianProfileId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserClaims_UserId] ON [UserClaims] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserLogins_UserId] ON [UserLogins] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_WorkingHours_TechnicianProfileId_DayOfWeek] ON [WorkingHours] ([TechnicianProfileId], [DayOfWeek]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112055156_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261112055156_InitialCreate', N'8.0.34');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [ChatMessages] DROP CONSTRAINT [FK_ChatMessages_AspNetUsers_ReceiverId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [ChatMessages] DROP CONSTRAINT [FK_ChatMessages_AspNetUsers_SenderId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [Complaints] DROP CONSTRAINT [FK_Complaints_AspNetUsers_HandledByAdminId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [Complaints] DROP CONSTRAINT [FK_Complaints_AspNetUsers_SubmittedByUserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [Reviews] DROP CONSTRAINT [FK_Reviews_AspNetUsers_CustomerId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [ServiceRequests] DROP CONSTRAINT [FK_ServiceRequests_AspNetUsers_CancelledByUserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [ServiceRequests] DROP CONSTRAINT [FK_ServiceRequests_AspNetUsers_CustomerId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [TechnicianProfiles] DROP CONSTRAINT [FK_TechnicianProfiles_AspNetUsers_UserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [UserClaims] DROP CONSTRAINT [FK_UserClaims_AspNetUsers_UserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [UserLogins] DROP CONSTRAINT [FK_UserLogins_AspNetUsers_UserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [UserRoles] DROP CONSTRAINT [FK_UserRoles_AspNetUsers_UserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [UserTokens] DROP CONSTRAINT [FK_UserTokens_AspNetUsers_UserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [AspNetUsers] DROP CONSTRAINT [PK_AspNetUsers];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    DROP INDEX [EmailIndex] ON [AspNetUsers];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    EXEC sp_rename N'[AspNetUsers]', N'Users';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ServiceCategories]') AND [c].[name] = N'Name');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [ServiceCategories] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [ServiceCategories] ALTER COLUMN [Name] nvarchar(100) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ServiceCategories]') AND [c].[name] = N'Description');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [ServiceCategories] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [ServiceCategories] ALTER COLUMN [Description] nvarchar(500) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'PhoneNumber');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT [' + @var2 + '];');
    EXEC(N'UPDATE [Users] SET [PhoneNumber] = N'''' WHERE [PhoneNumber] IS NULL');
    ALTER TABLE [Users] ALTER COLUMN [PhoneNumber] nvarchar(20) NOT NULL;
    ALTER TABLE [Users] ADD DEFAULT N'' FOR [PhoneNumber];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'FullName');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [Users] ALTER COLUMN [FullName] nvarchar(150) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'Email');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT [' + @var4 + '];');
    EXEC(N'UPDATE [Users] SET [Email] = N'''' WHERE [Email] IS NULL');
    ALTER TABLE [Users] ALTER COLUMN [Email] nvarchar(256) NOT NULL;
    ALTER TABLE [Users] ADD DEFAULT N'' FOR [Email];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [Users] ADD CONSTRAINT [PK_Users] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConcurrencyStamp', N'Name', N'NormalizedName') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] ON;
    EXEC(N'INSERT INTO [Roles] ([Id], [ConcurrencyStamp], [Name], [NormalizedName])
    VALUES (1, N''role-customer'', N''Customer'', N''CUSTOMER''),
    (2, N''role-technician'', N''Technician'', N''TECHNICIAN''),
    (3, N''role-admin'', N''Admin'', N''ADMIN'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConcurrencyStamp', N'Name', N'NormalizedName') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Description', N'IsActive', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceCategories]'))
        SET IDENTITY_INSERT [ServiceCategories] ON;
    EXEC(N'INSERT INTO [ServiceCategories] ([Id], [CreatedAt], [Description], [IsActive], [Name])
    VALUES (1, ''2026-11-01T00:00:00.0000000Z'', NULL, CAST(1 AS bit), N''Electricity''),
    (2, ''2026-11-01T00:00:00.0000000Z'', NULL, CAST(1 AS bit), N''Plumbing''),
    (3, ''2026-11-01T00:00:00.0000000Z'', NULL, CAST(1 AS bit), N''Air Conditioning''),
    (4, ''2026-11-01T00:00:00.0000000Z'', NULL, CAST(1 AS bit), N''Gas''),
    (5, ''2026-11-01T00:00:00.0000000Z'', NULL, CAST(1 AS bit), N''Carpentry'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Description', N'IsActive', N'Name') AND [object_id] = OBJECT_ID(N'[ServiceCategories]'))
        SET IDENTITY_INSERT [ServiceCategories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    EXEC(N'ALTER TABLE [WorkingHours] ADD CONSTRAINT [CK_WorkingHours_Times] CHECK ([IsDayOff] = 1 OR ([StartTime] IS NOT NULL AND [EndTime] IS NOT NULL AND [EndTime] > [StartTime]))');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    EXEC(N'ALTER TABLE [ServiceRequests] ADD CONSTRAINT [CK_ServiceRequests_CancelledBy] CHECK ([Status] <> ''Cancelled'' OR [CancelledByUserId] IS NOT NULL)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    EXEC(N'ALTER TABLE [ServiceRequests] ADD CONSTRAINT [CK_ServiceRequests_CompletedPrice] CHECK ([Status] <> ''Completed'' OR [FinalPrice] IS NOT NULL)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ServiceCategories_Name] ON [ServiceCategories] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    EXEC(N'ALTER TABLE [Complaints] ADD CONSTRAINT [CK_Complaints_ClosedRequiresResponse] CHECK ([Status] <> ''Closed'' OR ([AdminResponse] IS NOT NULL AND [ActionTaken] IS NOT NULL))');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [EmailIndex] ON [Users] ([NormalizedEmail]) WHERE [NormalizedEmail] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_PhoneNumber] ON [Users] ([PhoneNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    EXEC(N'ALTER TABLE [Users] ADD CONSTRAINT [CK_Users_PhoneNumber_Digits] CHECK ([PhoneNumber] NOT LIKE ''%[^0-9]%'')');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [ChatMessages] ADD CONSTRAINT [FK_ChatMessages_Users_ReceiverId] FOREIGN KEY ([ReceiverId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [ChatMessages] ADD CONSTRAINT [FK_ChatMessages_Users_SenderId] FOREIGN KEY ([SenderId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [Complaints] ADD CONSTRAINT [FK_Complaints_Users_HandledByAdminId] FOREIGN KEY ([HandledByAdminId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [Complaints] ADD CONSTRAINT [FK_Complaints_Users_SubmittedByUserId] FOREIGN KEY ([SubmittedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [Reviews] ADD CONSTRAINT [FK_Reviews_Users_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [ServiceRequests] ADD CONSTRAINT [FK_ServiceRequests_Users_CancelledByUserId] FOREIGN KEY ([CancelledByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [ServiceRequests] ADD CONSTRAINT [FK_ServiceRequests_Users_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [TechnicianProfiles] ADD CONSTRAINT [FK_TechnicianProfiles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [UserClaims] ADD CONSTRAINT [FK_UserClaims_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [UserLogins] ADD CONSTRAINT [FK_UserLogins_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [UserRoles] ADD CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    ALTER TABLE [UserTokens] ADD CONSTRAINT [FK_UserTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113224920_TaskaMvp'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261113224920_TaskaMvp', N'8.0.34');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    ALTER TABLE [Users] ADD [DeletedAt] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    ALTER TABLE [Users] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    ALTER TABLE [Users] ADD [RestoreRequestedAt] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    ALTER TABLE [TechnicianProfiles] ADD [NoShowCount] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    ALTER TABLE [ServiceRequests] ADD [EstimatedPrice] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    ALTER TABLE [ServiceRequests] ADD [PreferredAt] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    ALTER TABLE [ServiceRequests] ADD [ProposedAt] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    ALTER TABLE [ServiceRequests] ADD [ScheduledAt] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    ALTER TABLE [ServiceRequests] ADD [TechnicianRespondedAt] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    CREATE TABLE [AdminActionLogs] (
        [Id] int NOT NULL IDENTITY,
        [AdminId] int NULL,
        [AdminName] nvarchar(150) NOT NULL,
        [Action] nvarchar(40) NOT NULL,
        [TargetName] nvarchar(200) NOT NULL,
        [TargetId] int NOT NULL,
        [Note] nvarchar(1000) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_AdminActionLogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AdminActionLogs_Users_AdminId] FOREIGN KEY ([AdminId]) REFERENCES [Users] ([Id]) ON DELETE SET NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    CREATE TABLE [Notifications] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [MessageKey] nvarchar(300) NOT NULL,
        [ServiceRequestId] int NULL,
        [Url] nvarchar(300) NOT NULL,
        [IsRead] bit NOT NULL DEFAULT CAST(0 AS bit),
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notifications_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    CREATE TABLE [RequestPhotos] (
        [Id] int NOT NULL IDENTITY,
        [ServiceRequestId] int NOT NULL,
        [FilePath] nvarchar(500) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_RequestPhotos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RequestPhotos_ServiceRequests_ServiceRequestId] FOREIGN KEY ([ServiceRequestId]) REFERENCES [ServiceRequests] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    EXEC(N'ALTER TABLE [TechnicianProfiles] ADD CONSTRAINT [CK_TechnicianProfiles_NoShowCount] CHECK ([NoShowCount] >= 0)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    EXEC(N'ALTER TABLE [ServiceRequests] ADD CONSTRAINT [CK_ServiceRequests_EstimatedPrice] CHECK ([EstimatedPrice] IS NULL OR [EstimatedPrice] >= 0)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    EXEC(N'ALTER TABLE [ServiceRequests] ADD CONSTRAINT [CK_ServiceRequests_Scheduled] CHECK ([Status] <> ''Scheduled'' OR ([ScheduledAt] IS NOT NULL AND [EstimatedPrice] IS NOT NULL))');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    CREATE INDEX [IX_AdminActionLogs_AdminId] ON [AdminActionLogs] ([AdminId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    CREATE INDEX [IX_Notifications_UserId_IsRead] ON [Notifications] ([UserId], [IsRead]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    CREATE INDEX [IX_RequestPhotos_ServiceRequestId] ON [RequestPhotos] ([ServiceRequestId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261125191816_BusinessFeatures'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261125191816_BusinessFeatures', N'8.0.34');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201171946_StripePayments'
)
BEGIN
    ALTER TABLE [Payments] ADD [StripeSessionId] nvarchar(255) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201171946_StripePayments'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Payments_StripeSessionId] ON [Payments] ([StripeSessionId]) WHERE [StripeSessionId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201171946_StripePayments'
)
BEGIN
    UPDATE [Payments] SET [Method] = 'Card' WHERE [Method] = 'OnlineSimulated'
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201171946_StripePayments'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261201171946_StripePayments', N'8.0.34');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201182732_Wallets'
)
BEGIN
    ALTER TABLE [Users] ADD [StripeAccountId] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201182732_Wallets'
)
BEGIN
    ALTER TABLE [ServiceRequests] ADD [CashRequestedAt] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201182732_Wallets'
)
BEGIN
    ALTER TABLE [Payments] ADD [CustomerFee] decimal(18,2) NOT NULL DEFAULT 0.0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201182732_Wallets'
)
BEGIN
    ALTER TABLE [Payments] ADD [NeedsReview] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201182732_Wallets'
)
BEGIN
    ALTER TABLE [Payments] ADD [ReviewedAt] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201182732_Wallets'
)
BEGIN
    ALTER TABLE [Payments] ADD [TechnicianCommission] decimal(18,2) NOT NULL DEFAULT 0.0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201182732_Wallets'
)
BEGIN
    ALTER TABLE [Payments] ADD [TotalPaid] decimal(18,2) NOT NULL DEFAULT 0.0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201182732_Wallets'
)
BEGIN
    CREATE TABLE [WalletEntries] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Type] nvarchar(30) NOT NULL,
        [ServiceRequestId] int NULL,
        [StripeReference] nvarchar(255) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_WalletEntries] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_WalletEntries_ServiceRequests_ServiceRequestId] FOREIGN KEY ([ServiceRequestId]) REFERENCES [ServiceRequests] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_WalletEntries_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201182732_Wallets'
)
BEGIN
    CREATE INDEX [IX_WalletEntries_ServiceRequestId] ON [WalletEntries] ([ServiceRequestId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201182732_Wallets'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_WalletEntries_StripeReference] ON [WalletEntries] ([StripeReference]) WHERE [StripeReference] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201182732_Wallets'
)
BEGIN
    CREATE INDEX [IX_WalletEntries_UserId] ON [WalletEntries] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201182732_Wallets'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261201182732_Wallets', N'8.0.34');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201201402_RevenueCommission'
)
BEGIN
    DECLARE @var5 sysname;
    SELECT @var5 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Payments]') AND [c].[name] = N'CustomerFee');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [Payments] DROP CONSTRAINT [' + @var5 + '];');
    ALTER TABLE [Payments] DROP COLUMN [CustomerFee];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201201402_RevenueCommission'
)
BEGIN
    DECLARE @var6 sysname;
    SELECT @var6 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Payments]') AND [c].[name] = N'TotalPaid');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [Payments] DROP CONSTRAINT [' + @var6 + '];');
    ALTER TABLE [Payments] DROP COLUMN [TotalPaid];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201201402_RevenueCommission'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261201201402_RevenueCommission', N'8.0.34');
END;
GO

COMMIT;
GO

