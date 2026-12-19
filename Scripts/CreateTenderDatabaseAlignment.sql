SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* Create Tender alignment:
   - Pre-bid meeting selection is optional and may be NULL.
   - Existing budget text is copied into the single BudgetHead field.
   - BudgetInformation remains for backward compatibility and is kept in sync.
   TenderCategory and TenderMethod remain in the schema for existing records and
   workflows; the Create Tender UI no longer writes or displays them.
*/

IF COL_LENGTH('dbo.Tenders', 'IsPreBidRequired') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Tenders ALTER COLUMN IsPreBidRequired BIT NULL;
END
GO

IF COL_LENGTH('dbo.Tenders', 'BudgetHead') IS NOT NULL
   AND COL_LENGTH('dbo.Tenders', 'BudgetInformation') IS NOT NULL
BEGIN
    UPDATE dbo.Tenders
    SET BudgetHead = CASE
            WHEN NULLIF(LTRIM(RTRIM(CONVERT(NVARCHAR(300), BudgetInformation))), '') IS NOT NULL
                THEN LEFT(CONVERT(NVARCHAR(300), BudgetInformation), 100)
            ELSE BudgetHead
        END,
        BudgetInformation = CASE
            WHEN NULLIF(LTRIM(RTRIM(CONVERT(NVARCHAR(300), BudgetInformation))), '') IS NOT NULL
                THEN LEFT(CONVERT(NVARCHAR(300), BudgetInformation), 300)
            ELSE CONVERT(NVARCHAR(300), BudgetHead)
        END
    WHERE NULLIF(LTRIM(RTRIM(CONVERT(NVARCHAR(300), BudgetInformation))), '') IS NOT NULL
       OR NULLIF(LTRIM(RTRIM(CONVERT(NVARCHAR(300), BudgetHead))), '') IS NOT NULL;
END
GO
