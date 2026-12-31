CREATE TABLE dbo.SchemaVersions
(
    MigrationId varchar(128) NOT NULL CONSTRAINT PK_SchemaVersions PRIMARY KEY,
    ScriptChecksum char(64) NOT NULL,
    AppliedAt datetime2 NOT NULL CONSTRAINT DF_SchemaVersions_AppliedAt DEFAULT sysdatetime(),
    ApplicationVersion varchar(32) NOT NULL,
    Source varchar(16) NOT NULL,
    BaselineFingerprint char(64) NULL
);
