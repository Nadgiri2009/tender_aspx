SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON; SET NOCOUNT ON;
GO

IF COL_LENGTH('dbo.Tenders','TenderMethod') IS NULL ALTER TABLE dbo.Tenders ADD TenderMethod NVARCHAR(40) NULL;
IF COL_LENGTH('dbo.Tenders','TenderCategory') IS NULL ALTER TABLE dbo.Tenders ADD TenderCategory NVARCHAR(40) NULL;
IF COL_LENGTH('dbo.Tenders','FinancialYear') IS NULL ALTER TABLE dbo.Tenders ADD FinancialYear VARCHAR(9) NULL;
IF COL_LENGTH('dbo.Tenders','AdditionalConditions') IS NULL ALTER TABLE dbo.Tenders ADD AdditionalConditions NVARCHAR(MAX) NULL;
IF COL_LENGTH('dbo.Tenders','TermsAndConditions') IS NULL ALTER TABLE dbo.Tenders ADD TermsAndConditions NVARCHAR(MAX) NULL;
IF COL_LENGTH('dbo.Tenders','AdministrationApproved') IS NULL ALTER TABLE dbo.Tenders ADD AdministrationApproved BIT NOT NULL CONSTRAINT DF_Tenders_AdminApproved DEFAULT 0;
IF COL_LENGTH('dbo.Tenders','TechnicalSanctionApproved') IS NULL ALTER TABLE dbo.Tenders ADD TechnicalSanctionApproved BIT NOT NULL CONSTRAINT DF_Tenders_TechApproved DEFAULT 0;
IF COL_LENGTH('dbo.Tenders','GeneralBodyApproved') IS NULL ALTER TABLE dbo.Tenders ADD GeneralBodyApproved BIT NOT NULL CONSTRAINT DF_Tenders_GeneralApproved DEFAULT 0;
IF COL_LENGTH('dbo.Tenders','DpdcApproved') IS NULL ALTER TABLE dbo.Tenders ADD DpdcApproved BIT NOT NULL CONSTRAINT DF_Tenders_DpdcApproved DEFAULT 0;
IF COL_LENGTH('dbo.Tenders','BudgetInformation') IS NULL ALTER TABLE dbo.Tenders ADD BudgetInformation NVARCHAR(300) NULL;
IF COL_LENGTH('dbo.Tenders','TechnicalAuthority') IS NULL ALTER TABLE dbo.Tenders ADD TechnicalAuthority NVARCHAR(150) NULL;
IF COL_LENGTH('dbo.Tenders','SanctionDate') IS NULL ALTER TABLE dbo.Tenders ADD SanctionDate DATE NULL;
IF COL_LENGTH('dbo.Tenders','GisPointCount') IS NULL ALTER TABLE dbo.Tenders ADD GisPointCount TINYINT NULL;
IF COL_LENGTH('dbo.Tenders','ThirdLat') IS NULL ALTER TABLE dbo.Tenders ADD ThirdLat DECIMAL(9,6) NULL;
IF COL_LENGTH('dbo.Tenders','ThirdLng') IS NULL ALTER TABLE dbo.Tenders ADD ThirdLng DECIMAL(9,6) NULL;
IF COL_LENGTH('dbo.Tenders','LocationName') IS NULL ALTER TABLE dbo.Tenders ADD LocationName NVARCHAR(250) NULL;
GO

IF OBJECT_ID('dbo.ApplicantAccounts','U') IS NULL
BEGIN
    CREATE TABLE dbo.ApplicantAccounts(
        ApplicantId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        FullName NVARCHAR(120) NOT NULL,
        OrganizationName NVARCHAR(180) NOT NULL,
        MobileNo VARCHAR(10) NOT NULL,
        Email NVARCHAR(254) NOT NULL,
        PasswordSalt VARBINARY(16) NOT NULL,
        PasswordHash VARBINARY(32) NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_ApplicantAccounts_Active DEFAULT 1,
        FailedLoginCount INT NOT NULL CONSTRAINT DF_ApplicantAccounts_Failed DEFAULT 0,
        LockoutUntil DATETIME NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_ApplicantAccounts_Created DEFAULT GETDATE()
    );
    CREATE UNIQUE INDEX UX_ApplicantAccounts_Mobile ON dbo.ApplicantAccounts(MobileNo);
    CREATE UNIQUE INDEX UX_ApplicantAccounts_Email ON dbo.ApplicantAccounts(Email);
END
GO

IF OBJECT_ID('dbo.TenderBids','U') IS NULL
BEGIN
    CREATE TABLE dbo.TenderBids(
        BidId BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TenderId INT NOT NULL,
        ApplicantId INT NOT NULL,
        BidAmount DECIMAL(18,2) NOT NULL,
        TechnicalProposal NVARCHAR(MAX) NOT NULL,
        Status VARCHAR(20) NOT NULL CONSTRAINT DF_TenderBids_Status DEFAULT 'SUBMITTED',
        SubmittedAt DATETIME NOT NULL CONSTRAINT DF_TenderBids_Submitted DEFAULT GETDATE(),
        CONSTRAINT CK_TenderBids_Amount CHECK(BidAmount > 0),
        CONSTRAINT FK_TenderBids_Tenders FOREIGN KEY(TenderId) REFERENCES dbo.Tenders(TenderId),
        CONSTRAINT FK_TenderBids_Applicants FOREIGN KEY(ApplicantId) REFERENCES dbo.ApplicantAccounts(ApplicantId),
        CONSTRAINT UQ_TenderBids_TenderApplicant UNIQUE(TenderId,ApplicantId)
    );
END
GO

IF OBJECT_ID('dbo.TenderBidDocuments','U') IS NULL
BEGIN
    CREATE TABLE dbo.TenderBidDocuments(
        BidDocumentId BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        BidId BIGINT NOT NULL,
        DocumentType VARCHAR(30) NOT NULL,
        OriginalFileName NVARCHAR(255) NOT NULL,
        StoredFileName NVARCHAR(255) NOT NULL,
        ContentType NVARCHAR(100) NULL,
        FileSizeBytes BIGINT NOT NULL,
        Sha256Hash VARCHAR(64) NOT NULL,
        UploadedAt DATETIME NOT NULL CONSTRAINT DF_TenderBidDocuments_Uploaded DEFAULT GETDATE(),
        CONSTRAINT CK_TenderBidDocuments_Type CHECK(DocumentType IN ('TECHNICAL','FINANCIAL')),
        CONSTRAINT FK_TenderBidDocuments_Bids FOREIGN KEY(BidId) REFERENCES dbo.TenderBids(BidId)
    );
END
GO
