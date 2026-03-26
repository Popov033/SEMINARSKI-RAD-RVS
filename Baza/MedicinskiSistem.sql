USE [master]
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = N'MedicinskiSistem')
    DROP DATABASE [MedicinskiSistem]
GO

CREATE DATABASE [MedicinskiSistem]
GO

USE [MedicinskiSistem]
GO

-- =============================================
-- Tabela: TipOdeljenja (šifarnik)
-- =============================================
CREATE TABLE [dbo].[TipOdeljenja] (
    [TipOdeljenjaID] [int] IDENTITY(1,1) NOT NULL,
    [Naziv]          [nvarchar](100) NOT NULL,
    [Skracenica]     [nvarchar](10)  NOT NULL,
    CONSTRAINT [PK_TipOdeljenja] PRIMARY KEY CLUSTERED ([TipOdeljenjaID] ASC)
)
GO

-- =============================================
-- Tabela: Odeljenje
-- =============================================
CREATE TABLE [dbo].[Odeljenje] (
    [OdeljenjeID]    [int] IDENTITY(1,1) NOT NULL,
    [Naziv]          [nvarchar](100) NOT NULL,
    [Sprat]          [int] NOT NULL DEFAULT(1),
    [BrojKreveta]    [int] NOT NULL DEFAULT(10),
    [Telefon]        [nvarchar](20)  NULL,
    [Email]          [nvarchar](100) NULL,
    [TipOdeljenjaID] [int] NOT NULL,
    CONSTRAINT [PK_Odeljenje] PRIMARY KEY CLUSTERED ([OdeljenjeID] ASC)
)
GO

-- =============================================
-- Tabela: Pacijent
-- =============================================
CREATE TABLE [dbo].[Pacijent] (
    [PacijentID]     [int] IDENTITY(1,1) NOT NULL,
    [Ime]            [nvarchar](50)  NOT NULL,
    [Prezime]        [nvarchar](50)  NOT NULL,
    [JMBG]           [nvarchar](13)  NOT NULL,
    [DatumRodjenja]  [date]          NOT NULL,
    [OdeljenjeID]    [int]           NOT NULL,
    [TipOdeljenjaID] [int]           NOT NULL,
    [Aktivan]        [bit]           NOT NULL DEFAULT(1),
    CONSTRAINT [PK_Pacijent] PRIMARY KEY CLUSTERED ([PacijentID] ASC)
)
GO

-- =============================================
-- Tabela: Hospitalizacija
-- =============================================
CREATE TABLE [dbo].[Hospitalizacija] (
    [HospitalizacijaID] [int] IDENTITY(1,1) NOT NULL,
    [Naziv]             [nvarchar](150) NOT NULL,
    [Lokacija]          [nvarchar](150) NOT NULL,
    [TipUsluge]         [nvarchar](50)  NOT NULL DEFAULT('Opsta'),
    [DatumPrijema]      [date]          NOT NULL,
    [DatumOtpusta]      [date]          NOT NULL,
    [BrojPacijenata]    [int]           NOT NULL,
    [TipOdeljenjaID]    [int]           NOT NULL,
    [Hitno]             [bit]           NOT NULL DEFAULT(0),
    [Napomena]          [nvarchar](500) NULL,
    CONSTRAINT [PK_Hospitalizacija] PRIMARY KEY CLUSTERED ([HospitalizacijaID] ASC)
)
GO

-- =============================================
-- Tabela: RealizovanaUsluga (veza Pacijent <-> Hospitalizacija)
-- =============================================
CREATE TABLE [dbo].[RealizovanaUsluga] (
    [RealizovanaUslugaID] [int] IDENTITY(1,1) NOT NULL,
    [HospitalizacijaID]   [int]           NOT NULL,
    [PacijentID]          [int]           NOT NULL,
    [RedniBroj]           [int]           NOT NULL,
    [Cena]                [decimal](8,2)  NOT NULL DEFAULT(0),
    [Otkazana]            [bit]           NOT NULL DEFAULT(0),
    [Komentar]            [nvarchar](500) NULL,
    [DatumUnosa]          [datetime]      NOT NULL DEFAULT(GETDATE()),
    CONSTRAINT [PK_RealizovanaUsluga] PRIMARY KEY CLUSTERED ([RealizovanaUslugaID] ASC)
)
GO

-- =============================================
-- Tabela: Korisnik
-- =============================================
CREATE TABLE [dbo].[Korisnik] (
    [KorisnikID] [int] IDENTITY(1,1) NOT NULL,
    [Ime]        [nvarchar](50)  NOT NULL,
    [Prezime]    [nvarchar](50)  NOT NULL,
    [Email]      [nvarchar](100) NOT NULL,
    [Lozinka]    [nvarchar](100) NOT NULL,
    [Uloga]      [nvarchar](30)  NOT NULL,
    CONSTRAINT [PK_Korisnik] PRIMARY KEY CLUSTERED ([KorisnikID] ASC),
    CONSTRAINT [UQ_Korisnik_Email] UNIQUE ([Email])
)
GO

