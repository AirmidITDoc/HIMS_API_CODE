/*
    Cumulative upgrade for the Document Intelligence Phase 1 foundation.
    Safe to run repeatedly. Apply after DocumentManagement_20261230_DocumentIntelligenceFoundation.sql.
*/

IF COL_LENGTH('dbo.DocumentProcessingBatch', 'IdentificationMode') IS NULL
    ALTER TABLE dbo.DocumentProcessingBatch ADD IdentificationMode NVARCHAR(20) NOT NULL
        CONSTRAINT DF_DocumentProcessingBatch_IdentificationMode DEFAULT ('StickerOnly');
IF COL_LENGTH('dbo.DocumentProcessingBatch', 'AiProfile') IS NULL
    ALTER TABLE dbo.DocumentProcessingBatch ADD AiProfile NVARCHAR(100) NULL;
IF COL_LENGTH('dbo.DocumentProcessingBatch', 'LanguagesJson') IS NULL
    ALTER TABLE dbo.DocumentProcessingBatch ADD LanguagesJson NVARCHAR(500) NULL;

IF COL_LENGTH('dbo.DocumentProcessingItem', 'DetectionRotationAngle') IS NULL
    ALTER TABLE dbo.DocumentProcessingItem ADD DetectionRotationAngle INT NULL;
IF COL_LENGTH('dbo.DocumentProcessingItem', 'DetectionPreprocessingMethod') IS NULL
    ALTER TABLE dbo.DocumentProcessingItem ADD DetectionPreprocessingMethod NVARCHAR(100) NULL;
IF COL_LENGTH('dbo.DocumentProcessingItem', 'DetectionAttempts') IS NULL
    ALTER TABLE dbo.DocumentProcessingItem ADD DetectionAttempts INT NULL;

IF OBJECT_ID('dbo.DocumentAiJob', 'U') IS NOT NULL
BEGIN
    IF COL_LENGTH('dbo.DocumentAiJob', 'ProcessingItemId') IS NULL
        ALTER TABLE dbo.DocumentAiJob ADD ProcessingItemId BIGINT NULL;
    IF COL_LENGTH('dbo.DocumentAiJob', 'LastErrorMessage') IS NULL
        ALTER TABLE dbo.DocumentAiJob ADD LastErrorMessage NVARCHAR(2000) NULL;
    IF COL_LENGTH('dbo.DocumentAiJob', 'AiProfile') IS NULL
        ALTER TABLE dbo.DocumentAiJob ADD AiProfile NVARCHAR(100) NULL;
    IF COL_LENGTH('dbo.DocumentAiJob', 'LanguagesJson') IS NULL
        ALTER TABLE dbo.DocumentAiJob ADD LanguagesJson NVARCHAR(500) NULL;
    IF COL_LENGTH('dbo.DocumentAiJob', 'ModelName') IS NULL
        ALTER TABLE dbo.DocumentAiJob ADD ModelName NVARCHAR(200) NULL;
    IF COL_LENGTH('dbo.DocumentAiJob', 'EmbeddingModelName') IS NULL
        ALTER TABLE dbo.DocumentAiJob ADD EmbeddingModelName NVARCHAR(200) NULL;
    IF COL_LENGTH('dbo.DocumentAiJob', 'ReviewState') IS NULL
        ALTER TABLE dbo.DocumentAiJob ADD ReviewState NVARCHAR(30) NULL;
    IF COL_LENGTH('dbo.DocumentAiJob', 'ReviewedDate') IS NULL
        ALTER TABLE dbo.DocumentAiJob ADD ReviewedDate DATETIME NULL;
    IF COL_LENGTH('dbo.DocumentAiJob', 'ReviewedById') IS NULL
        ALTER TABLE dbo.DocumentAiJob ADD ReviewedById INT NULL;
    IF COL_LENGTH('dbo.DocumentAiJob', 'ReviewedByName') IS NULL
        ALTER TABLE dbo.DocumentAiJob ADD ReviewedByName NVARCHAR(250) NULL;

    -- Phase 1 made DocumentId mandatory. Allow staged processing items that have not
    -- yet become DocumentFiles while retaining the existing document FK.
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.DocumentAiJob')
        AND name = 'DocumentId' AND is_nullable = 0)
        ALTER TABLE dbo.DocumentAiJob ALTER COLUMN DocumentId BIGINT NULL;

    -- SQL Server can resolve constraint/index column references before the conditional
    -- ALTER ADD above executes. Deferred DDL makes this batch safe on a first run and rerun.
    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_DocumentAiJob_ProcessingItem')
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.DocumentAiJob ADD CONSTRAINT FK_DocumentAiJob_ProcessingItem
                FOREIGN KEY (ProcessingItemId) REFERENCES dbo.DocumentProcessingItem(Id);';
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints
        WHERE name = 'CK_DocumentAiJob_Subject' AND parent_object_id = OBJECT_ID('dbo.DocumentAiJob'))
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.DocumentAiJob ADD CONSTRAINT CK_DocumentAiJob_Subject
                CHECK (DocumentId IS NOT NULL OR ProcessingItemId IS NOT NULL);';
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_DocumentAiJob_ProcessingItem'
        AND object_id = OBJECT_ID('dbo.DocumentAiJob'))
        EXEC sys.sp_executesql N'
            CREATE UNIQUE INDEX UX_DocumentAiJob_ProcessingItem
                ON dbo.DocumentAiJob(ProcessingItemId)
                WHERE ProcessingItemId IS NOT NULL;';
