IF OBJECT_ID('dbo.DocumentProcessingBatch', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentProcessingBatch
    (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DocumentProcessingBatch PRIMARY KEY,
        BatchNumber NVARCHAR(50) NOT NULL,
        UploadDate DATETIME NOT NULL,
        UploadedById INT NOT NULL,
        UploadedByName NVARCHAR(250) NOT NULL,
        Source NVARCHAR(20) NOT NULL,
        Status NVARCHAR(30) NOT NULL,
        Progress INT NOT NULL,
        TotalFiles INT NOT NULL,
        ProcessedFiles INT NOT NULL,
        Successful INT NOT NULL,
        Failed INT NOT NULL,
        StartedAt DATETIME NULL,
        CompletedAt DATETIME NULL,
        ProcessingMilliseconds BIGINT NULL,
        DuplicateAction NVARCHAR(30) NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_DocumentProcessingBatch_BatchNumber' AND object_id = OBJECT_ID('dbo.DocumentProcessingBatch'))
    CREATE UNIQUE INDEX UX_DocumentProcessingBatch_BatchNumber ON dbo.DocumentProcessingBatch(BatchNumber);

IF OBJECT_ID('dbo.DocumentProcessingItem', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentProcessingItem
    (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DocumentProcessingItem PRIMARY KEY,
        BatchId BIGINT NOT NULL CONSTRAINT FK_DocumentProcessingItem_Batch FOREIGN KEY REFERENCES dbo.DocumentProcessingBatch(Id) ON DELETE CASCADE,
        FileName NVARCHAR(250) NOT NULL,
        FileSize BIGINT NOT NULL,
        FileHash NVARCHAR(64) NULL,
        Status NVARCHAR(30) NOT NULL,
        Identification NVARCHAR(20) NOT NULL,
        DocumentTrackingId NVARCHAR(50) NULL,
        BarcodeValue NVARCHAR(200) NULL,
        Confidence DECIMAL(5,2) NULL,
        PatientId BIGINT NULL,
        PatientName NVARCHAR(250) NULL,
        RegistrationNo NVARCHAR(120) NULL,
        AdmissionId BIGINT NULL,
        VisitNo NVARCHAR(120) NULL,
        CategoryId BIGINT NULL,
        Category NVARCHAR(250) NULL,
        ErrorMessage NVARCHAR(MAX) NULL,
        ProcessingMilliseconds BIGINT NULL,
        DocumentId BIGINT NULL,
        PhysicalStoragePath NVARCHAR(1000) NULL,
        OcrText NVARCHAR(MAX) NULL,
        SuggestedPatientId BIGINT NULL,
        SuggestedPatientName NVARCHAR(250) NULL,
        SuggestedUhid NVARCHAR(120) NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_DocumentProcessingItem_Batch_Status' AND object_id = OBJECT_ID('dbo.DocumentProcessingItem'))
    CREATE INDEX IX_DocumentProcessingItem_Batch_Status ON dbo.DocumentProcessingItem(BatchId, Status, Id);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_DocumentProcessingItem_FileHash' AND object_id = OBJECT_ID('dbo.DocumentProcessingItem'))
    CREATE INDEX IX_DocumentProcessingItem_FileHash ON dbo.DocumentProcessingItem(FileHash);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_DocumentProcessingItem_Tracking' AND object_id = OBJECT_ID('dbo.DocumentProcessingItem'))
    CREATE INDEX IX_DocumentProcessingItem_Tracking ON dbo.DocumentProcessingItem(DocumentTrackingId);

IF COL_LENGTH('dbo.DocumentProcessingItem', 'SourcePageStart') IS NULL
    ALTER TABLE dbo.DocumentProcessingItem ADD SourcePageStart INT NULL;
IF COL_LENGTH('dbo.DocumentProcessingItem', 'SourcePageEnd') IS NULL
    ALTER TABLE dbo.DocumentProcessingItem ADD SourcePageEnd INT NULL;
IF COL_LENGTH('dbo.DocumentProcessingItem', 'ProcessingLevel') IS NULL
    ALTER TABLE dbo.DocumentProcessingItem ADD ProcessingLevel NVARCHAR(20) NOT NULL CONSTRAINT DF_DocumentProcessingItem_ProcessingLevel DEFAULT 'Moderate';
IF COL_LENGTH('dbo.DocumentProcessingBatch', 'ProcessingLevel') IS NULL
    ALTER TABLE dbo.DocumentProcessingBatch ADD ProcessingLevel NVARCHAR(20) NOT NULL CONSTRAINT DF_DocumentProcessingBatch_ProcessingLevel DEFAULT 'Moderate';
IF COL_LENGTH('dbo.DocumentProcessingBatch', 'TotalPages') IS NULL
    ALTER TABLE dbo.DocumentProcessingBatch ADD TotalPages INT NOT NULL CONSTRAINT DF_DocumentProcessingBatch_TotalPages DEFAULT 0;
IF COL_LENGTH('dbo.DocumentProcessingBatch', 'ProcessedPages') IS NULL
    ALTER TABLE dbo.DocumentProcessingBatch ADD ProcessedPages INT NOT NULL CONSTRAINT DF_DocumentProcessingBatch_ProcessedPages DEFAULT 0;
IF COL_LENGTH('dbo.DocumentProcessingBatch', 'CurrentFileId') IS NULL
    ALTER TABLE dbo.DocumentProcessingBatch ADD CurrentFileId BIGINT NULL;
IF COL_LENGTH('dbo.DocumentProcessingBatch', 'CurrentFileName') IS NULL
    ALTER TABLE dbo.DocumentProcessingBatch ADD CurrentFileName NVARCHAR(250) NULL;
IF COL_LENGTH('dbo.DocumentProcessingBatch', 'CurrentPage') IS NULL
    ALTER TABLE dbo.DocumentProcessingBatch ADD CurrentPage INT NULL;
IF COL_LENGTH('dbo.DocumentProcessingBatch', 'CurrentStage') IS NULL
    ALTER TABLE dbo.DocumentProcessingBatch ADD CurrentStage NVARCHAR(120) NULL;
IF COL_LENGTH('dbo.DocumentProcessingBatch', 'EventSequence') IS NULL
    ALTER TABLE dbo.DocumentProcessingBatch ADD EventSequence BIGINT NOT NULL CONSTRAINT DF_DocumentProcessingBatch_EventSequence DEFAULT 0;

IF OBJECT_ID('dbo.DocumentSticker', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentSticker
    (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DocumentSticker PRIMARY KEY,
        DocumentTrackingId NVARCHAR(50) NOT NULL,
        PatientId BIGINT NOT NULL,
        PatientName NVARCHAR(250) NOT NULL,
        Uhid NVARCHAR(120) NOT NULL,
        RegistrationNo NVARCHAR(120) NOT NULL,
        AdmissionId BIGINT NOT NULL,
        VisitNo NVARCHAR(120) NOT NULL,
        CategoryId BIGINT NOT NULL,
        Category NVARCHAR(250) NOT NULL,
        Payload NVARCHAR(MAX) NOT NULL,
        GeneratedById INT NOT NULL,
        GeneratedByName NVARCHAR(250) NOT NULL,
        GeneratedDate DATETIME NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_DocumentSticker_TrackingId' AND object_id = OBJECT_ID('dbo.DocumentSticker'))
    CREATE UNIQUE INDEX UX_DocumentSticker_TrackingId ON dbo.DocumentSticker(DocumentTrackingId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_DocumentSticker_Patient_Visit_Category' AND object_id = OBJECT_ID('dbo.DocumentSticker'))
    CREATE INDEX IX_DocumentSticker_Patient_Visit_Category ON dbo.DocumentSticker(PatientId, AdmissionId, CategoryId);
