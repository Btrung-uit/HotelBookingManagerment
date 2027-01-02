ALTER TABLE dbo.Users ADD
    AuthVersion int NOT NULL CONSTRAINT DF_Users_AuthVersion DEFAULT (0),
    UpdatedAt datetime2 NULL;
GO

ALTER TABLE dbo.Users WITH CHECK ADD CONSTRAINT CK_Users_AuthVersion CHECK (AuthVersion >= 0);
