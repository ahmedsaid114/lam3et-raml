-- ============================================================
-- لمعة رمل / Lam3et Raml — سكربت إنشاء قاعدة البيانات (SQL Server)
-- الاستخدام: افتح الملف في SSMS أو Azure Data Studio واضغط Execute.
-- ملاحظة: البيانات الأولية (9 أقسام، 40 منتج، سلايدر، خطوات التصنيع،
-- أسئلة شائعة، آراء نموذجية) بيزرعها التطبيق نفسه أول تشغيل، فمش لازم
-- تدخلها بإيدك. لو مش عايز تشغل السكربت خالص، التطبيق هيعمل القاعدة
-- والجداول والبيانات لوحده أول تشغيل (EnsureCreated + Seed).
-- ============================================================
IF DB_ID(N'Lam3etRaml') IS NULL
    CREATE DATABASE [Lam3etRaml];
GO
USE [Lam3etRaml];
GO

CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [FullName] nvarchar(max) NOT NULL,
    [City] nvarchar(max) NULL,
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
GO


CREATE TABLE [Categories] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [NameEn] nvarchar(max) NOT NULL,
    [Slug] nvarchar(450) NOT NULL,
    [ShortDescription] nvarchar(max) NULL,
    [ShortDescriptionEn] nvarchar(max) NULL,
    [Description] nvarchar(max) NULL,
    [DescriptionEn] nvarchar(max) NULL,
    [ImageUrl] nvarchar(max) NULL,
    [IconKey] nvarchar(max) NOT NULL,
    [SortOrder] int NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [ContactMessages] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NULL,
    [Subject] nvarchar(max) NULL,
    [Body] nvarchar(max) NOT NULL,
    [IsRead] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_ContactMessages] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [FaqItems] (
    [Id] int NOT NULL IDENTITY,
    [Question] nvarchar(max) NOT NULL,
    [QuestionEn] nvarchar(max) NOT NULL,
    [Answer] nvarchar(max) NOT NULL,
    [AnswerEn] nvarchar(max) NOT NULL,
    [SortOrder] int NOT NULL,
    [IsPublished] bit NOT NULL,
    CONSTRAINT [PK_FaqItems] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [HeroSlides] (
    [Id] int NOT NULL IDENTITY,
    [Eyebrow] nvarchar(max) NULL,
    [EyebrowEn] nvarchar(max) NULL,
    [Title] nvarchar(max) NOT NULL,
    [TitleEn] nvarchar(max) NOT NULL,
    [Subtitle] nvarchar(max) NULL,
    [SubtitleEn] nvarchar(max) NULL,
    [ImageUrl] nvarchar(max) NOT NULL,
    [CtaText] nvarchar(max) NULL,
    [CtaTextEn] nvarchar(max) NULL,
    [CtaUrl] nvarchar(max) NULL,
    [SortOrder] int NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_HeroSlides] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [ProcessSteps] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [TitleEn] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [DescriptionEn] nvarchar(max) NOT NULL,
    [IconKey] nvarchar(max) NOT NULL,
    [SortOrder] int NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_ProcessSteps] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [SiteSettings] (
    [Id] int NOT NULL IDENTITY,
    [Key] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NOT NULL,
    [Group] nvarchar(max) NOT NULL,
    [Label] nvarchar(max) NULL,
    [InputType] nvarchar(max) NOT NULL,
    [SortOrder] int NOT NULL,
    CONSTRAINT [PK_SiteSettings] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Testimonials] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [NameEn] nvarchar(max) NULL,
    [City] nvarchar(max) NULL,
    [CityEn] nvarchar(max) NULL,
    [Rating] int NOT NULL,
    [Body] nvarchar(max) NOT NULL,
    [BodyEn] nvarchar(max) NULL,
    [ProductName] nvarchar(max) NULL,
    [ProductNameEn] nvarchar(max) NULL,
    [IsPublished] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Testimonials] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [Orders] (
    [Id] int NOT NULL IDENTITY,
    [OrderNumber] nvarchar(450) NOT NULL,
    [CustomerName] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NULL,
    [City] nvarchar(max) NULL,
    [Address] nvarchar(max) NULL,
    [Notes] nvarchar(max) NULL,
    [UserId] nvarchar(450) NULL,
    [Subtotal] float NOT NULL,
    [ShippingFee] float NOT NULL,
    [Total] float NOT NULL,
    [DepositAmount] float NOT NULL,
    [DepositPercent] int NOT NULL,
    [Status] int NOT NULL,
    [AdminNote] nvarchar(max) NULL,
    [WhatsAppHandoff] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Orders_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE SET NULL
);
GO


