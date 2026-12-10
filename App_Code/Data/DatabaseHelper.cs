using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace OtpSmsModule.Data
{
    public static class DatabaseHelper
    {
        private static readonly object SchemaLock = new object();
        private static volatile bool _schemaVerified;
        private static volatile bool _sqlProbeFailed;
        private static string _lastSqlError = string.Empty;

        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["OtpDbConnection"];
                if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                    throw new ConfigurationErrorsException("Missing 'OtpDbConnection' in Web.config.");
                return settings.ConnectionString;
            }
        }

        public static string StorageModeSetting
        {
            get { return (ConfigurationManager.AppSettings["StorageMode"] ?? "Auto").Trim(); }
        }

        public static string LastSqlError
        {
            get { return _lastSqlError; }
        }

        public static string ActiveStorageLabel
        {
            get { return ShouldUseSqlServer() ? "SQL Server / LocalDB" : "Local JSON Store (App_Data)"; }
        }

        public static bool ShouldUseSqlServer()
        {
            string mode = StorageModeSetting;
            if (string.Equals(mode, "JsonFile", StringComparison.OrdinalIgnoreCase))
                return false;

            if (string.Equals(mode, "SqlServer", StringComparison.OrdinalIgnoreCase))
                return true;

            // Auto mode: probe SQL Server once; if unreachable, smoothly use JSON file store
            if (_schemaVerified)
                return true;
            if (_sqlProbeFailed)
                return false;

            try
            {
                EnsureSchemaCreated();
                return true;
            }
            catch (Exception ex)
            {
                _sqlProbeFailed = true;
                _lastSqlError = ex.Message;
                return false;
            }
        }

        public static void ResetSqlProbe()
        {
            lock (SchemaLock)
            {
                _schemaVerified = false;
                _sqlProbeFailed = false;
                _lastSqlError = string.Empty;
            }
        }

        public static SqlConnection OpenConnection()
        {
            EnsureSchemaCreated();
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public static void EnsureSchemaCreated()
        {
            if (_schemaVerified)
                return;

            lock (SchemaLock)
            {
                if (_schemaVerified)
                    return;

                var builder = new SqlConnectionStringBuilder(ConnectionString);
                if (builder.ConnectTimeout > 5 || builder.ConnectTimeout <= 0)
                    builder.ConnectTimeout = 5;

                string targetDb = builder.InitialCatalog;

                if (!string.IsNullOrWhiteSpace(targetDb) && Regex.IsMatch(targetDb, @"^[A-Za-z0-9_]+$"))
                {
                    var masterBuilder = new SqlConnectionStringBuilder(builder.ConnectionString)
                    {
                        InitialCatalog = "master"
                    };

                    using (var masterConn = new SqlConnection(masterBuilder.ConnectionString))
                    {
                        masterConn.Open();
                        string createDbSql = @"
IF DB_ID(@dbName) IS NULL
BEGIN
    EXEC('CREATE DATABASE [' + @dbName + ']');
END";
                        using (var cmd = new SqlCommand(createDbSql, masterConn))
                        {
                            cmd.Parameters.AddWithValue("@dbName", targetDb);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                using (var dbConn = new SqlConnection(builder.ConnectionString))
                {
                    dbConn.Open();
                    string createTablesSql = @"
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

IF OBJECT_ID(N'dbo.OtpRequests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OtpRequests
    (
        OtpId            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PhoneE164        VARCHAR(20)       NOT NULL,
        Purpose          VARCHAR(30)       NOT NULL,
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
END";
                    using (var cmd = new SqlCommand(createTablesSql, dbConn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                _schemaVerified = true;
                _sqlProbeFailed = false;
                _lastSqlError = string.Empty;
            }
        }
    }
}
