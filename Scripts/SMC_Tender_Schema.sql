/* SMC Tender Management System - idempotent schema (NO stored procedures)
   Run in SSMS (or sqlcmd -I) against the EXISTING SMC database. Safe to re-run. */
SET QUOTED_IDENTIFIER ON; SET ANSI_NULLS ON;
GO
/* ---------- Master tables (created only if absent; existing ones are reused untouched) ---------- */
IF OBJECT_ID('dbo.Departments','U') IS NULL
CREATE TABLE dbo.Departments(DepartmentId INT IDENTITY(1,1) PRIMARY KEY, DepartmentName NVARCHAR(150) NOT NULL);
GO
IF OBJECT_ID('dbo.WorkTypes','U') IS NULL
BEGIN
  CREATE TABLE dbo.WorkTypes(WorkTypeCode VARCHAR(30) NOT NULL PRIMARY KEY, WorkTypeName NVARCHAR(100) NOT NULL,
                             RequiresGis BIT NOT NULL DEFAULT 0, SortOrder INT NOT NULL DEFAULT 0, IsActive BIT NOT NULL DEFAULT 1);
END
GO
/* Reference values defined by the specification (not dummy data) */
IF NOT EXISTS(SELECT 1 FROM dbo.WorkTypes WHERE WorkTypeCode='Road')     INSERT dbo.WorkTypes VALUES('Road',N'Road',1,1,1);
IF NOT EXISTS(SELECT 1 FROM dbo.WorkTypes WHERE WorkTypeCode='Pipeline') INSERT dbo.WorkTypes VALUES('Pipeline',N'Pipeline',1,2,1);
IF NOT EXISTS(SELECT 1 FROM dbo.WorkTypes WHERE WorkTypeCode='Other')    INSERT dbo.WorkTypes VALUES('Other',N'Other',0,3,1);
GO
/* ---------- Users (reuse/extend) ---------- */
IF OBJECT_ID('dbo.Users','U') IS NULL
CREATE TABLE dbo.Users(UserId INT IDENTITY(1,1) PRIMARY KEY, FullName NVARCHAR(120) NOT NULL, MobileNo VARCHAR(10) NOT NULL,
  RoleCode VARCHAR(20) NOT NULL, DepartmentId INT NULL, Designation NVARCHAR(100) NULL, IsActive BIT NOT NULL DEFAULT 1);
ELSE
BEGIN
  IF COL_LENGTH('dbo.Users','FullName')    IS NULL ALTER TABLE dbo.Users ADD FullName NVARCHAR(120) NULL;
  IF COL_LENGTH('dbo.Users','MobileNo')    IS NULL ALTER TABLE dbo.Users ADD MobileNo VARCHAR(10) NULL;
  IF COL_LENGTH('dbo.Users','RoleCode')    IS NULL ALTER TABLE dbo.Users ADD RoleCode VARCHAR(20) NULL;
  IF COL_LENGTH('dbo.Users','DepartmentId')IS NULL ALTER TABLE dbo.Users ADD DepartmentId INT NULL;
  IF COL_LENGTH('dbo.Users','Designation') IS NULL ALTER TABLE dbo.Users ADD Designation NVARCHAR(100) NULL;
  IF COL_LENGTH('dbo.Users','IsActive')    IS NULL ALTER TABLE dbo.Users ADD IsActive BIT NOT NULL DEFAULT 1;
END
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name='UX_Users_MobileNo' AND object_id=OBJECT_ID('dbo.Users'))
  CREATE UNIQUE INDEX UX_Users_MobileNo ON dbo.Users(MobileNo) WHERE MobileNo IS NOT NULL;
