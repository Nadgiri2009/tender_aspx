SET NOCOUNT ON; SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON;
GO

IF COL_LENGTH('dbo.Users','MobileNo') IS NULL
    ALTER TABLE dbo.Users ADD MobileNo VARCHAR(10) NULL;
IF COL_LENGTH('dbo.Users','RoleCode') IS NULL
    ALTER TABLE dbo.Users ADD RoleCode VARCHAR(20) NULL;
IF COL_LENGTH('dbo.Users','DepartmentId') IS NULL
    ALTER TABLE dbo.Users ADD DepartmentId INT NULL;
IF COL_LENGTH('dbo.Users','Designation') IS NULL
    ALTER TABLE dbo.Users ADD Designation NVARCHAR(100) NULL;
GO

IF NOT EXISTS(SELECT 1 FROM dbo.Departments WHERE DeptName=N'Roads')
    INSERT dbo.Departments(DeptName,DeptCode,SortOrder,IsActive,CreatedAt)
    VALUES(N'Roads','ROADS',1,1,GETDATE());
GO

DECLARE @DeptId INT=(SELECT TOP 1 DeptId FROM dbo.Departments WHERE DeptName=N'Roads');

IF NOT EXISTS(SELECT 1 FROM dbo.Users WHERE MobileNo='9876543210')
    INSERT dbo.Users(FullName,Email,MobileNumber,PasswordHash,Role,MobileNo,RoleCode,DepartmentId,Designation,IsActive)
    VALUES(N'Demo Junior Engineer','je.demo@smc.local','9876543210','DEMO-NO-PASSWORD','Citizen','9876543210','JE',@DeptId,N'Junior Engineer',1);
ELSE
    UPDATE dbo.Users SET FullName=N'Demo Junior Engineer',RoleCode='JE',DepartmentId=@DeptId,Designation=N'Junior Engineer',IsActive=1
    WHERE MobileNo='9876543210';

IF NOT EXISTS(SELECT 1 FROM dbo.Users WHERE MobileNo='9876543211')
    INSERT dbo.Users(FullName,Email,MobileNumber,PasswordHash,Role,MobileNo,RoleCode,DepartmentId,Designation,IsActive)
    VALUES(N'Demo Kaksh Officer','kaksh.demo@smc.local','9876543211','DEMO-NO-PASSWORD','Citizen','9876543211','KAKSH',NULL,N'Nividha Kaksh',1);
ELSE
    UPDATE dbo.Users SET FullName=N'Demo Kaksh Officer',RoleCode='KAKSH',DepartmentId=NULL,Designation=N'Nividha Kaksh',IsActive=1
    WHERE MobileNo='9876543211';

IF NOT EXISTS(SELECT 1 FROM dbo.Users WHERE MobileNo='9876543212')
    INSERT dbo.Users(FullName,Email,MobileNumber,PasswordHash,Role,MobileNo,RoleCode,DepartmentId,Designation,IsActive)
    VALUES(N'Demo Samity Officer','samity.demo@smc.local','9876543212','DEMO-NO-PASSWORD','Citizen','9876543212','SAMITY',NULL,N'Samity',1);
ELSE
    UPDATE dbo.Users SET FullName=N'Demo Samity Officer',RoleCode='SAMITY',DepartmentId=NULL,Designation=N'Samity',IsActive=1
    WHERE MobileNo='9876543212';

IF NOT EXISTS(SELECT 1 FROM dbo.Users WHERE MobileNo='9876543213')
    INSERT dbo.Users(FullName,Email,MobileNumber,PasswordHash,Role,MobileNo,RoleCode,DepartmentId,Designation,IsActive)
    VALUES(N'Demo Chief Audit Officer','audit.demo@smc.local','9876543213','DEMO-NO-PASSWORD','Citizen','9876543213','AUDIT',NULL,N'Chief Audit',1);
ELSE
    UPDATE dbo.Users SET FullName=N'Demo Chief Audit Officer',RoleCode='AUDIT',DepartmentId=NULL,Designation=N'Chief Audit',IsActive=1
    WHERE MobileNo='9876543213';
GO
