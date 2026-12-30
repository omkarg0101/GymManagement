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
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE TABLE [GymTenants] (
        [Id] int NOT NULL IDENTITY,
        [GymName] nvarchar(200) NOT NULL,
        [GymShortName] nvarchar(100) NOT NULL,
        [Address] nvarchar(500) NULL,
        [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
        [CreatedDate] datetime NOT NULL DEFAULT ((getdate())),
        [Email] nvarchar(200) NULL,
        [ModifyDate] datetime NULL,
        [Mobile] nvarchar(10) NULL,
        CONSTRAINT [PK__GymTenan__3214EC07D8D64828] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE TABLE [GymSubscriptions] (
        [Id] int NOT NULL IDENTITY,
        [GymTenantId] int NOT NULL,
        [SubscriptionStartDate] date NOT NULL,
        [SubscriptionEndDate] date NOT NULL,
        [PlanType] nvarchar(100) NULL,
        [TotalAmount] decimal(18,2) NOT NULL,
        [TotalAmountPaid] decimal(18,2) NOT NULL,
        [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
        [CreatedDate] datetime NOT NULL DEFAULT ((getdate())),
        CONSTRAINT [PK__GymSubsc__3214EC07AE942DD5] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_GymSubscriptions_GymTenants] FOREIGN KEY ([GymTenantId]) REFERENCES [GymTenants] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE TABLE [GymUsers] (
        [Id] int NOT NULL IDENTITY,
        [GymTenantId] int NOT NULL,
        [Username] nvarchar(100) NOT NULL,
        [PasswordHash] nvarchar(500) NOT NULL,
        [Role] nvarchar(20) NOT NULL,
        [IsActive] bit NOT NULL,
        [TokenVersion] int NOT NULL,
        [CreatedDate] datetime NOT NULL DEFAULT ((getdate())),
        CONSTRAINT [PK_GymUsers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_GymUsers_GymTenants_GymTenantId] FOREIGN KEY ([GymTenantId]) REFERENCES [GymTenants] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE TABLE [Holidays] (
        [Id] int NOT NULL IDENTITY,
        [GymTenantId] int NOT NULL,
        [HolidayName] nvarchar(200) NOT NULL,
        [HolidayDate] date NOT NULL,
        [Description] nvarchar(500) NULL,
        [CreatedDate] datetime NOT NULL DEFAULT ((getdate())),
        CONSTRAINT [PK__Holidays__3214EC07F6FF1B2F] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Holidays_GymTenants] FOREIGN KEY ([GymTenantId]) REFERENCES [GymTenants] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE TABLE [Members] (
        [Id] int NOT NULL IDENTITY,
        [GymTenantId] int NOT NULL,
        [FullName] nvarchar(200) NOT NULL,
        [Mobile] nvarchar(20) NULL,
        [BirthDate] date NULL,
        [PhotoPath] nvarchar(500) NULL,
        [Email] nvarchar(200) NULL,
        [Address] nvarchar(500) NULL,
        [Gender] nvarchar(20) NULL,
        [EmergencyMobile] nvarchar(20) NULL,
        [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
        [CreatedDate] datetime NOT NULL DEFAULT ((getdate())),
        [ModifyDate] datetime NULL,
        CONSTRAINT [PK__Members__3214EC078145FAF6] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Members_GymTenants] FOREIGN KEY ([GymTenantId]) REFERENCES [GymTenants] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE TABLE [MembershipPlans] (
        [Id] int NOT NULL IDENTITY,
        [GymTenantId] int NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [DurationMonths] int NOT NULL,
        [Price] decimal(10,2) NOT NULL,
        [JoiningFee] decimal(10,2) NOT NULL,
        [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
        [CreatedDate] datetime NOT NULL DEFAULT ((getdate())),
        CONSTRAINT [PK_MembershipPlans] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MembershipPlans_GymTenants_GymTenantId] FOREIGN KEY ([GymTenantId]) REFERENCES [GymTenants] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE TABLE [Attendances] (
        [Id] int NOT NULL IDENTITY,
        [MemberId] int NOT NULL,
        [CheckInUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_Attendances] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Attendances_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [Members] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE TABLE [WhatsAppLogs] (
        [Id] int NOT NULL IDENTITY,
        [GymTenantId] int NOT NULL,
        [MemberId] int NULL,
        [MobileNumber] nvarchar(20) NOT NULL,
        [MessageBody] nvarchar(max) NOT NULL,
        [SentDate] datetime NOT NULL DEFAULT ((getdate())),
        [Status] nvarchar(50) NULL,
        [ErrorMessage] nvarchar(max) NULL,
        CONSTRAINT [PK__WhatsApp__3214EC07A5384C5B] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_WhatsAppLogs_GymTenants_GymTenantId] FOREIGN KEY ([GymTenantId]) REFERENCES [GymTenants] ([Id]),
        CONSTRAINT [FK_WhatsAppLogs_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [Members] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE TABLE [MemberSubscription] (
        [Id] int NOT NULL IDENTITY,
        [Member_Id] int NOT NULL,
        [MembershipPlanId] int NOT NULL,
        [CreatedDate] datetime NOT NULL DEFAULT ((getdate())),
        [ModifyDate] datetime NULL,
        [SubscriptionStartDate] date NOT NULL,
        [SubscriptionEndDate] date NOT NULL,
        [Price] decimal(10,2) NOT NULL,
        [JoiningFee] decimal(10,2) NOT NULL,
        CONSTRAINT [PK__MemberSu__3214EC073F710275] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MemberSubscription_Member] FOREIGN KEY ([Member_Id]) REFERENCES [Members] ([Id]),
        CONSTRAINT [FK_MemberSubscription_MembershipPlans_MembershipPlanId] FOREIGN KEY ([MembershipPlanId]) REFERENCES [MembershipPlans] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE TABLE [Payments] (
        [Id] int NOT NULL IDENTITY,
        [MemberSubscriptionId] int NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [PaymentDate] datetime NOT NULL DEFAULT ((getdate())),
        [PaymentMode] nvarchar(50) NULL,
        [Notes] nvarchar(500) NULL,
        CONSTRAINT [PK__Payments__3214EC0783D9A875] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Payments_MemberSubscription] FOREIGN KEY ([MemberSubscriptionId]) REFERENCES [MemberSubscription] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Attendances_CheckInUtc] ON [Attendances] ([CheckInUtc]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Attendances_MemberId_CheckInUtc] ON [Attendances] ([MemberId], [CheckInUtc]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_GymSubscriptions_GymTenantId] ON [GymSubscriptions] ([GymTenantId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UQ__GymTenan__CCF457BA60876C03] ON [GymTenants] ([GymShortName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_GymUsers_GymTenantId_Username] ON [GymUsers] ([GymTenantId], [Username]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Holidays_GymTenantId_HolidayDate] ON [Holidays] ([GymTenantId], [HolidayDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Members_GymTenantId] ON [Members] ([GymTenantId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_MembershipPlans_GymTenantId_Name] ON [MembershipPlans] ([GymTenantId], [Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MemberSubscription_Member_Id] ON [MemberSubscription] ([Member_Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MemberSubscription_MembershipPlanId] ON [MemberSubscription] ([MembershipPlanId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Payments_MemberSubscriptionId] ON [Payments] ([MemberSubscriptionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WhatsAppLogs_GymTenantId] ON [WhatsAppLogs] ([GymTenantId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WhatsAppLogs_MemberId] ON [WhatsAppLogs] ([MemberId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261230164858_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261230164858_InitialCreate', N'8.0.25');
END;
GO

COMMIT;
GO