CREATE TABLE [Products] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [NameEn] nvarchar(max) NULL,
    [Slug] nvarchar(450) NOT NULL,
    [ShortDescription] nvarchar(max) NOT NULL,
    [ShortDescriptionEn] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [DescriptionEn] nvarchar(max) NULL,
    [Materials] nvarchar(max) NULL,
    [MaterialsEn] nvarchar(max) NULL,
    [CareNote] nvarchar(max) NULL,
    [CareNoteEn] nvarchar(max) NULL,
    [CategoryId] int NOT NULL,
    [BasePrice] float NOT NULL,
    [IsFeatured] bit NOT NULL,
    [IsPublished] bit NOT NULL,
    [AllowEngraving] bit NOT NULL,
    [AllowColorChoice] bit NOT NULL,
    [AllowPhotoAddOn] bit NOT NULL,
    [IsMadeToOrder] bit NOT NULL,
    [LeadTimeDays] int NOT NULL,
    [PhotoAddOnPrice] float NOT NULL,
    [EngravingHint] nvarchar(max) NULL,
    [EngravingHintEn] nvarchar(max) NULL,
    [SortOrder] int NOT NULL,
    [Views] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [OrderItems] (
    [Id] int NOT NULL IDENTITY,
    [OrderId] int NOT NULL,
    [ProductId] int NULL,
    [ProductName] nvarchar(max) NOT NULL,
    [ProductNameEn] nvarchar(max) NULL,
    [SizeLabel] nvarchar(max) NULL,
    [SizeLabelEn] nvarchar(max) NULL,
    [ColorName] nvarchar(max) NULL,
    [ColorNameEn] nvarchar(max) NULL,
    [EngravingText] nvarchar(max) NULL,
    [PhotoAddOn] bit NOT NULL,
    [PhotoAddOnPrice] float NOT NULL,
    [UnitPrice] float NOT NULL,
    [Quantity] int NOT NULL,
    [ImageUrl] nvarchar(max) NULL,
    CONSTRAINT [PK_OrderItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrderItems_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrderItems_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE SET NULL
);
GO


CREATE TABLE [ProductColorOptions] (
    [Id] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [NameEn] nvarchar(max) NULL,
    [Hex] nvarchar(max) NOT NULL,
    [SortOrder] int NOT NULL,
    CONSTRAINT [PK_ProductColorOptions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductColorOptions_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [ProductImages] (
    [Id] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [Url] nvarchar(max) NOT NULL,
    [AltText] nvarchar(max) NULL,
    [SortOrder] int NOT NULL,
    CONSTRAINT [PK_ProductImages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductImages_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [ProductSizes] (
    [Id] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [Label] nvarchar(max) NOT NULL,
    [LabelEn] nvarchar(max) NULL,
    [Price] float NOT NULL,
    [SortOrder] int NOT NULL,
    [IsDefault] bit NOT NULL,
    CONSTRAINT [PK_ProductSizes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductSizes_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);
GO


CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
GO


CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO


CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
GO


CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
GO


CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
GO


CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
GO


CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO


CREATE UNIQUE INDEX [IX_Categories_Slug] ON [Categories] ([Slug]);
GO


CREATE INDEX [IX_OrderItems_OrderId] ON [OrderItems] ([OrderId]);
GO


CREATE INDEX [IX_OrderItems_ProductId] ON [OrderItems] ([ProductId]);
GO


CREATE UNIQUE INDEX [IX_Orders_OrderNumber] ON [Orders] ([OrderNumber]);
GO


CREATE INDEX [IX_Orders_UserId] ON [Orders] ([UserId]);
GO


CREATE INDEX [IX_ProductColorOptions_ProductId] ON [ProductColorOptions] ([ProductId]);
GO


CREATE INDEX [IX_ProductImages_ProductId] ON [ProductImages] ([ProductId]);
GO


CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
GO


CREATE UNIQUE INDEX [IX_Products_Slug] ON [Products] ([Slug]);
GO


CREATE INDEX [IX_ProductSizes_ProductId] ON [ProductSizes] ([ProductId]);
GO


CREATE UNIQUE INDEX [IX_SiteSettings_Key] ON [SiteSettings] ([Key]);
GO
GO
