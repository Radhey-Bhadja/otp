using System;
using System.Data.SqlClient;
using System.Linq;
using OtpSmsModule.Models;

namespace OtpSmsModule.Data
{
    public class UserRepository
    {
        public bool PhoneExists(string phoneE164)
        {
            if (!DatabaseHelper.ShouldUseSqlServer())
            {
                return JsonStoreHelper.Read(data =>
                    data.Users.Any(u => string.Equals(u.PhoneE164, phoneE164, StringComparison.Ordinal)));
            }

            using (SqlConnection conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.Users WHERE PhoneE164 = @PhoneE164", conn))
            {
                cmd.Parameters.AddWithValue("@PhoneE164", phoneE164);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public UserRecord GetByPhone(string phoneE164)
        {
            if (!DatabaseHelper.ShouldUseSqlServer())
            {
                return JsonStoreHelper.Read(data =>
                    data.Users.FirstOrDefault(u => string.Equals(u.PhoneE164, phoneE164, StringComparison.Ordinal)));
            }

            const string sql = @"
SELECT TOP 1 UserId, FullName, PhoneE164, PasswordHash, IsPhoneVerified, CreatedAtUtc, UpdatedAtUtc
FROM dbo.Users
WHERE PhoneE164 = @PhoneE164";

            using (SqlConnection conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@PhoneE164", phoneE164);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new UserRecord
                    {
                        UserId = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        PhoneE164 = reader.GetString(2),
                        PasswordHash = reader.GetString(3),
                        IsPhoneVerified = reader.GetBoolean(4),
                        CreatedAtUtc = reader.GetDateTime(5),
                        UpdatedAtUtc = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6)
                    };
                }
            }
        }

        public int CreateVerifiedUser(string fullName, string phoneE164, string passwordHash)
        {
            if (!DatabaseHelper.ShouldUseSqlServer())
            {
                return JsonStoreHelper.Write(data =>
                {
                    int id = data.NextUserId++;
                    data.Users.Add(new UserRecord
                    {
                        UserId = id,
                        FullName = fullName.Trim(),
                        PhoneE164 = phoneE164,
                        PasswordHash = passwordHash,
                        IsPhoneVerified = true,
                        CreatedAtUtc = DateTime.UtcNow
                    });
                    return id;
                });
            }

            const string sql = @"
INSERT INTO dbo.Users (FullName, PhoneE164, PasswordHash, IsPhoneVerified, CreatedAtUtc)
OUTPUT INSERTED.UserId
VALUES (@FullName, @PhoneE164, @PasswordHash, 1, SYSUTCDATETIME())";

            using (SqlConnection conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@FullName", fullName.Trim());
                cmd.Parameters.AddWithValue("@PhoneE164", phoneE164);
                cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool UpdatePasswordByPhone(string phoneE164, string newPasswordHash)
        {
            if (!DatabaseHelper.ShouldUseSqlServer())
            {
                return JsonStoreHelper.Write(data =>
                {
                    UserRecord user = data.Users.FirstOrDefault(u =>
                        string.Equals(u.PhoneE164, phoneE164, StringComparison.Ordinal));
                    if (user == null)
                        return false;

                    user.PasswordHash = newPasswordHash;
                    user.UpdatedAtUtc = DateTime.UtcNow;
                    return true;
                });
            }

            const string sql = @"
UPDATE dbo.Users
SET PasswordHash = @PasswordHash,
    UpdatedAtUtc = SYSUTCDATETIME()
WHERE PhoneE164 = @PhoneE164";

            using (SqlConnection conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@PhoneE164", phoneE164);
                cmd.Parameters.AddWithValue("@PasswordHash", newPasswordHash);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