GO
/* ---------- OtpLogs ---------- */
IF OBJECT_ID('dbo.OtpLogs','U') IS NULL
CREATE TABLE dbo.OtpLogs(OtpId BIGINT IDENTITY(1,1) PRIMARY KEY, MobileNo VARCHAR(10) NOT NULL, OtpHash VARCHAR(64) NOT NULL,
  CreatedAt DATETIME NOT NULL DEFAULT GETDATE(), ExpiresAt DATETIME NOT NULL, AttemptCount INT NOT NULL DEFAULT 0,
  IsUsed BIT NOT NULL DEFAULT 0, RequestIp VARCHAR(45) NULL);
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name='IX_OtpLogs_Mobile' AND object_id=OBJECT_ID('dbo.OtpLogs'))
  CREATE INDEX IX_OtpLogs_Mobile ON dbo.OtpLogs(MobileNo, OtpId DESC);
GO
/* ---------- Tenders ---------- */
IF OBJECT_ID('dbo.Tenders','U') IS NULL
CREATE TABLE dbo.Tenders(
  TenderId INT IDENTITY(1,1) PRIMARY KEY,
  TenderNo VARCHAR(50) NOT NULL CONSTRAINT UQ_Tenders_TenderNo UNIQUE,
  DepartmentId INT NOT NULL,
  WorkType VARCHAR(30) NOT NULL,
  Title NVARCHAR(100) NOT NULL,
  Description NVARCHAR(MAX) NULL,
  EstimatedCost DECIMAL(18,2) NOT NULL,
  TsAaNumber NVARCHAR(100) NOT NULL,
  BudgetHead NVARCHAR(100) NOT NULL,
  IsPreBidRequired BIT NOT NULL CONSTRAINT DF_Tenders_PreBid DEFAULT 0,
  AdditionalTerms NVARCHAR(MAX) NULL,
  StartLat DECIMAL(9,6) NULL, StartLng DECIMAL(9,6) NULL, EndLat DECIMAL(9,6) NULL, EndLng DECIMAL(9,6) NULL,
  MahaTendersRefNo NVARCHAR(100) NULL, PublishDate DATETIME NULL, PreBidDate DATETIME NULL, BidCloseDate DATETIME NULL,
  TechBidOpenDate DATETIME NULL, ExtensionDate DATETIME NULL,
  StatusCode VARCHAR(30) NOT NULL CONSTRAINT DF_Tenders_Status DEFAULT 'PENDING_DATES_NIT',
  PbgVerified BIT NOT NULL CONSTRAINT DF_Tenders_Pbg DEFAULT 0, PbgDetails NVARCHAR(200) NULL,
  WorkOrderDone BIT NOT NULL CONSTRAINT DF_Tenders_WoDone DEFAULT 0, TenderAgreementDone BIT NOT NULL CONSTRAINT DF_Tenders_AgDone DEFAULT 0,
  WorkOrderNo VARCHAR(60) NULL, AwardedAt DATETIME NULL,
  CreatedBy INT NOT NULL, CreatedAt DATETIME NOT NULL CONSTRAINT DF_Tenders_Created DEFAULT GETDATE(),
  UpdatedAt DATETIME NOT NULL CONSTRAINT DF_Tenders_Updated DEFAULT GETDATE(),
  CONSTRAINT CK_Tenders_Status CHECK (StatusCode IN ('PENDING_DATES_NIT','JE_TECH_VERIFICATION','KAKSH_SCRUTINY','SHORTFALL_ACTIVE',
     'SAMITY_FIN_APPROVAL','JE_FIN_ENTRY','CHIEF_AUDIT_APPROVAL','READY_FOR_WO','AWARDED')),
  CONSTRAINT CK_Tenders_Cost CHECK (EstimatedCost > 0));
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name='IX_Tenders_Status' AND object_id=OBJECT_ID('dbo.Tenders'))
  CREATE INDEX IX_Tenders_Status ON dbo.Tenders(StatusCode, DepartmentId);
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name='IX_Tenders_Split' AND object_id=OBJECT_ID('dbo.Tenders'))
  CREATE INDEX IX_Tenders_Split ON dbo.Tenders(DepartmentId, BudgetHead, CreatedAt);
