
-- --------------------------------------------------
-- Entity Designer DDL Script for SQL Server 2005, 2008, 2012 and Azure
-- --------------------------------------------------
-- Date Created: 05/22/2026 19:41:48
-- Generated from EDMX file: C:\Users\X\OneDrive\Desktop\SoftitoEğitim\ModelFirstProject\ModelFristProject\ModelFristProject\ModelFirst.edmx
-- --------------------------------------------------

SET QUOTED_IDENTIFIER OFF;
GO
USE [ModelFirstProject];
GO
IF SCHEMA_ID(N'dbo') IS NULL EXECUTE(N'CREATE SCHEMA [dbo]');
GO

-- --------------------------------------------------
-- Dropping existing FOREIGN KEY constraints
-- --------------------------------------------------

IF OBJECT_ID(N'[dbo].[FK_SubeAraba]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[ArabaSet] DROP CONSTRAINT [FK_SubeAraba];
GO
IF OBJECT_ID(N'[dbo].[FK_SubeKullanıcı]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[KullanıcıSet] DROP CONSTRAINT [FK_SubeKullanıcı];
GO

-- --------------------------------------------------
-- Dropping existing tables
-- --------------------------------------------------

IF OBJECT_ID(N'[dbo].[SubeSet]', 'U') IS NOT NULL
    DROP TABLE [dbo].[SubeSet];
GO
IF OBJECT_ID(N'[dbo].[ArabaSet]', 'U') IS NOT NULL
    DROP TABLE [dbo].[ArabaSet];
GO
IF OBJECT_ID(N'[dbo].[KullanıcıSet]', 'U') IS NOT NULL
    DROP TABLE [dbo].[KullanıcıSet];
GO

-- --------------------------------------------------
-- Creating all tables
-- --------------------------------------------------

-- Creating table 'SubeSet'
CREATE TABLE [dbo].[SubeSet] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Ad] nvarchar(max)  NOT NULL,
    [Adres] nvarchar(max)  NOT NULL,
    [Telefon] int  NOT NULL
);
GO

-- Creating table 'ArabaSet'
CREATE TABLE [dbo].[ArabaSet] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Marka] nvarchar(max)  NOT NULL,
    [Model] nvarchar(max)  NOT NULL,
    [Plaka] nvarchar(max)  NOT NULL,
    [Yil] int  NOT NULL,
    [SubeId] int  NOT NULL
);
GO

-- Creating table 'KullanıcıSet'
CREATE TABLE [dbo].[KullanıcıSet] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [AdSoyad] nvarchar(max)  NOT NULL,
    [Email] nvarchar(max)  NOT NULL,
    [Sifre] nvarchar(max)  NOT NULL,
    [Rol] nvarchar(max)  NOT NULL,
    [SubeId] int  NOT NULL
);
GO

-- --------------------------------------------------
-- Creating all PRIMARY KEY constraints
-- --------------------------------------------------

-- Creating primary key on [Id] in table 'SubeSet'
ALTER TABLE [dbo].[SubeSet]
ADD CONSTRAINT [PK_SubeSet]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [Id] in table 'ArabaSet'
ALTER TABLE [dbo].[ArabaSet]
ADD CONSTRAINT [PK_ArabaSet]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [Id] in table 'KullanıcıSet'
ALTER TABLE [dbo].[KullanıcıSet]
ADD CONSTRAINT [PK_KullanıcıSet]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- --------------------------------------------------
-- Creating all FOREIGN KEY constraints
-- --------------------------------------------------

-- Creating foreign key on [SubeId] in table 'ArabaSet'
ALTER TABLE [dbo].[ArabaSet]
ADD CONSTRAINT [FK_SubeAraba]
    FOREIGN KEY ([SubeId])
    REFERENCES [dbo].[SubeSet]
        ([Id])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_SubeAraba'
CREATE INDEX [IX_FK_SubeAraba]
ON [dbo].[ArabaSet]
    ([SubeId]);
GO

-- Creating foreign key on [SubeId] in table 'KullanıcıSet'
ALTER TABLE [dbo].[KullanıcıSet]
ADD CONSTRAINT [FK_SubeKullanıcı]
    FOREIGN KEY ([SubeId])
    REFERENCES [dbo].[SubeSet]
        ([Id])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_SubeKullanıcı'
CREATE INDEX [IX_FK_SubeKullanıcı]
ON [dbo].[KullanıcıSet]
    ([SubeId]);
GO

-- --------------------------------------------------
-- Script has ended
-- --------------------------------------------------