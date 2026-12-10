/*
    Adds server-side storage metadata to the existing DocumentFiles table.
    The existing AddDocuments procedure remains responsible for assigning Id,
    DocNo and DocRunningNo. The API updates these columns in the same transaction.
*/

IF COL_LENGTH('dbo.DocumentFiles', 'PatientId') IS NULL
    ALTER TABLE dbo.DocumentFiles ADD PatientId BIGINT NULL;

IF COL_LENGTH('dbo.DocumentFiles', 'RegistrationNo') IS NULL
    ALTER TABLE dbo.DocumentFiles ADD RegistrationNo NVARCHAR(120) NULL;

IF COL_LENGTH('dbo.DocumentFiles', 'VisitNo') IS NULL
    ALTER TABLE dbo.DocumentFiles ADD VisitNo NVARCHAR(120) NULL;

IF COL_LENGTH('dbo.DocumentFiles', 'OriginalFileName') IS NULL
    ALTER TABLE dbo.DocumentFiles ADD OriginalFileName NVARCHAR(250) NULL;

IF COL_LENGTH('dbo.DocumentFiles', 'PhysicalStoragePath') IS NULL
    ALTER TABLE dbo.DocumentFiles ADD PhysicalStoragePath NVARCHAR(1000) NULL;

IF COL_LENGTH('dbo.DocumentFiles', 'DocumentType') IS NULL
    ALTER TABLE dbo.DocumentFiles ADD DocumentType NVARCHAR(100) NULL;

IF COL_LENGTH('dbo.DocumentFiles', 'UploadedBy') IS NULL
    ALTER TABLE dbo.DocumentFiles ADD UploadedBy NVARCHAR(150) NULL;

IF COL_LENGTH('dbo.DocumentFiles', 'UploadDateTime') IS NULL
    ALTER TABLE dbo.DocumentFiles ADD UploadDateTime DATETIME NULL;

IF COL_LENGTH('dbo.DocumentFiles', 'FileExtension') IS NULL
    ALTER TABLE dbo.DocumentFiles ADD FileExtension NVARCHAR(20) NULL;

IF COL_LENGTH('dbo.DocumentFiles', 'ScanUploadSource') IS NULL
    ALTER TABLE dbo.DocumentFiles ADD ScanUploadSource NVARCHAR(50) NULL;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_DocumentFiles_SavedFileName'
      AND object_id = OBJECT_ID('dbo.DocumentFiles')
)
CREATE INDEX IX_DocumentFiles_SavedFileName
    ON dbo.DocumentFiles (SavedFileName);
