SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'dbo.Patient_Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Patient_Users
    (
        PatientUserId bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_Patient_Users PRIMARY KEY,
        PatientRegId bigint NULL,
        LabPatientId bigint NULL,
        UnitId int NOT NULL CONSTRAINT DF_Patient_Users_UnitId DEFAULT (1),
        PrefixId bigint NULL,
        FirstName nvarchar(100) NOT NULL,
        MiddleName nvarchar(50) NULL,
        LastName nvarchar(50) NOT NULL,
        GenderId bigint NULL,
        DateofBirth date NOT NULL,
        AgeY bigint NULL,
        AgeM bigint NULL,
        AgeD bigint NULL,
        MobileNo nvarchar(15) NOT NULL,
        Address nvarchar(250) NULL,
        OtpDetailsJson nvarchar(max) NULL,
        AuthorisedToken nvarchar(max) NULL,
        TokenExpiresAtUtc datetime2(7) NULL,
        LastLoginAtUtc datetime2(7) NULL,
        IsActive bit NOT NULL CONSTRAINT DF_Patient_Users_IsActive DEFAULT (1),
        CreatedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_Patient_Users_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
        ModifiedAtUtc datetime2(7) NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.T_LabPatientRegistration', N'U') IS NOT NULL
BEGIN
    ;WITH ExistingLabPatients AS
    (
        SELECT
            LabPatientId,
            UnitId,
            PrefixId,
            FirstName,
            MiddleName,
            LastName,
            GenderId,
            CAST(DateofBirth AS date) AS DateofBirth,
            TRY_CONVERT(bigint, AgeYear) AS AgeY,
            TRY_CONVERT(bigint, AgeMonth) AS AgeM,
            TRY_CONVERT(bigint, AgeDay) AS AgeD,
            MobileNo,
            Address,
            ROW_NUMBER() OVER
            (
                PARTITION BY MobileNo
                ORDER BY LabPatientId DESC
            ) AS RowNumber
        FROM dbo.T_LabPatientRegistration
        WHERE NULLIF(LTRIM(RTRIM(MobileNo)), N'') IS NOT NULL
          AND DateofBirth IS NOT NULL
    )
    INSERT INTO dbo.Patient_Users
    (
        LabPatientId, UnitId, PrefixId, FirstName, MiddleName, LastName,
        GenderId, DateofBirth, AgeY, AgeM, AgeD, MobileNo, Address
    )
    SELECT
        ep.LabPatientId,
        ISNULL(ep.UnitId, 1),
        ep.PrefixId,
        ISNULL(ep.FirstName, N''),
        ep.MiddleName,
        ISNULL(ep.LastName, N''),
        ep.GenderId,
        ep.DateofBirth,
        ep.AgeY,
        ep.AgeM,
        ep.AgeD,
        ep.MobileNo,
        ep.Address
    FROM ExistingLabPatients ep
    WHERE ep.RowNumber = 1
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.Patient_Users pu
          WHERE pu.MobileNo = ep.MobileNo
      );
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'UX_Patient_Users_MobileNo'
      AND object_id = OBJECT_ID(N'dbo.Patient_Users')
)
BEGIN
    CREATE UNIQUE INDEX UX_Patient_Users_MobileNo
        ON dbo.Patient_Users (MobileNo);
END;
GO

IF OBJECT_ID(N'dbo.T_HomeCollectionPatientRegistartion', N'U') IS NOT NULL
BEGIN
    ;WITH ExistingPatients AS
    (
        SELECT
            PatientRegId,
            PrefixId,
            FirstName,
            MiddleName,
            LastName,
            GenderId,
            CAST(DateofBirth AS date) AS DateofBirth,
            AgeY,
            AgeM,
            AgeD,
            MobileNo,
            Address,
            ROW_NUMBER() OVER
            (
                PARTITION BY MobileNo
                ORDER BY PatientRegId DESC
            ) AS RowNumber
        FROM dbo.T_HomeCollectionPatientRegistartion
        WHERE NULLIF(LTRIM(RTRIM(MobileNo)), N'') IS NOT NULL
          AND DateofBirth IS NOT NULL
    )
    INSERT INTO dbo.Patient_Users
    (
        PatientRegId, UnitId, PrefixId, FirstName, MiddleName, LastName,
        GenderId, DateofBirth, AgeY, AgeM, AgeD, MobileNo, Address
    )
    SELECT
        ep.PatientRegId,
        1,
        ep.PrefixId,
        ISNULL(ep.FirstName, N''),
        ep.MiddleName,
        ISNULL(ep.LastName, N''),
        ep.GenderId,
        ep.DateofBirth,
        ep.AgeY,
        ep.AgeM,
        ep.AgeD,
        ep.MobileNo,
        ep.Address
    FROM ExistingPatients ep
    WHERE ep.RowNumber = 1
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.Patient_Users pu
          WHERE pu.MobileNo = ep.MobileNo
      );
END;
GO
