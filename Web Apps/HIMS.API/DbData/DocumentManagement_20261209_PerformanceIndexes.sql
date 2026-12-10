/*
    Performance-only, idempotent indexes for concurrent Document Management use.
    Deploy through the normal schema change process after reviewing index storage
    and maintenance impact on the target database.
*/

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_DocumentFiles_Admission_Category_Deleted_Date'
      AND object_id = OBJECT_ID('dbo.DocumentFiles')
)
CREATE INDEX IX_DocumentFiles_Admission_Category_Deleted_Date
    ON dbo.DocumentFiles (AdmissionId, DocCatId, IsDeleted, CreatedDate DESC, Id DESC)
    INCLUDE (OrgFileName, SavedFileName, FileTags, FileKind, FileSize);

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_DocumentFiles_Category_Deleted_Admission_Date'
      AND object_id = OBJECT_ID('dbo.DocumentFiles')
)
CREATE INDEX IX_DocumentFiles_Category_Deleted_Admission_Date
    ON dbo.DocumentFiles (DocCatId, IsDeleted, AdmissionId, CreatedDate DESC, Id DESC);

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_DocumentFiles_Deleted_Created'
      AND object_id = OBJECT_ID('dbo.DocumentFiles')
)
CREATE INDEX IX_DocumentFiles_Deleted_Created
    ON dbo.DocumentFiles (IsDeleted, CreatedDate DESC, Id DESC);

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_DocumentCategories_Parent_Active_Deleted_Sort'
      AND object_id = OBJECT_ID('dbo.DocumentCategories')
)
CREATE INDEX IX_DocumentCategories_Parent_Active_Deleted_Sort
    ON dbo.DocumentCategories (ParentId, IsActive, IsDeleted, SortOrder, DocCategory)
    INCLUDE (Icon);

IF OBJECT_ID('dbo.Registration', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Registration', 'RegNo') IS NOT NULL
   AND NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Registrations_RegNo'
      AND object_id = OBJECT_ID('dbo.Registration')
)
CREATE INDEX IX_Registrations_RegNo
    ON dbo.Registration (RegNo)
    INCLUDE (RegId, FirstName, MiddleName, LastName, MobileNo);

IF OBJECT_ID('dbo.Registration', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Registration', 'MobileNo') IS NOT NULL
   AND NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Registrations_MobileNo'
      AND object_id = OBJECT_ID('dbo.Registration')
)
CREATE INDEX IX_Registrations_MobileNo
    ON dbo.Registration (MobileNo)
    INCLUDE (RegId, RegNo, FirstName, MiddleName, LastName);

IF OBJECT_ID('dbo.Admission', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Admission', 'RegId') IS NOT NULL
   AND NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Admissions_RegId_AdmissionDate'
      AND object_id = OBJECT_ID('dbo.Admission')
)
CREATE INDEX IX_Admissions_RegId_AdmissionDate
    ON dbo.Admission (RegId, AdmissionDate DESC, AdmissionId DESC)
    INCLUDE (Ipdno, Ipnumber, PatientTypeId);