-- =============================================
-- Foreign Keys
-- =============================================
ALTER TABLE [dbo].[Pacijent]
    ADD CONSTRAINT [FK_Pacijent_Odeljenje] FOREIGN KEY([OdeljenjeID]) REFERENCES [dbo].[Odeljenje]([OdeljenjeID])
GO
ALTER TABLE [dbo].[Pacijent]
    ADD CONSTRAINT [FK_Pacijent_TipOdeljenja] FOREIGN KEY([TipOdeljenjaID]) REFERENCES [dbo].[TipOdeljenja]([TipOdeljenjaID])
GO

ALTER TABLE [dbo].[Odeljenje]
    ADD CONSTRAINT [FK_Odeljenje_TipOdeljenja] FOREIGN KEY([TipOdeljenjaID]) REFERENCES [dbo].[TipOdeljenja]([TipOdeljenjaID])
GO

ALTER TABLE [dbo].[Hospitalizacija]
    ADD CONSTRAINT [FK_Hospitalizacija_TipOdeljenja] FOREIGN KEY([TipOdeljenjaID]) REFERENCES [dbo].[TipOdeljenja]([TipOdeljenjaID])
GO

ALTER TABLE [dbo].[RealizovanaUsluga]
    ADD CONSTRAINT [FK_RealizovanaUsluga_Hospitalizacija] FOREIGN KEY([HospitalizacijaID]) REFERENCES [dbo].[Hospitalizacija]([HospitalizacijaID])
GO
ALTER TABLE [dbo].[RealizovanaUsluga]
    ADD CONSTRAINT [FK_RealizovanaUsluga_Pacijent] FOREIGN KEY([PacijentID]) REFERENCES [dbo].[Pacijent]([PacijentID])
GO

-- =============================================
-- Check Constraints
-- =============================================
ALTER TABLE [dbo].[RealizovanaUsluga]
    ADD CONSTRAINT [CHK_RedniBroj] CHECK ([RedniBroj] >= 1 AND [RedniBroj] <= 9999)
GO
ALTER TABLE [dbo].[RealizovanaUsluga]
    ADD CONSTRAINT [CHK_Cena] CHECK ([Cena] >= 0 AND [Cena] <= 9999999.99)
GO
ALTER TABLE [dbo].[Hospitalizacija]
    ADD CONSTRAINT [CHK_BrojPacijenata] CHECK ([BrojPacijenata] >= 1 AND [BrojPacijenata] <= 10000)
GO
ALTER TABLE [dbo].[TipOdeljenja]
    ADD CONSTRAINT [CHK_Skracenica] CHECK (LEN([Skracenica]) >= 2)
GO
ALTER TABLE [dbo].[Pacijent]
    ADD CONSTRAINT [UQ_Pacijent_JMBG] UNIQUE ([JMBG])
GO
ALTER TABLE [dbo].[Hospitalizacija]
    ADD CONSTRAINT [UQ_Hospitalizacija_Naziv] UNIQUE ([Naziv])
GO

-- =============================================
-- Podaci: TipOdeljenja
-- =============================================
SET IDENTITY_INSERT [dbo].[TipOdeljenja] ON
INSERT [dbo].[TipOdeljenja] ([TipOdeljenjaID],[Naziv],[Skracenica]) VALUES (1, N'Interna medicina',   N'INT')
INSERT [dbo].[TipOdeljenja] ([TipOdeljenjaID],[Naziv],[Skracenica]) VALUES (2, N'Hirurgija',          N'HIR')
INSERT [dbo].[TipOdeljenja] ([TipOdeljenjaID],[Naziv],[Skracenica]) VALUES (3, N'Pedijatrija',        N'PED')
INSERT [dbo].[TipOdeljenja] ([TipOdeljenjaID],[Naziv],[Skracenica]) VALUES (4, N'Neurologija',        N'NEU')
INSERT [dbo].[TipOdeljenja] ([TipOdeljenjaID],[Naziv],[Skracenica]) VALUES (5, N'Kardiologija',       N'KAR')
SET IDENTITY_INSERT [dbo].[TipOdeljenja] OFF
GO

-- Odeljenja
SET IDENTITY_INSERT [dbo].[Odeljenje] ON
INSERT [dbo].[Odeljenje] ([OdeljenjeID],[Naziv],[Sprat],[BrojKreveta],[Telefon],[Email],[TipOdeljenjaID])
    VALUES (1, N'Interna A', 2, 30, N'021-111-222', N'interna@bolnica.rs', 1)