GO
/* Soft FKs to master tables: skipped (with a message) if the existing master tables have a different key shape */
BEGIN TRY
  IF NOT EXISTS(SELECT 1 FROM sys.foreign_keys WHERE name='FK_Tenders_Departments')
    ALTER TABLE dbo.Tenders ADD CONSTRAINT FK_Tenders_Departments FOREIGN KEY(DepartmentId) REFERENCES dbo.Departments(DepartmentId);
END TRY BEGIN CATCH PRINT 'FK_Tenders_Departments skipped: ' + ERROR_MESSAGE(); END CATCH
BEGIN TRY
  IF NOT EXISTS(SELECT 1 FROM sys.foreign_keys WHERE name='FK_Tenders_WorkTypes')
    ALTER TABLE dbo.Tenders ADD CONSTRAINT FK_Tenders_WorkTypes FOREIGN KEY(WorkType) REFERENCES dbo.WorkTypes(WorkTypeCode);
END TRY BEGIN CATCH PRINT 'FK_Tenders_WorkTypes skipped: ' + ERROR_MESSAGE(); END CATCH
BEGIN TRY
  IF NOT EXISTS(SELECT 1 FROM sys.foreign_keys WHERE name='FK_Tenders_CreatedBy')
    ALTER TABLE dbo.Tenders ADD CONSTRAINT FK_Tenders_CreatedBy FOREIGN KEY(CreatedBy) REFERENCES dbo.Users(UserId);
END TRY BEGIN CATCH PRINT 'FK_Tenders_CreatedBy skipped: ' + ERROR_MESSAGE(); END CATCH
GO
/* ---------- TenderDocuments ---------- */
IF OBJECT_ID('dbo.TenderDocuments','U') IS NULL
CREATE TABLE dbo.TenderDocuments(DocId INT IDENTITY(1,1) PRIMARY KEY,
  TenderId INT NOT NULL CONSTRAINT FK_TenderDocuments_Tenders FOREIGN KEY REFERENCES dbo.Tenders(TenderId),
  DocCategory VARCHAR(50) NOT NULL, OriginalFileName NVARCHAR(255) NOT NULL, StoredFileName NVARCHAR(255) NOT NULL,
  ContentType VARCHAR(100) NULL, FileSizeBytes BIGINT NULL, Sha256Hash VARCHAR(64) NOT NULL, UploadedBy INT NOT NULL,
  UploadedAt DATETIME NOT NULL DEFAULT GETDATE(),
  CONSTRAINT CK_TenderDocuments_Cat CHECK (DocCategory IN ('BOQ','TS_AA','ESTIMATE','NIT','TECH_SCRUTINY','SHORTFALL_RESP',
     'COMPARATIVE_CHART','AUDIT_NOTE','WORK_ORDER','AGREEMENT','CORRIGENDUM')));
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name='IX_TenderDocuments_Tender' AND object_id=OBJECT_ID('dbo.TenderDocuments'))
  CREATE INDEX IX_TenderDocuments_Tender ON dbo.TenderDocuments(TenderId, DocCategory);
GO
/* ---------- TenderShortfalls ---------- */
IF OBJECT_ID('dbo.TenderShortfalls','U') IS NULL
CREATE TABLE dbo.TenderShortfalls(ShortfallId INT IDENTITY(1,1) PRIMARY KEY,
  TenderId INT NOT NULL CONSTRAINT FK_TenderShortfalls_Tenders FOREIGN KEY REFERENCES dbo.Tenders(TenderId),
  MissingDocsList NVARCHAR(MAX) NOT NULL,
  DurationDays INT NOT NULL CONSTRAINT CK_Shortfall_Days CHECK (DurationDays >= 3),
  ExpiryDate DATETIME NOT NULL,
  ReminderSentCount INT NOT NULL CONSTRAINT DF_Shortfall_Rem DEFAULT 0 CONSTRAINT CK_Shortfall_Rem CHECK (ReminderSentCount <= 1),
  ReminderSentAt DATETIME NULL,
  Status VARCHAR(20) NOT NULL CONSTRAINT DF_Shortfall_Status DEFAULT 'OPEN' CONSTRAINT CK_Shortfall_Status CHECK (Status IN ('OPEN','RESOLVED','EXPIRED')),
  Remarks NVARCHAR(MAX) NULL, CreatedBy INT NOT NULL, CreatedAt DATETIME NOT NULL DEFAULT GETDATE());
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name='IX_Shortfalls_Tender' AND object_id=OBJECT_ID('dbo.TenderShortfalls'))
  CREATE INDEX IX_Shortfalls_Tender ON dbo.TenderShortfalls(TenderId, Status);
