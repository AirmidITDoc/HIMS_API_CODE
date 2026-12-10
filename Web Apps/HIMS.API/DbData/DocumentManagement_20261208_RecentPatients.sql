-- Deploy explicitly through the normal database change process; never run at API startup.
IF OBJECT_ID('dbo.DocumentRecentPatients', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DocumentRecentPatients
    (
        UserId INT NOT NULL,
        PatientId BIGINT NOT NULL,
        SelectedAt DATETIME2 NOT NULL,
        CONSTRAINT PK_DocumentRecentPatients PRIMARY KEY (UserId, PatientId)
    );
    CREATE INDEX IX_DocumentRecentPatients_User_Recent
        ON dbo.DocumentRecentPatients (UserId, SelectedAt DESC, PatientId DESC);
END;
