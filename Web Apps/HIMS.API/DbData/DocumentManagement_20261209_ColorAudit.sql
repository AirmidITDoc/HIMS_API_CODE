/*
    Adds folder display color and structured document audit history.
    Deploy through the normal database change process.
*/

IF COL_LENGTH('dbo.DocumentCategories', 'Color') IS NULL
    ALTER TABLE dbo.DocumentCategories ADD Color NVARCHAR(20) NULL;

IF OBJECT_ID('dbo.DocumentAuditLog', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentAuditLog
    (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DocumentAuditLog PRIMARY KEY,
        DocumentId BIGINT NULL,
        AdmissionId BIGINT NULL,
        CategoryId BIGINT NULL,
        PatientId BIGINT NULL,
        RegistrationNo NVARCHAR(120) NULL,
        VisitNo NVARCHAR(120) NULL,
        Action NVARCHAR(30) NOT NULL,
        FileName NVARCHAR(250) NULL,
        Details NVARCHAR(MAX) NULL,
        ActionById BIGINT NOT NULL,
        ActionByName NVARCHAR(250) NULL,
        ActionDate DATETIME2(3) NOT NULL
    );
END;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_DocumentAuditLog_PatientVisit_Date'
      AND object_id = OBJECT_ID('dbo.DocumentAuditLog')
)
CREATE INDEX IX_DocumentAuditLog_PatientVisit_Date
    ON dbo.DocumentAuditLog (PatientId, AdmissionId, ActionDate DESC, Id DESC)
    INCLUDE (DocumentId, Action, FileName, ActionById, ActionByName);

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_DocumentAuditLog_Document_Date'
      AND object_id = OBJECT_ID('dbo.DocumentAuditLog')
)
CREATE INDEX IX_DocumentAuditLog_Document_Date
    ON dbo.DocumentAuditLog (DocumentId, ActionDate DESC, Id DESC);
