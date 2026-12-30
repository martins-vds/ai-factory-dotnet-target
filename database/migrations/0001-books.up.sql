CREATE TABLE [dbo].[Books] (
    [Id] int NOT NULL IDENTITY(1,1),
    [Author] nvarchar(100) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ISBN] nvarchar(13) NULL,
    [IsActive] bit NOT NULL,
    [PublishedYear] int NULL,
    [Title] nvarchar(200) NOT NULL,
    CONSTRAINT [PK_Books] PRIMARY KEY ([Id])
);