INSERT [dbo].[Odeljenje] ([OdeljenjeID],[Naziv],[Sprat],[BrojKreveta],[Telefon],[Email],[TipOdeljenjaID])
    VALUES (2, N'Hirurgija B', 3, 25, N'021-333-444', N'hirurgija@bolnica.rs', 2)
INSERT [dbo].[Odeljenje] ([OdeljenjeID],[Naziv],[Sprat],[BrojKreveta],[Telefon],[Email],[TipOdeljenjaID])
    VALUES (3, N'Pedijatrija C', 1, 20, N'021-555-666', N'pedijatrija@bolnica.rs', 3)
SET IDENTITY_INSERT [dbo].[Odeljenje] OFF
GO

-- Pacijenti
SET IDENTITY_INSERT [dbo].[Pacijent] ON
INSERT [dbo].[Pacijent] ([PacijentID],[Ime],[Prezime],[JMBG],[DatumRodjenja],[OdeljenjeID],[TipOdeljenjaID],[Aktivan])
    VALUES (1, N'Marko',  N'Markovic', N'1005002710015', '2002-05-10', 1, 1, 1)
INSERT [dbo].[Pacijent] ([PacijentID],[Ime],[Prezime],[JMBG],[DatumRodjenja],[OdeljenjeID],[TipOdeljenjaID],[Aktivan])
    VALUES (2, N'Nikola', N'Nikolic',  N'1507003710022', '2003-07-15', 2, 2, 1)
INSERT [dbo].[Pacijent] ([PacijentID],[Ime],[Prezime],[JMBG],[DatumRodjenja],[OdeljenjeID],[TipOdeljenjaID],[Aktivan])
    VALUES (3, N'Ana',    N'Anic',     N'2209001715033', '2001-09-22', 3, 3, 1)
SET IDENTITY_INSERT [dbo].[Pacijent] OFF
GO

-- Hospitalizacije
SET IDENTITY_INSERT [dbo].[Hospitalizacija] ON
INSERT [dbo].[Hospitalizacija] ([HospitalizacijaID],[Naziv],[Lokacija],[TipUsluge],[DatumPrijema],[DatumOtpusta],[BrojPacijenata],[TipOdeljenjaID],[Hitno],[Napomena])
    VALUES (1, N'Hospitalizacija 2026-001', N'Beograd, KC Srbije', N'Dijagnostika', '2026-04-10', '2026-04-15', 12, 1, 0, N'Redovna kontrola')
INSERT [dbo].[Hospitalizacija] ([HospitalizacijaID],[Naziv],[Lokacija],[TipUsluge],[DatumPrijema],[DatumOtpusta],[BrojPacijenata],[TipOdeljenjaID],[Hitno],[Napomena])
    VALUES (2, N'Hospitalizacija 2026-002', N'Novi Sad, KC Vojvodine', N'Hirurgija', '2026-05-20', '2026-05-25', 6, 2, 1, NULL)
SET IDENTITY_INSERT [dbo].[Hospitalizacija] OFF
GO

-- Realizovane usluge
SET IDENTITY_INSERT [dbo].[RealizovanaUsluga] ON
INSERT [dbo].[RealizovanaUsluga] ([RealizovanaUslugaID],[HospitalizacijaID],[PacijentID],[RedniBroj],[Cena],[Otkazana],[Komentar],[DatumUnosa])
    VALUES (1, 1, 1, 1, 15000.00, 0, NULL, CAST(N'2026-04-12T18:00:00' AS DateTime))
INSERT [dbo].[RealizovanaUsluga] ([RealizovanaUslugaID],[HospitalizacijaID],[PacijentID],[RedniBroj],[Cena],[Otkazana],[Komentar],[DatumUnosa])
    VALUES (2, 1, 2, 2, 8000.00,  0, NULL, CAST(N'2026-04-12T18:05:00' AS DateTime))
INSERT [dbo].[RealizovanaUsluga] ([RealizovanaUslugaID],[HospitalizacijaID],[PacijentID],[RedniBroj],[Cena],[Otkazana],[Komentar],[DatumUnosa])
    VALUES (3, 1, 3, 3, 6000.00,  0, NULL, CAST(N'2026-04-12T18:10:00' AS DateTime))
SET IDENTITY_INSERT [dbo].[RealizovanaUsluga] OFF
GO

-- Korisnik (admin)
INSERT INTO [dbo].[Korisnik] (Ime, Prezime, Email, Lozinka, Uloga)
VALUES (N'Admin', N'Administrator', N'admin@bolnica.com', N'admin123', N'Admin')
GO

-- =============================================
-- Stored Procedure: Login
-- =============================================
CREATE PROCEDURE spDajKorisnikaPoKredencijalima
    @Email    NVARCHAR(100),
    @Lozinka  NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT KorisnikID, Ime, Prezime, Email, Lozinka, Uloga
    FROM Korisnik
    WHERE Email = @Email AND Lozinka = @Lozinka;
END
GO
