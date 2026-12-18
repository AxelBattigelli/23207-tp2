-- SQL Server. Créer d'abord la base Stationnement, puis exécuter ce script.
IF OBJECT_ID(N'dbo.Sejours', N'U') IS NOT NULL DROP TABLE dbo.Sejours;
IF OBJECT_ID(N'dbo.Abonnements', N'U') IS NOT NULL DROP TABLE dbo.Abonnements;
IF OBJECT_ID(N'dbo.Gestionnaires', N'U') IS NOT NULL DROP TABLE dbo.Gestionnaires;
IF OBJECT_ID(N'dbo.Parcs', N'U') IS NOT NULL DROP TABLE dbo.Parcs;
GO

CREATE TABLE dbo.Parcs (
    Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Numero nvarchar(20) NOT NULL,
    Nom nvarchar(120) NOT NULL,
    Description nvarchar(max) NOT NULL,
    Adresse nvarchar(max) NOT NULL,
    Capacite int NOT NULL,
    TarifHoraireSemaine decimal(8,2) NOT NULL,
    TarifHoraireFinSemaine decimal(8,2) NOT NULL,
    PlafondSemaine decimal(8,2) NOT NULL,
    PlafondFinSemaine decimal(8,2) NOT NULL
);

CREATE TABLE dbo.Gestionnaires (
    Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Nom nvarchar(max) NOT NULL,
    Courriel nvarchar(120) NOT NULL,
    MotDePasse nvarchar(80) NOT NULL,
    Matricule nvarchar(max) NOT NULL,
    Telephone nvarchar(max) NOT NULL,
    Adresse nvarchar(max) NOT NULL,
    CONSTRAINT UQ_Gestionnaires_Courriel UNIQUE (Courriel)
);

CREATE TABLE dbo.Abonnements (
    Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    NumeroCarte nvarchar(20) NOT NULL,
    Titulaire nvarchar(120) NOT NULL,
    Adresse nvarchar(max) NOT NULL,
    Cellulaire nvarchar(max) NOT NULL,
    Expiration datetime2 NOT NULL,
    CONSTRAINT UQ_Abonnements_NumeroCarte UNIQUE (NumeroCarte)
);

CREATE TABLE dbo.Sejours (
    Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    NumeroTicket nvarchar(40) NULL,
    AbonnementId int NULL,
    DateEntree datetime2 NOT NULL,
    DateSortie datetime2 NULL,
    PassageEntree bit NOT NULL,
    PassageSortie bit NOT NULL,
    BarriereEntreeOuverte bit NOT NULL,
    BarriereSortieOuverte bit NOT NULL,
    TicketInvalide bit NOT NULL,
    TarifHoraireSemaine decimal(8,2) NOT NULL,
    TarifHoraireFinSemaine decimal(8,2) NOT NULL,
    PlafondSemaine decimal(8,2) NOT NULL,
    PlafondFinSemaine decimal(8,2) NOT NULL,
    MontantPaye decimal(8,2) NULL,
    ModePaiement nvarchar(20) NULL,
    DatePaiement datetime2 NULL,
    NumeroRecu nvarchar(40) NULL,
    CarteMasquee nvarchar(20) NULL,
    CONSTRAINT UQ_Sejours_NumeroTicket UNIQUE (NumeroTicket)
);
GO