GO
/* ---------- FinancialBidDetails ---------- */
IF OBJECT_ID('dbo.FinancialBidDetails','U') IS NULL
CREATE TABLE dbo.FinancialBidDetails(FinId INT IDENTITY(1,1) PRIMARY KEY,
  TenderId INT NOT NULL CONSTRAINT FK_FinBid_Tenders FOREIGN KEY REFERENCES dbo.Tenders(TenderId),
  L1BidderName NVARCHAR(200) NOT NULL, L1Amount DECIMAL(18,2) NOT NULL, L2BidderName NVARCHAR(200) NULL,
  L2Amount DECIMAL(18,2) NULL, L3Amount DECIMAL(18,2) NULL, VariancePercent DECIMAL(6,2) NOT NULL,
  AsdRequired BIT NOT NULL DEFAULT 0,
  ComparativeDocId INT NOT NULL CONSTRAINT FK_FinBid_Docs FOREIGN KEY REFERENCES dbo.TenderDocuments(DocId),
  Remarks NVARCHAR(MAX) NULL, EnteredBy INT NOT NULL, EnteredAt DATETIME NOT NULL DEFAULT GETDATE());
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name='IX_FinBid_Tender' AND object_id=OBJECT_ID('dbo.FinancialBidDetails'))
  CREATE INDEX IX_FinBid_Tender ON dbo.FinancialBidDetails(TenderId, FinId DESC);
GO
/* ---------- AuditTrailLogs (append-only) ---------- */
IF OBJECT_ID('dbo.AuditTrailLogs','U') IS NULL
CREATE TABLE dbo.AuditTrailLogs(LogId BIGINT IDENTITY(1,1) PRIMARY KEY, TenderId INT NOT NULL, FromStatus VARCHAR(30) NULL,
  ToStatus VARCHAR(30) NOT NULL, ActionTitle NVARCHAR(150) NOT NULL, Remarks NVARCHAR(MAX) NULL, ActorUserId INT NOT NULL,
  ActorRole VARCHAR(20) NOT NULL, IpAddress VARCHAR(45) NULL, DocumentHash VARCHAR(64) NULL, LoggedAt DATETIME NOT NULL DEFAULT GETDATE());
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name='IX_Audit_Tender' AND object_id=OBJECT_ID('dbo.AuditTrailLogs'))
  CREATE INDEX IX_Audit_Tender ON dbo.AuditTrailLogs(TenderId, LogId);
GO
/* Immutability enforcement: a trigger (not a stored procedure) rejecting UPDATE/DELETE */
IF OBJECT_ID('dbo.TR_AuditTrailLogs_Immutable','TR') IS NULL
EXEC('CREATE TRIGGER dbo.TR_AuditTrailLogs_Immutable ON dbo.AuditTrailLogs INSTEAD OF UPDATE, DELETE AS
      BEGIN RAISERROR(''AuditTrailLogs is append-only.'',16,1); END');
GO
/* ---------- ErrorLogs ---------- */
IF OBJECT_ID('dbo.ErrorLogs','U') IS NULL
CREATE TABLE dbo.ErrorLogs(ErrorId BIGINT IDENTITY(1,1) PRIMARY KEY, PageUrl NVARCHAR(300) NULL, UserId INT NULL,
  Message NVARCHAR(MAX) NULL, StackTrace NVARCHAR(MAX) NULL, LoggedAt DATETIME NOT NULL DEFAULT GETDATE());
GO
PRINT 'SMC Tender schema is up to date.';
