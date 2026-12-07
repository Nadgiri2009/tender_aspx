SET NOCOUNT ON; SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON;
GO

DECLARE @DepartmentId INT;
DECLARE @CreatedBy INT;

SELECT TOP 1 @DepartmentId=DeptId
FROM dbo.Departments
WHERE IsActive=1
ORDER BY DeptId;

SELECT @CreatedBy=UserId
FROM dbo.Users
WHERE MobileNo='9876543210' AND IsActive=1;

IF @DepartmentId IS NULL
BEGIN
    RAISERROR('Run SeedDemoUsers.sql first so a demo department exists.',16,1);
    RETURN;
END

IF @CreatedBy IS NULL
BEGIN
    RAISERROR('Run SeedDemoUsers.sql first so the demo JE account exists.',16,1);
    RETURN;
END

IF NOT EXISTS(SELECT 1 FROM dbo.Tenders WHERE TenderNo='SMC-DEMO-2026-001')
BEGIN
    INSERT dbo.Tenders
        (TenderNo,DepartmentId,WorkType,Title,Description,EstimatedCost,TsAaNumber,BudgetHead,
         IsPreBidRequired,PublishDate,PreBidDate,BidCloseDate,TechBidOpenDate,StatusCode,CreatedBy)
    VALUES
        ('SMC-DEMO-2026-001',@DepartmentId,'Road',
         N'DEMO SAMPLE - Road resurfacing and patch repair',
         N'Demonstration record only. This is not a real tender or invitation to bid.',
         4250000.00,N'DEMO-TS-AA-001',N'DEMO - Road maintenance',
         1,DATEADD(DAY,-5,GETDATE()),DATEADD(DAY,-2,GETDATE()),DATEADD(DAY,14,GETDATE()),DATEADD(DAY,15,GETDATE()),
         'JE_TECH_VERIFICATION',@CreatedBy);
END

IF NOT EXISTS(SELECT 1 FROM dbo.Tenders WHERE TenderNo='SMC-DEMO-2026-002')
BEGIN
    INSERT dbo.Tenders
        (TenderNo,DepartmentId,WorkType,Title,Description,EstimatedCost,TsAaNumber,BudgetHead,
         IsPreBidRequired,PublishDate,BidCloseDate,TechBidOpenDate,StatusCode,CreatedBy)
    VALUES
        ('SMC-DEMO-2026-002',@DepartmentId,'Pipeline',
         N'DEMO SAMPLE - Pipeline valve inspection and maintenance',
         N'Demonstration record only. This is not a real tender or invitation to bid.',
         2750000.00,N'DEMO-TS-AA-002',N'DEMO - Water infrastructure',
         0,DATEADD(DAY,-3,GETDATE()),DATEADD(DAY,18,GETDATE()),DATEADD(DAY,19,GETDATE()),
         'KAKSH_SCRUTINY',@CreatedBy);
END

IF NOT EXISTS(SELECT 1 FROM dbo.Tenders WHERE TenderNo='SMC-DEMO-2026-003')
BEGIN
    INSERT dbo.Tenders
        (TenderNo,DepartmentId,WorkType,Title,Description,EstimatedCost,TsAaNumber,BudgetHead,
         IsPreBidRequired,PublishDate,BidCloseDate,TechBidOpenDate,StatusCode,CreatedBy)
    VALUES
        ('SMC-DEMO-2026-003',@DepartmentId,'Other',
         N'DEMO SAMPLE - Ward drainage improvement works',
         N'Demonstration record only. This is not a real tender or invitation to bid.',
         6400000.00,N'DEMO-TS-AA-003',N'DEMO - Ward infrastructure',
         0,DATEADD(DAY,-1,GETDATE()),DATEADD(DAY,21,GETDATE()),DATEADD(DAY,22,GETDATE()),
         'SAMITY_FIN_APPROVAL',@CreatedBy);
END
GO
