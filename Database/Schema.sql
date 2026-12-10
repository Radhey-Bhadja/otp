-- ============================================================================
-- ASP.NET Web Forms SMS OTP Module - SQL Server / LocalDB Schema
-- Note: The application also runs EnsureSchemaCreated() automatically on startup
-- if the database/tables do not exist yet.
-- ============================================================================

IF DB_ID(N'OtpAuthDb') IS NULL
BEGIN
    CREATE DATABASE [OtpAuthDb];
END
GO

USE [OtpAuthDb];
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        FullName         NVARCHAR(100)     NOT NULL,
        PhoneE164        VARCHAR(20)       NOT NULL,
        PasswordHash     VARCHAR(256)      NOT NULL,
        IsPhoneVerified  BIT               NOT NULL CONSTRAINT DF_Users_IsPhoneVerified DEFAULT (1),
        CreatedAtUtc     DATETIME2(0)      NOT NULL CONSTRAINT DF_Users_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
        UpdatedAtUtc     DATETIME2(0)      NULL
    );

    CREATE UNIQUE INDEX UX_Users_PhoneE164 ON dbo.Users(PhoneE164);
END
GO

IF OBJECT_ID(N'dbo.OtpRequests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OtpRequests
    (
        OtpId            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PhoneE164        VARCHAR(20)       NOT NULL,
        Purpose          VARCHAR(30)       NOT NULL, -- 'Registration' or 'ForgotPassword'
        OtpSalt          VARCHAR(64)       NOT NULL,
        OtpHash          VARCHAR(128)      NOT NULL,
        AttemptCount     INT               NOT NULL CONSTRAINT DF_OtpRequests_AttemptCount DEFAULT (0),
        MaxAttempts      INT               NOT NULL CONSTRAINT DF_OtpRequests_MaxAttempts DEFAULT (5),
        IsUsed           BIT               NOT NULL CONSTRAINT DF_OtpRequests_IsUsed DEFAULT (0),
        CreatedAtUtc     DATETIME2(0)      NOT NULL CONSTRAINT DF_OtpRequests_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
        ExpiresAtUtc     DATETIME2(0)      NOT NULL,
        VerifiedAtUtc    DATETIME2(0)      NULL,
        DeliveryProvider VARCHAR(30)       NOT NULL CONSTRAINT DF_OtpRequests_DeliveryProvider DEFAULT ('Simulator')
    );

    CREATE INDEX IX_OtpRequests_Phone_Purpose_Created
        ON dbo.OtpRequests(PhoneE164, Purpose, CreatedAtUtc DESC);
END
GO