END;

IF OBJECT_ID('dbo.DocumentAiPageResult', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentAiPageResult
    (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DocumentAiPageResult PRIMARY KEY,
        JobId BIGINT NOT NULL CONSTRAINT FK_DocumentAiPageResult_Job
            FOREIGN KEY REFERENCES dbo.DocumentAiJob(Id),
        PageNumber INT NOT NULL,
        OcrText NVARCHAR(MAX) NULL,
        EvidenceJson NVARCHAR(MAX) NULL,
        ExtractionJson NVARCHAR(MAX) NULL,
        QualityJson NVARCHAR(MAX) NULL,
        Confidence DECIMAL(5,2) NOT NULL,
        ModelName NVARCHAR(200) NOT NULL,
        ConfigurationVersion NVARCHAR(100) NOT NULL,
        CreatedDate DATETIME NOT NULL,
        CONSTRAINT CK_DocumentAiPageResult_Page CHECK (PageNumber > 0),
        CONSTRAINT CK_DocumentAiPageResult_Confidence CHECK (Confidence BETWEEN 0 AND 100)
    );
END;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_DocumentAiPageResult_Job_Page'
    AND object_id = OBJECT_ID('dbo.DocumentAiPageResult'))
    CREATE UNIQUE INDEX UX_DocumentAiPageResult_Job_Page
        ON dbo.DocumentAiPageResult(JobId, PageNumber);

IF OBJECT_ID('dbo.DocumentAiCandidate', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentAiCandidate
    (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DocumentAiCandidate PRIMARY KEY,
        JobId BIGINT NOT NULL CONSTRAINT FK_DocumentAiCandidate_Job
            FOREIGN KEY REFERENCES dbo.DocumentAiJob(Id),
        Rank INT NOT NULL,
        PatientId BIGINT NULL,
        AdmissionId BIGINT NULL,
        PatientName NVARCHAR(250) NULL,
        RegistrationNo NVARCHAR(120) NULL,
        Score DECIMAL(7,2) NOT NULL,
        EvidenceJson NVARCHAR(MAX) NOT NULL,
        Status NVARCHAR(30) NOT NULL CONSTRAINT DF_DocumentAiCandidate_Status DEFAULT ('Suggested'),
        CreatedDate DATETIME NOT NULL,
        CONSTRAINT CK_DocumentAiCandidate_Rank CHECK (Rank > 0),
        CONSTRAINT CK_DocumentAiCandidate_Score CHECK (Score BETWEEN 0 AND 1000)
    );
END;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_DocumentAiCandidate_Job_Rank'
    AND object_id = OBJECT_ID('dbo.DocumentAiCandidate'))
    CREATE UNIQUE INDEX UX_DocumentAiCandidate_Job_Rank ON dbo.DocumentAiCandidate(JobId, Rank);

IF OBJECT_ID('dbo.DocumentAiChunk', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentAiChunk
    (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DocumentAiChunk PRIMARY KEY,
        JobId BIGINT NOT NULL CONSTRAINT FK_DocumentAiChunk_Job
            FOREIGN KEY REFERENCES dbo.DocumentAiJob(Id),
        DocumentId BIGINT NULL,
        PageNumber INT NOT NULL,
        ChunkIndex INT NOT NULL,
        Text NVARCHAR(MAX) NOT NULL,
        EmbeddingJson NVARCHAR(MAX) NOT NULL,
        EmbeddingDimensions INT NOT NULL,
        EmbeddingModel NVARCHAR(200) NOT NULL,
        Citation NVARCHAR(250) NOT NULL,
        CreatedDate DATETIME NOT NULL,
        CONSTRAINT CK_DocumentAiChunk_Page CHECK (PageNumber > 0),
        CONSTRAINT CK_DocumentAiChunk_Dimensions CHECK (EmbeddingDimensions > 0)
    );
END;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_DocumentAiChunk_Job_Page_Index'
    AND object_id = OBJECT_ID('dbo.DocumentAiChunk'))
    CREATE UNIQUE INDEX UX_DocumentAiChunk_Job_Page_Index
        ON dbo.DocumentAiChunk(JobId, PageNumber, ChunkIndex);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_DocumentAiChunk_Document'
    AND object_id = OBJECT_ID('dbo.DocumentAiChunk'))
    CREATE INDEX IX_DocumentAiChunk_Document ON dbo.DocumentAiChunk(DocumentId, Id);

IF OBJECT_ID('dbo.DocumentAiWorkerHeartbeat', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentAiWorkerHeartbeat
    (
        WorkerId NVARCHAR(200) NOT NULL CONSTRAINT PK_DocumentAiWorkerHeartbeat PRIMARY KEY,
        HeartbeatDate DATETIME NOT NULL,
        Status NVARCHAR(30) NOT NULL,
        OllamaReachable BIT NOT NULL,
        CapabilitiesJson NVARCHAR(MAX) NULL,
        ConfigurationVersion NVARCHAR(100) NOT NULL
    );
END;
