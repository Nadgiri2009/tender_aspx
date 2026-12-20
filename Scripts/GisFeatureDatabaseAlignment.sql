SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF COL_LENGTH('dbo.Tenders', 'GisFeatureType') IS NULL
    ALTER TABLE dbo.Tenders ADD GisFeatureType NVARCHAR(100) NULL;
IF COL_LENGTH('dbo.Tenders', 'GisFeatureId') IS NULL
    ALTER TABLE dbo.Tenders ADD GisFeatureId NVARCHAR(100) NULL;
IF COL_LENGTH('dbo.Tenders', 'GisGeometryJson') IS NULL
    ALTER TABLE dbo.Tenders ADD GisGeometryJson NVARCHAR(MAX) NULL;
GO
