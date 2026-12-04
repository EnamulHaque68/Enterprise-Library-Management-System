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
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'audit') IS NULL EXEC(N'CREATE SCHEMA [audit];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'catalog') IS NULL EXEC(N'CREATE SCHEMA [catalog];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'inventory') IS NULL EXEC(N'CREATE SCHEMA [inventory];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'membership') IS NULL EXEC(N'CREATE SCHEMA [membership];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'library') IS NULL EXEC(N'CREATE SCHEMA [library];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'digital') IS NULL EXEC(N'CREATE SCHEMA [digital];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'events') IS NULL EXEC(N'CREATE SCHEMA [events];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'finance') IS NULL EXEC(N'CREATE SCHEMA [finance];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'procurement') IS NULL EXEC(N'CREATE SCHEMA [procurement];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'platform') IS NULL EXEC(N'CREATE SCHEMA [platform];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'members') IS NULL EXEC(N'CREATE SCHEMA [members];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'circulation') IS NULL EXEC(N'CREATE SCHEMA [circulation];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'communication') IS NULL EXEC(N'CREATE SCHEMA [communication];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'identity') IS NULL EXEC(N'CREATE SCHEMA [identity];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'reservations') IS NULL EXEC(N'CREATE SCHEMA [reservations];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'settings') IS NULL EXEC(N'CREATE SCHEMA [settings];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [audit].[AuditLogs] (
        [Id] uniqueidentifier NOT NULL,
        [TenantId] uniqueidentifier NULL,
        [UserId] uniqueidentifier NULL,
        [UserName] nvarchar(100) NULL,
        [Action] nvarchar(50) NOT NULL,
        [EntityType] nvarchar(100) NOT NULL,
        [EntityId] nvarchar(100) NOT NULL,
        [OldValuesJson] nvarchar(max) NULL,
        [NewValuesJson] nvarchar(max) NULL,
        [IpAddress] nvarchar(100) NULL,
        [UserAgent] nvarchar(500) NULL,
        [TimestampUtc] datetime2 NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [catalog].[Authors] (
        [Id] uniqueidentifier NOT NULL,
        [FullName] nvarchar(256) NOT NULL,
        [Biography] nvarchar(max) NULL,
        [Nationality] nvarchar(100) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Authors] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [catalog].[BookAuthors] (
        [BookId] uniqueidentifier NOT NULL,
        [AuthorId] uniqueidentifier NOT NULL,
        [OrderIndex] int NOT NULL,
        [Role] nvarchar(50) NOT NULL,
        CONSTRAINT [PK_BookAuthors] PRIMARY KEY ([BookId], [AuthorId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [inventory].[BookCopies] (
        [Id] uniqueidentifier NOT NULL,
        [BookId] uniqueidentifier NOT NULL,
        [BranchId] uniqueidentifier NOT NULL,
        [LocationId] uniqueidentifier NULL,
        [AccessionNumber] nvarchar(100) NOT NULL,
        [Barcode] nvarchar(100) NOT NULL,
        [Status] nvarchar(50) NOT NULL,
        [Condition] nvarchar(50) NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [AcquisitionDate] datetime2 NOT NULL,
        [RowVersion] rowversion NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_BookCopies] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [catalog].[Books] (
        [Id] uniqueidentifier NOT NULL,
        [Title] nvarchar(500) NOT NULL,
        [Subtitle] nvarchar(500) NULL,
        [ISBN13] nvarchar(20) NULL,
        [ISBN10] nvarchar(20) NULL,
        [Edition] nvarchar(50) NULL,
        [PublicationYear] int NULL,
        [Language] nvarchar(50) NOT NULL,
        [Description] nvarchar(max) NULL,
        [PageCount] int NULL,
        [CoverImageUrl] nvarchar(500) NULL,
        [PublisherId] uniqueidentifier NULL,
        [CategoryId] uniqueidentifier NULL,
        [ClassificationNumber] nvarchar(100) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Books] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [membership].[BorrowingPolicies] (
        [Id] uniqueidentifier NOT NULL,
        [MembershipTypeId] uniqueidentifier NOT NULL,
        [ItemCategory] nvarchar(100) NOT NULL,
        [LoanPeriodDays] int NOT NULL,
        [MaxLoans] int NOT NULL,
        [DailyFineRate] decimal(18,2) NOT NULL,
        [MaxRenewals] int NOT NULL,
        [IsRenewable] bit NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_BorrowingPolicies] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [library].[Branches] (
        [Id] uniqueidentifier NOT NULL,
        [LibraryId] uniqueidentifier NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        [Address] nvarchar(500) NULL,
        [PhoneNumber] nvarchar(50) NULL,
        [IsMainBranch] bit NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Branches] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [catalog].[Categories] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [ParentCategoryId] uniqueidentifier NULL,
        [Description] nvarchar(max) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [catalog].[Classifications] (
        [Id] uniqueidentifier NOT NULL,
        [System] nvarchar(50) NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Classifications] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [inventory].[CopyStatusHistories] (
        [Id] uniqueidentifier NOT NULL,
        [BookCopyId] uniqueidentifier NOT NULL,
        [FromStatus] nvarchar(50) NOT NULL,
        [ToStatus] nvarchar(50) NOT NULL,
        [Reason] nvarchar(500) NULL,
        [ChangedBy] nvarchar(max) NULL,
        [ChangedAtUtc] datetime2 NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CopyStatusHistories] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [digital].[DigitalAccessLogs] (
        [Id] uniqueidentifier NOT NULL,
        [DigitalResourceId] uniqueidentifier NOT NULL,
        [MemberId] uniqueidentifier NOT NULL,
        [AccessTimeUtc] datetime2 NOT NULL,
        [Action] nvarchar(50) NOT NULL,
        [IpAddress] nvarchar(100) NULL,
        [UserAgent] nvarchar(500) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_DigitalAccessLogs] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [digital].[DigitalResources] (
        [Id] uniqueidentifier NOT NULL,
        [BookId] uniqueidentifier NULL,
        [Title] nvarchar(300) NOT NULL,
        [ResourceType] nvarchar(50) NOT NULL,
        [FileFormat] nvarchar(50) NOT NULL,
        [FileSizeBytes] bigint NOT NULL,
        [StorageKey] nvarchar(500) NOT NULL,
        [AccessUrl] nvarchar(1000) NULL,
        [IsDrmProtected] bit NOT NULL,
        [MaxConcurrentUsers] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_DigitalResources] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [events].[EventRegistrations] (
        [Id] uniqueidentifier NOT NULL,
        [LibraryEventId] uniqueidentifier NOT NULL,
        [MemberId] uniqueidentifier NOT NULL,
        [RegistrationDateUtc] datetime2 NOT NULL,
        [Status] nvarchar(50) NOT NULL,
        [AttendedAtUtc] datetime2 NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_EventRegistrations] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [finance].[FineAdjustments] (
        [Id] uniqueidentifier NOT NULL,
        [FineChargeId] uniqueidentifier NOT NULL,
        [AdjustmentType] nvarchar(50) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Reason] nvarchar(500) NOT NULL,
        [AdjustedBy] nvarchar(100) NULL,
        [AdjustedAtUtc] datetime2 NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_FineAdjustments] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [finance].[FineCharges] (
        [Id] uniqueidentifier NOT NULL,
        [MemberId] uniqueidentifier NOT NULL,
        [LoanId] uniqueidentifier NULL,
        [Amount] decimal(18,2) NOT NULL,
        [PaidAmount] decimal(18,2) NOT NULL,
        [WaivedAmount] decimal(18,2) NOT NULL,
        [Reason] nvarchar(50) NOT NULL,
        [Status] nvarchar(50) NOT NULL,
        [ChargeDateUtc] datetime2 NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_FineCharges] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [procurement].[GoodsReceipts] (
        [Id] uniqueidentifier NOT NULL,
        [PurchaseOrderId] uniqueidentifier NOT NULL,
        [ReceiptNumber] nvarchar(50) NOT NULL,
        [ReceiptDateUtc] datetime2 NOT NULL,
        [ReceivedBy] nvarchar(100) NULL,
        [Notes] nvarchar(500) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_GoodsReceipts] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [library].[Institutions] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        [Type] nvarchar(50) NOT NULL,
        [Address] nvarchar(500) NULL,
        [ContactEmail] nvarchar(256) NULL,
        [PhoneNumber] nvarchar(50) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Institutions] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [platform].[JobExecutionLogs] (
        [Id] uniqueidentifier NOT NULL,
        [JobName] nvarchar(200) NOT NULL,
        [StartedAtUtc] datetime2 NOT NULL,
        [CompletedAtUtc] datetime2 NULL,
        [Status] nvarchar(50) NOT NULL,
        [ItemsProcessed] int NOT NULL,
        [ErrorMessage] nvarchar(max) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        CONSTRAINT [PK_JobExecutionLogs] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [library].[Libraries] (
        [Id] uniqueidentifier NOT NULL,
        [InstitutionId] uniqueidentifier NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        [Description] nvarchar(500) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Libraries] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [members].[LibraryCards] (
        [Id] uniqueidentifier NOT NULL,
        [MemberId] uniqueidentifier NOT NULL,
        [CardNumber] nvarchar(50) NOT NULL,
        [Barcode] nvarchar(100) NOT NULL,
        [IssueDate] datetime2 NOT NULL,
        [ExpiryDate] datetime2 NOT NULL,
        [Status] nvarchar(50) NOT NULL,
        [IsPrimary] bit NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_LibraryCards] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [events].[LibraryEvents] (
        [Id] uniqueidentifier NOT NULL,
        [BranchId] uniqueidentifier NOT NULL,
        [Title] nvarchar(250) NOT NULL,
        [Description] nvarchar(max) NULL,
        [StartDateTimeUtc] datetime2 NOT NULL,
        [EndDateTimeUtc] datetime2 NOT NULL,
        [MaxAttendees] int NOT NULL,
        [CurrentAttendees] int NOT NULL,
        [Category] nvarchar(100) NOT NULL,
        [IsPublished] bit NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_LibraryEvents] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [circulation].[LoanRenewals] (
        [Id] uniqueidentifier NOT NULL,
        [LoanId] uniqueidentifier NOT NULL,
        [RenewalDateUtc] datetime2 NOT NULL,
        [OldDueDateUtc] datetime2 NOT NULL,
        [NewDueDateUtc] datetime2 NOT NULL,
        [RenewedBy] nvarchar(100) NULL,
        [Notes] nvarchar(500) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_LoanRenewals] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [circulation].[Loans] (
        [Id] uniqueidentifier NOT NULL,
        [BookCopyId] uniqueidentifier NOT NULL,
        [MemberId] uniqueidentifier NOT NULL,
        [BranchId] uniqueidentifier NOT NULL,
        [LoanDateUtc] datetime2 NOT NULL,
        [DueDateUtc] datetime2 NOT NULL,
        [ReturnDateUtc] datetime2 NULL,
        [RenewalCount] int NOT NULL,
        [Status] nvarchar(50) NOT NULL,
        [IssuedBy] nvarchar(100) NULL,
        [ReceivedBy] nvarchar(100) NULL,
        [RowVersion] rowversion NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Loans] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [library].[Locations] (
        [Id] uniqueidentifier NOT NULL,
        [BranchId] uniqueidentifier NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Floor] nvarchar(50) NULL,
        [Aisle] nvarchar(50) NULL,
        [Room] nvarchar(50) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Locations] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [members].[Members] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NULL,
        [MembershipTypeId] uniqueidentifier NOT NULL,
        [MembershipNumber] nvarchar(50) NOT NULL,
        [FirstName] nvarchar(100) NOT NULL,
        [LastName] nvarchar(100) NOT NULL,
        [Email] nvarchar(256) NOT NULL,
        [PhoneNumber] nvarchar(50) NULL,
        [Address] nvarchar(500) NULL,
        [DateOfBirth] datetime2 NULL,
        [Status] nvarchar(50) NOT NULL,
        [MembershipStartDate] datetime2 NOT NULL,
        [MembershipExpiryDate] datetime2 NOT NULL,
        [OutstandingFineBalance] decimal(18,2) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Members] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [membership].[MembershipTypes] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [Description] nvarchar(500) NULL,
        [MaxSimultaneousLoans] int NOT NULL,
        [LoanPeriodDays] int NOT NULL,
        [GracePeriodDays] int NOT NULL,
        [MaxRenewalCount] int NOT NULL,
        [DailyFineAmount] decimal(18,2) NOT NULL,
        [MaxFineThreshold] decimal(18,2) NOT NULL,
        [RequiresApproval] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_MembershipTypes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [members].[MemberStatusHistories] (
        [Id] uniqueidentifier NOT NULL,
        [MemberId] uniqueidentifier NOT NULL,
        [PreviousStatus] nvarchar(50) NOT NULL,
        [NewStatus] nvarchar(50) NOT NULL,
        [Reason] nvarchar(500) NOT NULL,
        [ChangedAtUtc] datetime2 NOT NULL,
        [ChangedBy] nvarchar(max) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_MemberStatusHistories] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [communication].[NotificationRecords] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NULL,
        [MemberId] uniqueidentifier NULL,
        [Type] nvarchar(50) NOT NULL,
        [Channel] nvarchar(50) NOT NULL,
        [Recipient] nvarchar(256) NOT NULL,
        [Subject] nvarchar(256) NOT NULL,
        [Body] nvarchar(max) NOT NULL,
        [Status] nvarchar(50) NOT NULL,
        [SentAtUtc] datetime2 NULL,
        [ErrorMessage] nvarchar(max) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_NotificationRecords] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [communication].[NotificationTemplates] (
        [Id] uniqueidentifier NOT NULL,
        [TemplateCode] nvarchar(50) NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Channel] nvarchar(50) NOT NULL,
        [SubjectTemplate] nvarchar(256) NOT NULL,
        [BodyTemplate] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_NotificationTemplates] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [library].[OperatingHours] (
        [Id] uniqueidentifier NOT NULL,
        [BranchId] uniqueidentifier NOT NULL,
        [DayOfWeek] nvarchar(20) NOT NULL,
        [OpenTime] time NOT NULL,
        [CloseTime] time NOT NULL,
        [IsClosed] bit NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_OperatingHours] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [finance].[PaymentAllocations] (
        [Id] uniqueidentifier NOT NULL,
        [PaymentId] uniqueidentifier NOT NULL,
        [FineChargeId] uniqueidentifier NOT NULL,
        [AllocatedAmount] decimal(18,2) NOT NULL,
        [AllocatedAtUtc] datetime2 NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_PaymentAllocations] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [finance].[Payments] (
        [Id] uniqueidentifier NOT NULL,
        [MemberId] uniqueidentifier NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [PaymentMethod] nvarchar(50) NOT NULL,
        [TransactionReference] nvarchar(100) NULL,
        [PaymentDateUtc] datetime2 NOT NULL,
        [ReceivedBy] nvarchar(100) NULL,
        [Status] nvarchar(50) NOT NULL,
        [ReceiptNumber] nvarchar(50) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Payments] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [identity].[Permissions] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(100) NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Module] nvarchar(100) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        CONSTRAINT [PK_Permissions] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [catalog].[Publishers] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(256) NOT NULL,
        [Address] nvarchar(500) NULL,
        [ContactEmail] nvarchar(256) NULL,
        [Website] nvarchar(256) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Publishers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [procurement].[PurchaseOrderItems] (
        [Id] uniqueidentifier NOT NULL,
        [PurchaseOrderId] uniqueidentifier NOT NULL,
        [Title] nvarchar(300) NOT NULL,
        [Author] nvarchar(200) NULL,
        [Isbn] nvarchar(50) NULL,
        [Quantity] int NOT NULL,
        [UnitPrice] decimal(18,2) NOT NULL,
        [ReceivedQuantity] int NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_PurchaseOrderItems] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [procurement].[PurchaseOrders] (
        [Id] uniqueidentifier NOT NULL,
        [VendorId] uniqueidentifier NOT NULL,
        [BranchId] uniqueidentifier NOT NULL,
        [OrderNumber] nvarchar(50) NOT NULL,
        [OrderDateUtc] datetime2 NOT NULL,
        [Status] nvarchar(50) NOT NULL,
        [TotalAmount] decimal(18,2) NOT NULL,
        [Notes] nvarchar(500) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_PurchaseOrders] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [procurement].[PurchaseRequests] (
        [Id] uniqueidentifier NOT NULL,
        [BranchId] uniqueidentifier NOT NULL,
        [RequestedBy] nvarchar(100) NULL,
        [RequestDateUtc] datetime2 NOT NULL,
        [Status] nvarchar(50) NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [EstimatedCost] decimal(18,2) NOT NULL,
        [Justification] nvarchar(500) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_PurchaseRequests] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [identity].[RefreshTokens] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Token] nvarchar(500) NOT NULL,
        [ExpiresAtUtc] datetime2 NOT NULL,
        [IsRevoked] bit NOT NULL,
        [ReplacedByToken] nvarchar(500) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [reservations].[ReservationHolds] (
        [Id] uniqueidentifier NOT NULL,
        [ReservationId] uniqueidentifier NOT NULL,
        [BookCopyId] uniqueidentifier NOT NULL,
        [HoldPlacedAtUtc] datetime2 NOT NULL,
        [HoldExpiresAtUtc] datetime2 NOT NULL,
        [NotifiedAtUtc] datetime2 NULL,
        [CollectedAtUtc] datetime2 NULL,
        [Status] nvarchar(50) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_ReservationHolds] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [reservations].[Reservations] (
        [Id] uniqueidentifier NOT NULL,
        [BookId] uniqueidentifier NOT NULL,
        [MemberId] uniqueidentifier NOT NULL,
        [BranchId] uniqueidentifier NOT NULL,
        [ReservedDateUtc] datetime2 NOT NULL,
        [QueuePosition] int NOT NULL,
        [Status] nvarchar(50) NOT NULL,
        [ExpiryDateUtc] datetime2 NULL,
        [CancellationReason] nvarchar(500) NULL,
        [RowVersion] rowversion NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Reservations] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [circulation].[ReturnInspections] (
        [Id] uniqueidentifier NOT NULL,
        [LoanId] uniqueidentifier NOT NULL,
        [BookCopyId] uniqueidentifier NOT NULL,
        [InspectedAtUtc] datetime2 NOT NULL,
        [InspectedBy] nvarchar(100) NULL,
        [ConditionOnReturn] nvarchar(50) NOT NULL,
        [DamageNoted] bit NOT NULL,
        [DamageFeeCharged] decimal(18,2) NOT NULL,
        [Notes] nvarchar(500) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_ReturnInspections] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [identity].[RolePermissions] (
        [RoleId] uniqueidentifier NOT NULL,
        [PermissionId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_RolePermissions] PRIMARY KEY ([RoleId], [PermissionId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [identity].[Roles] (
        [Id] uniqueidentifier NOT NULL,
        [TenantId] uniqueidentifier NULL,
        [Name] nvarchar(100) NOT NULL,
        [NormalizedName] nvarchar(100) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        [IsSystemRole] bit NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [inventory].[StocktakeItems] (
        [Id] uniqueidentifier NOT NULL,
        [StocktakeSessionId] uniqueidentifier NOT NULL,
        [BookCopyId] uniqueidentifier NOT NULL,
        [ScannedAtUtc] datetime2 NOT NULL,
        [ScannedBy] nvarchar(max) NULL,
        [ExpectedLocationId] uniqueidentifier NULL,
        [FoundLocationId] uniqueidentifier NULL,
        [DiscrepancyStatus] nvarchar(50) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_StocktakeItems] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [inventory].[StocktakeSessions] (
        [Id] uniqueidentifier NOT NULL,
        [BranchId] uniqueidentifier NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [StartedAtUtc] datetime2 NOT NULL,
        [CompletedAtUtc] datetime2 NULL,
        [Status] nvarchar(50) NOT NULL,
        [ConductedBy] nvarchar(max) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_StocktakeSessions] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [catalog].[Subjects] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Code] nvarchar(max) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Subjects] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [platform].[Subscriptions] (
        [Id] uniqueidentifier NOT NULL,
        [PlanType] nvarchar(100) NOT NULL,
        [StartDateUtc] datetime2 NOT NULL,
        [EndDateUtc] datetime2 NOT NULL,
        [Status] nvarchar(50) NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [BillingCycle] nvarchar(50) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Subscriptions] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [settings].[SystemSettings] (
        [Id] uniqueidentifier NOT NULL,
        [SettingKey] nvarchar(100) NOT NULL,
        [SettingValue] nvarchar(max) NOT NULL,
        [DataType] nvarchar(50) NOT NULL,
        [Description] nvarchar(500) NULL,
        [IsEncrypted] bit NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_SystemSettings] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [platform].[Tenants] (
        [Id] uniqueidentifier NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        [SubscriptionPlan] nvarchar(50) NOT NULL,
        [Status] nvarchar(50) NOT NULL,
        [AdminEmail] nvarchar(256) NOT NULL,
        [CustomDomain] nvarchar(150) NULL,
        [ContactPhone] nvarchar(50) NULL,
        [MaxBranchesAllowed] int NOT NULL,
        [MaxMembersAllowed] int NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        CONSTRAINT [PK_Tenants] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [identity].[UserRoles] (
        [UserId] uniqueidentifier NOT NULL,
        [RoleId] uniqueidentifier NOT NULL,
        [TenantId] uniqueidentifier NULL,
        CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [identity].[Users] (
        [Id] uniqueidentifier NOT NULL,
        [TenantId] uniqueidentifier NULL,
        [BranchId] uniqueidentifier NULL,
        [Username] nvarchar(100) NOT NULL,
        [Email] nvarchar(256) NOT NULL,
        [PasswordHash] nvarchar(500) NOT NULL,
        [FirstName] nvarchar(100) NOT NULL,
        [LastName] nvarchar(100) NOT NULL,
        [PhoneNumber] nvarchar(50) NULL,
        [IsActive] bit NOT NULL,
        [LastLoginAtUtc] datetime2 NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE TABLE [procurement].[Vendors] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [ContactPerson] nvarchar(150) NULL,
        [Email] nvarchar(256) NULL,
        [Phone] nvarchar(50) NULL,
        [Address] nvarchar(500) NULL,
        [IsActive] bit NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [LastModifiedAtUtc] datetime2 NULL,
        [LastModifiedBy] nvarchar(max) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        [DeletedBy] nvarchar(max) NULL,
        [TenantId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_Vendors] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_Action] ON [audit].[AuditLogs] ([Action]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_EntityType] ON [audit].[AuditLogs] ([EntityType]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_TenantId_TimestampUtc] ON [audit].[AuditLogs] ([TenantId], [TimestampUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Authors_TenantId] ON [catalog].[Authors] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Authors_TenantId_FullName] ON [catalog].[Authors] ([TenantId], [FullName]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BookAuthors_AuthorId] ON [catalog].[BookAuthors] ([AuthorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BookCopies_BookId] ON [inventory].[BookCopies] ([BookId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BookCopies_BranchId] ON [inventory].[BookCopies] ([BranchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BookCopies_LocationId] ON [inventory].[BookCopies] ([LocationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BookCopies_Status] ON [inventory].[BookCopies] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BookCopies_TenantId] ON [inventory].[BookCopies] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_BookCopies_TenantId_AccessionNumber] ON [inventory].[BookCopies] ([TenantId], [AccessionNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_BookCopies_TenantId_Barcode] ON [inventory].[BookCopies] ([TenantId], [Barcode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Books_CategoryId] ON [catalog].[Books] ([CategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Books_PublisherId] ON [catalog].[Books] ([PublisherId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Books_TenantId] ON [catalog].[Books] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Books_TenantId_ISBN13] ON [catalog].[Books] ([TenantId], [ISBN13]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Books_Title] ON [catalog].[Books] ([Title]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BorrowingPolicies_MembershipTypeId] ON [membership].[BorrowingPolicies] ([MembershipTypeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BorrowingPolicies_TenantId] ON [membership].[BorrowingPolicies] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_BorrowingPolicies_TenantId_MembershipTypeId_ItemCategory] ON [membership].[BorrowingPolicies] ([TenantId], [MembershipTypeId], [ItemCategory]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Branches_LibraryId] ON [library].[Branches] ([LibraryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Branches_TenantId] ON [library].[Branches] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Branches_TenantId_LibraryId_Code] ON [library].[Branches] ([TenantId], [LibraryId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Categories_ParentCategoryId] ON [catalog].[Categories] ([ParentCategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Categories_TenantId] ON [catalog].[Categories] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Categories_TenantId_Code] ON [catalog].[Categories] ([TenantId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Classifications_TenantId] ON [catalog].[Classifications] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Classifications_TenantId_System_Code] ON [catalog].[Classifications] ([TenantId], [System], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CopyStatusHistories_BookCopyId] ON [inventory].[CopyStatusHistories] ([BookCopyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CopyStatusHistories_TenantId] ON [inventory].[CopyStatusHistories] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DigitalAccessLogs_AccessTimeUtc] ON [digital].[DigitalAccessLogs] ([AccessTimeUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DigitalAccessLogs_DigitalResourceId] ON [digital].[DigitalAccessLogs] ([DigitalResourceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DigitalAccessLogs_MemberId] ON [digital].[DigitalAccessLogs] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DigitalAccessLogs_TenantId] ON [digital].[DigitalAccessLogs] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DigitalResources_BookId] ON [digital].[DigitalResources] ([BookId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DigitalResources_ResourceType] ON [digital].[DigitalResources] ([ResourceType]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DigitalResources_TenantId] ON [digital].[DigitalResources] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_EventRegistrations_LibraryEventId_MemberId] ON [events].[EventRegistrations] ([LibraryEventId], [MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_EventRegistrations_MemberId] ON [events].[EventRegistrations] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_EventRegistrations_TenantId] ON [events].[EventRegistrations] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FineAdjustments_FineChargeId] ON [finance].[FineAdjustments] ([FineChargeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FineAdjustments_TenantId] ON [finance].[FineAdjustments] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FineCharges_LoanId] ON [finance].[FineCharges] ([LoanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FineCharges_MemberId] ON [finance].[FineCharges] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FineCharges_Status] ON [finance].[FineCharges] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FineCharges_TenantId] ON [finance].[FineCharges] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_GoodsReceipts_PurchaseOrderId] ON [procurement].[GoodsReceipts] ([PurchaseOrderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_GoodsReceipts_TenantId] ON [procurement].[GoodsReceipts] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Institutions_TenantId] ON [library].[Institutions] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Institutions_TenantId_Code] ON [library].[Institutions] ([TenantId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_JobExecutionLogs_JobName] ON [platform].[JobExecutionLogs] ([JobName]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_JobExecutionLogs_StartedAtUtc] ON [platform].[JobExecutionLogs] ([StartedAtUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_JobExecutionLogs_Status] ON [platform].[JobExecutionLogs] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Libraries_InstitutionId] ON [library].[Libraries] ([InstitutionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Libraries_TenantId] ON [library].[Libraries] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Libraries_TenantId_Code] ON [library].[Libraries] ([TenantId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LibraryCards_MemberId] ON [members].[LibraryCards] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LibraryCards_TenantId] ON [members].[LibraryCards] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LibraryCards_TenantId_Barcode] ON [members].[LibraryCards] ([TenantId], [Barcode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LibraryCards_TenantId_CardNumber] ON [members].[LibraryCards] ([TenantId], [CardNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LibraryEvents_BranchId] ON [events].[LibraryEvents] ([BranchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LibraryEvents_StartDateTimeUtc] ON [events].[LibraryEvents] ([StartDateTimeUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LibraryEvents_TenantId] ON [events].[LibraryEvents] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanRenewals_LoanId] ON [circulation].[LoanRenewals] ([LoanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanRenewals_TenantId] ON [circulation].[LoanRenewals] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Loans_BookCopyId] ON [circulation].[Loans] ([BookCopyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Loans_BranchId] ON [circulation].[Loans] ([BranchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Loans_DueDateUtc] ON [circulation].[Loans] ([DueDateUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Loans_MemberId] ON [circulation].[Loans] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Loans_Status] ON [circulation].[Loans] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Loans_TenantId] ON [circulation].[Loans] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Locations_BranchId] ON [library].[Locations] ([BranchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Locations_TenantId] ON [library].[Locations] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Members_Email] ON [members].[Members] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Members_MembershipTypeId] ON [members].[Members] ([MembershipTypeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Members_Status] ON [members].[Members] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Members_TenantId] ON [members].[Members] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Members_TenantId_MembershipNumber] ON [members].[Members] ([TenantId], [MembershipNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Members_UserId] ON [members].[Members] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MembershipTypes_TenantId] ON [membership].[MembershipTypes] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_MembershipTypes_TenantId_Code] ON [membership].[MembershipTypes] ([TenantId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MemberStatusHistories_MemberId] ON [members].[MemberStatusHistories] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MemberStatusHistories_TenantId] ON [members].[MemberStatusHistories] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NotificationRecords_MemberId] ON [communication].[NotificationRecords] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NotificationRecords_Status] ON [communication].[NotificationRecords] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NotificationRecords_TenantId] ON [communication].[NotificationRecords] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NotificationRecords_UserId] ON [communication].[NotificationRecords] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NotificationTemplates_TenantId] ON [communication].[NotificationTemplates] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_NotificationTemplates_TenantId_TemplateCode] ON [communication].[NotificationTemplates] ([TenantId], [TemplateCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OperatingHours_BranchId] ON [library].[OperatingHours] ([BranchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OperatingHours_TenantId] ON [library].[OperatingHours] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaymentAllocations_FineChargeId] ON [finance].[PaymentAllocations] ([FineChargeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaymentAllocations_PaymentId] ON [finance].[PaymentAllocations] ([PaymentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaymentAllocations_TenantId] ON [finance].[PaymentAllocations] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Payments_MemberId] ON [finance].[Payments] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Payments_PaymentDateUtc] ON [finance].[Payments] ([PaymentDateUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Payments_TenantId] ON [finance].[Payments] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Payments_TenantId_ReceiptNumber] ON [finance].[Payments] ([TenantId], [ReceiptNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Permissions_Code] ON [identity].[Permissions] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Permissions_Module] ON [identity].[Permissions] ([Module]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Publishers_TenantId] ON [catalog].[Publishers] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Publishers_TenantId_Name] ON [catalog].[Publishers] ([TenantId], [Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PurchaseOrderItems_PurchaseOrderId] ON [procurement].[PurchaseOrderItems] ([PurchaseOrderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PurchaseOrderItems_TenantId] ON [procurement].[PurchaseOrderItems] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PurchaseOrders_BranchId] ON [procurement].[PurchaseOrders] ([BranchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PurchaseOrders_Status] ON [procurement].[PurchaseOrders] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PurchaseOrders_TenantId] ON [procurement].[PurchaseOrders] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PurchaseOrders_TenantId_OrderNumber] ON [procurement].[PurchaseOrders] ([TenantId], [OrderNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PurchaseOrders_VendorId] ON [procurement].[PurchaseOrders] ([VendorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PurchaseRequests_BranchId] ON [procurement].[PurchaseRequests] ([BranchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PurchaseRequests_Status] ON [procurement].[PurchaseRequests] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PurchaseRequests_TenantId] ON [procurement].[PurchaseRequests] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RefreshTokens_Token] ON [identity].[RefreshTokens] ([Token]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RefreshTokens_UserId] ON [identity].[RefreshTokens] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ReservationHolds_BookCopyId] ON [reservations].[ReservationHolds] ([BookCopyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ReservationHolds_ReservationId] ON [reservations].[ReservationHolds] ([ReservationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ReservationHolds_Status] ON [reservations].[ReservationHolds] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ReservationHolds_TenantId] ON [reservations].[ReservationHolds] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reservations_BookId] ON [reservations].[Reservations] ([BookId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reservations_BranchId] ON [reservations].[Reservations] ([BranchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reservations_MemberId] ON [reservations].[Reservations] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reservations_Status] ON [reservations].[Reservations] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reservations_TenantId] ON [reservations].[Reservations] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ReturnInspections_BookCopyId] ON [circulation].[ReturnInspections] ([BookCopyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ReturnInspections_LoanId] ON [circulation].[ReturnInspections] ([LoanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ReturnInspections_TenantId] ON [circulation].[ReturnInspections] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Roles_TenantId_Name] ON [identity].[Roles] ([TenantId], [Name]) WHERE [TenantId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StocktakeItems_BookCopyId] ON [inventory].[StocktakeItems] ([BookCopyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StocktakeItems_StocktakeSessionId] ON [inventory].[StocktakeItems] ([StocktakeSessionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StocktakeItems_TenantId] ON [inventory].[StocktakeItems] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StocktakeSessions_BranchId] ON [inventory].[StocktakeSessions] ([BranchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StocktakeSessions_TenantId] ON [inventory].[StocktakeSessions] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Subjects_TenantId] ON [catalog].[Subjects] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Subjects_TenantId_Name] ON [catalog].[Subjects] ([TenantId], [Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Subscriptions_Status] ON [platform].[Subscriptions] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Subscriptions_TenantId] ON [platform].[Subscriptions] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SystemSettings_TenantId] ON [settings].[SystemSettings] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SystemSettings_TenantId_SettingKey] ON [settings].[SystemSettings] ([TenantId], [SettingKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Tenants_Code] ON [platform].[Tenants] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Tenants_CustomDomain] ON [platform].[Tenants] ([CustomDomain]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Tenants_Status] ON [platform].[Tenants] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserRoles_TenantId] ON [identity].[UserRoles] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Users_BranchId] ON [identity].[Users] ([BranchId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Users_Email] ON [identity].[Users] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Users_TenantId] ON [identity].[Users] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_Username] ON [identity].[Users] ([Username]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Vendors_TenantId] ON [procurement].[Vendors] ([TenantId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Vendors_TenantId_Code] ON [procurement].[Vendors] ([TenantId], [Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126074710_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126074710_InitialCreate', N'9.0.2');
END;

COMMIT;
GO

