/*
    Phase 1 foundation for Document Intelligence.
    This migration adds configuration-driven metadata, immutable document versions,
    and durable AI work records. It intentionally contains no OCR or model inference.
*/

IF OBJECT_ID('dbo.DocumentMetadataDefinition', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentMetadataDefinition
    (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DocumentMetadataDefinition PRIMARY KEY,
        Scope NVARCHAR(30) NOT NULL,
        HospitalId BIGINT NULL,
        UnitId BIGINT NULL,
        DocumentCategoryId BIGINT NULL,
        FieldKey NVARCHAR(100) NOT NULL,
        Label NVARCHAR(200) NOT NULL,
        DataType NVARCHAR(30) NOT NULL,
        IsRequired BIT NOT NULL CONSTRAINT DF_DocumentMetadataDefinition_IsRequired DEFAULT (0),
        ValidationExpression NVARCHAR(2000) NULL,
        OptionsJson NVARCHAR(MAX) NULL,
        DisplayOrder INT NOT NULL CONSTRAINT DF_DocumentMetadataDefinition_DisplayOrder DEFAULT (0),
        IsSensitive BIT NOT NULL CONSTRAINT DF_DocumentMetadataDefinition_IsSensitive DEFAULT (0),
        MaskPolicy NVARCHAR(100) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_DocumentMetadataDefinition_IsActive DEFAULT (1),
        EffectiveFrom DATETIME NOT NULL,
        EffectiveTo DATETIME NULL,
        CreatedById INT NOT NULL,
        CreatedByName NVARCHAR(250) NOT NULL,
        CreatedDate DATETIME NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_DocumentMetadataDefinition_Scope' AND object_id = OBJECT_ID('dbo.DocumentMetadataDefinition'))
    CREATE INDEX IX_DocumentMetadataDefinition_Scope
        ON dbo.DocumentMetadataDefinition(HospitalId, UnitId, DocumentCategoryId, IsActive, DisplayOrder);

IF OBJECT_ID('dbo.DocumentVersion', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentVersion
    (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DocumentVersion PRIMARY KEY,
        DocumentId BIGINT NOT NULL CONSTRAINT FK_DocumentVersion_DocumentFile FOREIGN KEY REFERENCES dbo.DocumentFiles(Id),
        VersionNumber INT NOT NULL,
        ParentVersionId BIGINT NULL CONSTRAINT FK_DocumentVersion_Parent FOREIGN KEY REFERENCES dbo.DocumentVersion(Id),
        ReplacesVersionId BIGINT NULL CONSTRAINT FK_DocumentVersion_Replaces FOREIGN KEY REFERENCES dbo.DocumentVersion(Id),
        FileLocator NVARCHAR(1000) NOT NULL,
        ContentHash NVARCHAR(64) NOT NULL,
        FileSize BIGINT NOT NULL,
        MimeType NVARCHAR(150) NULL,
        Source NVARCHAR(50) NOT NULL,
        CreatedById INT NOT NULL,
        CreatedByName NVARCHAR(250) NOT NULL,
        CreatedDate DATETIME NOT NULL,
        Reason NVARCHAR(500) NULL,
        LegalHold BIT NOT NULL CONSTRAINT DF_DocumentVersion_LegalHold DEFAULT (0),
        CONSTRAINT CK_DocumentVersion_Number CHECK (VersionNumber > 0),
        CONSTRAINT CK_DocumentVersion_FileSize CHECK (FileSize >= 0),
        CONSTRAINT CK_DocumentVersion_Hash CHECK (LEN(ContentHash) >= 32)
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_DocumentVersion_Document_Number' AND object_id = OBJECT_ID('dbo.DocumentVersion'))
    CREATE UNIQUE INDEX UX_DocumentVersion_Document_Number ON dbo.DocumentVersion(DocumentId, VersionNumber);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_DocumentVersion_Document_Date' AND object_id = OBJECT_ID('dbo.DocumentVersion'))
    CREATE INDEX IX_DocumentVersion_Document_Date ON dbo.DocumentVersion(DocumentId, CreatedDate DESC, Id DESC);

IF OBJECT_ID('dbo.DocumentMetadataValue', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentMetadataValue
    (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DocumentMetadataValue PRIMARY KEY,
        DocumentVersionId BIGINT NOT NULL CONSTRAINT FK_DocumentMetadataValue_Version FOREIGN KEY REFERENCES dbo.DocumentVersion(Id),
        DefinitionId BIGINT NOT NULL CONSTRAINT FK_DocumentMetadataValue_Definition FOREIGN KEY REFERENCES dbo.DocumentMetadataDefinition(Id),
        RawValue NVARCHAR(MAX) NULL,
        NormalizedValue NVARCHAR(MAX) NULL,
        Source NVARCHAR(30) NOT NULL,
        Confidence DECIMAL(5,2) NULL,
        ReviewedById INT NULL,
        ReviewedByName NVARCHAR(250) NULL,
        ApprovedDate DATETIME NULL,
        CreatedDate DATETIME NOT NULL,
        ModifiedDate DATETIME NULL,
        CONSTRAINT CK_DocumentMetadataValue_Confidence CHECK (Confidence IS NULL OR Confidence BETWEEN 0 AND 100)
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_DocumentMetadataValue_Version_Definition' AND object_id = OBJECT_ID('dbo.DocumentMetadataValue'))
    CREATE UNIQUE INDEX UX_DocumentMetadataValue_Version_Definition ON dbo.DocumentMetadataValue(DocumentVersionId, DefinitionId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_DocumentMetadataValue_Definition' AND object_id = OBJECT_ID('dbo.DocumentMetadataValue'))
    CREATE INDEX IX_DocumentMetadataValue_Definition ON dbo.DocumentMetadataValue(DefinitionId, DocumentVersionId);

IF OBJECT_ID('dbo.DocumentAiJob', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentAiJob
    (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DocumentAiJob PRIMARY KEY,
        DocumentId BIGINT NOT NULL CONSTRAINT FK_DocumentAiJob_DocumentFile FOREIGN KEY REFERENCES dbo.DocumentFiles(Id),
        DocumentVersionId BIGINT NULL CONSTRAINT FK_DocumentAiJob_DocumentVersion FOREIGN KEY REFERENCES dbo.DocumentVersion(Id),
        JobType NVARCHAR(50) NOT NULL,
        QueueName NVARCHAR(50) NOT NULL,
        Status NVARCHAR(30) NOT NULL,
        Stage NVARCHAR(60) NOT NULL,
        Priority INT NOT NULL CONSTRAINT DF_DocumentAiJob_Priority DEFAULT (100),
        LeaseOwner NVARCHAR(200) NULL,
        LeaseExpiresDate DATETIME NULL,
        HeartbeatDate DATETIME NULL,
        Attempts INT NOT NULL CONSTRAINT DF_DocumentAiJob_Attempts DEFAULT (0),
        ConfigurationVersion NVARCHAR(100) NOT NULL,
        IdempotencyKey NVARCHAR(200) NULL,
        LastErrorCode NVARCHAR(100) NULL,
        RequestedDate DATETIME NOT NULL,
        RequestedById INT NOT NULL,
        RequestedByName NVARCHAR(250) NOT NULL,
        StartedDate DATETIME NULL,
        CompletedDate DATETIME NULL,
        NextAttemptDate DATETIME NULL,
        RowVersion ROWVERSION NOT NULL,
        CONSTRAINT CK_DocumentAiJob_Attempts CHECK (Attempts >= 0)
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_DocumentAiJob_Status_Lease' AND object_id = OBJECT_ID('dbo.DocumentAiJob'))
    CREATE INDEX IX_DocumentAiJob_Status_Lease
        ON dbo.DocumentAiJob(Status, QueueName, Priority, NextAttemptDate, LeaseExpiresDate, Id);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_DocumentAiJob_Document_Requested' AND object_id = OBJECT_ID('dbo.DocumentAiJob'))
    CREATE INDEX IX_DocumentAiJob_Document_Requested
        ON dbo.DocumentAiJob(DocumentId, RequestedDate DESC, Id DESC);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_DocumentAiJob_Idempotency' AND object_id = OBJECT_ID('dbo.DocumentAiJob'))
    CREATE UNIQUE INDEX UX_DocumentAiJob_Idempotency
        ON dbo.DocumentAiJob(DocumentId, JobType, IdempotencyKey)
        WHERE IdempotencyKey IS NOT NULL;

IF OBJECT_ID('dbo.TR_DocumentVersion_ImmutableUpdate', 'TR') IS NULL
BEGIN
    EXEC('
        CREATE TRIGGER dbo.TR_DocumentVersion_ImmutableUpdate
        ON dbo.DocumentVersion
        AFTER UPDATE, DELETE
        AS
        BEGIN
            SET NOCOUNT ON;
            RAISERROR (''DocumentVersion rows are immutable. Create a replacement version instead.'', 16, 1);
            ROLLBACK TRANSACTION;
        END;
    ');
END;
