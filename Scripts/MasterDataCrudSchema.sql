-- Run after SMC_Tender_Schema.sql and PublicBiddingSchema.sql; safe to re-run.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID('dbo.Designations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Designations
    (
        DesignationId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Designations PRIMARY KEY,
        DesignationName NVARCHAR(100) NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Designations_IsActive DEFAULT 1,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_Designations_CreatedAt DEFAULT GETDATE()
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UX_Designations_Name' AND object_id=OBJECT_ID('dbo.Designations'))
    CREATE UNIQUE INDEX UX_Designations_Name ON dbo.Designations(DesignationName);
GO

INSERT dbo.Designations(DesignationName)
SELECT DISTINCT LTRIM(RTRIM(u.Designation))
FROM dbo.Users u
WHERE NULLIF(LTRIM(RTRIM(u.Designation)), '') IS NOT NULL
  AND NOT EXISTS
  (
      SELECT 1 FROM dbo.Designations d
      WHERE d.DesignationName = LTRIM(RTRIM(u.Designation))
  );
GO

IF OBJECT_ID('dbo.TenderCategories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TenderCategories
    (
        CategoryCode VARCHAR(40) NOT NULL CONSTRAINT PK_TenderCategories PRIMARY KEY,
        CategoryName NVARCHAR(80) NOT NULL,
        SortOrder INT NOT NULL CONSTRAINT DF_TenderCategories_SortOrder DEFAULT 0,
        IsActive BIT NOT NULL CONSTRAINT DF_TenderCategories_IsActive DEFAULT 1
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UX_TenderCategories_Name' AND object_id=OBJECT_ID('dbo.TenderCategories'))
    CREATE UNIQUE INDEX UX_TenderCategories_Name ON dbo.TenderCategories(CategoryName);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TenderCategories WHERE CategoryCode='WORKS')
    INSERT dbo.TenderCategories(CategoryCode,CategoryName,SortOrder) VALUES('WORKS',N'Works',1);
IF NOT EXISTS (SELECT 1 FROM dbo.TenderCategories WHERE CategoryCode='GOODS')
    INSERT dbo.TenderCategories(CategoryCode,CategoryName,SortOrder) VALUES('GOODS',N'Goods',2);
IF NOT EXISTS (SELECT 1 FROM dbo.TenderCategories WHERE CategoryCode='SERVICES')
    INSERT dbo.TenderCategories(CategoryCode,CategoryName,SortOrder) VALUES('SERVICES',N'Services',3);
IF NOT EXISTS (SELECT 1 FROM dbo.TenderCategories WHERE CategoryCode='CONSULTANCY')
    INSERT dbo.TenderCategories(CategoryCode,CategoryName,SortOrder) VALUES('CONSULTANCY',N'Consultancy',4);
GO

IF OBJECT_ID('dbo.TenderMethods', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TenderMethods
    (
        MethodCode VARCHAR(40) NOT NULL CONSTRAINT PK_TenderMethods PRIMARY KEY,
        MethodName NVARCHAR(80) NOT NULL,
        SortOrder INT NOT NULL CONSTRAINT DF_TenderMethods_SortOrder DEFAULT 0,
        IsActive BIT NOT NULL CONSTRAINT DF_TenderMethods_IsActive DEFAULT 1
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='UX_TenderMethods_Name' AND object_id=OBJECT_ID('dbo.TenderMethods'))
    CREATE UNIQUE INDEX UX_TenderMethods_Name ON dbo.TenderMethods(MethodName);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TenderMethods WHERE MethodCode='OPEN_E_TENDER')
    INSERT dbo.TenderMethods(MethodCode,MethodName,SortOrder) VALUES('OPEN_E_TENDER',N'Open e-Tender',1);
IF NOT EXISTS (SELECT 1 FROM dbo.TenderMethods WHERE MethodCode='LIMITED')
    INSERT dbo.TenderMethods(MethodCode,MethodName,SortOrder) VALUES('LIMITED',N'Limited Tender',2);
IF NOT EXISTS (SELECT 1 FROM dbo.TenderMethods WHERE MethodCode='SINGLE')
    INSERT dbo.TenderMethods(MethodCode,MethodName,SortOrder) VALUES('SINGLE',N'Single Tender',3);
IF NOT EXISTS (SELECT 1 FROM dbo.TenderMethods WHERE MethodCode='RFQ')
    INSERT dbo.TenderMethods(MethodCode,MethodName,SortOrder) VALUES('RFQ',N'Request for Quotation',4);
GO
