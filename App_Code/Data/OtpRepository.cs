using System;
using System.Data.SqlClient;
using System.Linq;
using OtpSmsModule.Models;

namespace OtpSmsModule.Data
{
    public class OtpRepository
    {
        public int CountRecentRequests(string phoneE164, string purpose, int windowMinutes)
        {
            if (!DatabaseHelper.ShouldUseSqlServer())
            {
                DateTime cutoff = DateTime.UtcNow.AddMinutes(-windowMinutes);
                return JsonStoreHelper.Read(data =>
                    data.OtpRequests.Count(r =>
                        r.PhoneE164 == phoneE164 &&
                        r.Purpose == purpose &&
                        r.CreatedAtUtc >= cutoff));
            }

            const string sql = @"
SELECT COUNT(1)
FROM dbo.OtpRequests
WHERE PhoneE164 = @PhoneE164
  AND Purpose = @Purpose
  AND CreatedAtUtc >= DATEADD(MINUTE, -@WindowMinutes, SYSUTCDATETIME())";

            using (SqlConnection conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@PhoneE164", phoneE164);
                cmd.Parameters.AddWithValue("@Purpose", purpose);
                cmd.Parameters.AddWithValue("@WindowMinutes", windowMinutes);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public DateTime? GetLatestRequestTimeUtc(string phoneE164, string purpose)
        {
            if (!DatabaseHelper.ShouldUseSqlServer())
            {
                return JsonStoreHelper.Read(data =>
                {
                    OtpRecord latest = data.OtpRequests
                        .Where(r => r.PhoneE164 == phoneE164 && r.Purpose == purpose)
                        .OrderByDescending(r => r.OtpId)
                        .FirstOrDefault();
                    return latest != null ? (DateTime?)latest.CreatedAtUtc : null;
                });
            }

            const string sql = @"
SELECT TOP 1 CreatedAtUtc
FROM dbo.OtpRequests
WHERE PhoneE164 = @PhoneE164
  AND Purpose = @Purpose
ORDER BY OtpId DESC";

            using (SqlConnection conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@PhoneE164", phoneE164);
                cmd.Parameters.AddWithValue("@Purpose", purpose);
                object result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    return null;
                return Convert.ToDateTime(result);
            }
        }

        public void InvalidateActiveOtps(string phoneE164, string purpose)
        {
            if (!DatabaseHelper.ShouldUseSqlServer())
            {
                JsonStoreHelper.Write(data =>
                {
                    foreach (OtpRecord r in data.OtpRequests.Where(x => x.PhoneE164 == phoneE164 && x.Purpose == purpose && !x.IsUsed))
                        r.IsUsed = true;
                });
                return;
            }

            const string sql = @"
UPDATE dbo.OtpRequests
SET IsUsed = 1
WHERE PhoneE164 = @PhoneE164
  AND Purpose = @Purpose
  AND IsUsed = 0";

            using (SqlConnection conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@PhoneE164", phoneE164);
                cmd.Parameters.AddWithValue("@Purpose", purpose);
                cmd.ExecuteNonQuery();
            }
        }

        public int CreateOtpRequest(
            string phoneE164,
            string purpose,
            string otpSalt,
            string otpHash,
            int maxAttempts,
            int expiryMinutes,
            string deliveryProvider)
        {
            if (!DatabaseHelper.ShouldUseSqlServer())
            {
                return JsonStoreHelper.Write(data =>
                {
                    DateTime now = DateTime.UtcNow;
                    int id = data.NextOtpId++;
                    data.OtpRequests.Add(new OtpRecord
                    {
                        OtpId = id,
                        PhoneE164 = phoneE164,
                        Purpose = purpose,
                        OtpSalt = otpSalt,
                        OtpHash = otpHash,
                        AttemptCount = 0,
                        MaxAttempts = maxAttempts,
                        IsUsed = false,
                        CreatedAtUtc = now,
                        ExpiresAtUtc = now.AddMinutes(expiryMinutes),
                        DeliveryProvider = deliveryProvider
                    });
                    return id;
                });
            }

            const string sql = @"
INSERT INTO dbo.OtpRequests
    (PhoneE164, Purpose, OtpSalt, OtpHash, AttemptCount, MaxAttempts, IsUsed, CreatedAtUtc, ExpiresAtUtc, DeliveryProvider)
OUTPUT INSERTED.OtpId
VALUES
    (@PhoneE164, @Purpose, @OtpSalt, @OtpHash, 0, @MaxAttempts, 0, SYSUTCDATETIME(), DATEADD(MINUTE, @ExpiryMinutes, SYSUTCDATETIME()), @DeliveryProvider)";

            using (SqlConnection conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@PhoneE164", phoneE164);
                cmd.Parameters.AddWithValue("@Purpose", purpose);
                cmd.Parameters.AddWithValue("@OtpSalt", otpSalt);
                cmd.Parameters.AddWithValue("@OtpHash", otpHash);
                cmd.Parameters.AddWithValue("@MaxAttempts", maxAttempts);
                cmd.Parameters.AddWithValue("@ExpiryMinutes", expiryMinutes);
                cmd.Parameters.AddWithValue("@DeliveryProvider", deliveryProvider);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public OtpRecord GetLatestActiveOtp(string phoneE164, string purpose)
        {
            if (!DatabaseHelper.ShouldUseSqlServer())
            {
                return JsonStoreHelper.Read(data =>
                    data.OtpRequests
                        .Where(r => r.PhoneE164 == phoneE164 && r.Purpose == purpose && !r.IsUsed)
                        .OrderByDescending(r => r.OtpId)
                        .FirstOrDefault());
            }

            const string sql = @"
SELECT TOP 1
    OtpId, PhoneE164, Purpose, OtpSalt, OtpHash, AttemptCount, MaxAttempts, IsUsed,
    CreatedAtUtc, ExpiresAtUtc, VerifiedAtUtc, DeliveryProvider
FROM dbo.OtpRequests
WHERE PhoneE164 = @PhoneE164
  AND Purpose = @Purpose
  AND IsUsed = 0
ORDER BY OtpId DESC";

            using (SqlConnection conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@PhoneE164", phoneE164);
                cmd.Parameters.AddWithValue("@Purpose", purpose);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new OtpRecord
                    {
                        OtpId = reader.GetInt32(0),
                        PhoneE164 = reader.GetString(1),
                        Purpose = reader.GetString(2),
                        OtpSalt = reader.GetString(3),
                        OtpHash = reader.GetString(4),
                        AttemptCount = reader.GetInt32(5),
                        MaxAttempts = reader.GetInt32(6),
                        IsUsed = reader.GetBoolean(7),
                        CreatedAtUtc = reader.GetDateTime(8),
                        ExpiresAtUtc = reader.GetDateTime(9),
                        VerifiedAtUtc = reader.IsDBNull(10) ? (DateTime?)null : reader.GetDateTime(10),
                        DeliveryProvider = reader.GetString(11)
                    };
                }
            }
        }

        public void IncrementAttempt(int otpId, bool lockIfMaxReached)
        {
            if (!DatabaseHelper.ShouldUseSqlServer())
            {
                JsonStoreHelper.Write(data =>
                {
                    OtpRecord record = data.OtpRequests.FirstOrDefault(r => r.OtpId == otpId);
                    if (record != null)
                    {
                        record.AttemptCount++;
                        if (lockIfMaxReached && record.AttemptCount >= record.MaxAttempts)
                            record.IsUsed = true;
                    }
                });
                return;
            }

            const string sql = @"
UPDATE dbo.OtpRequests
SET AttemptCount = AttemptCount + 1,
    IsUsed = CASE WHEN @LockIfMax = 1 AND AttemptCount + 1 >= MaxAttempts THEN 1 ELSE IsUsed END
WHERE OtpId = @OtpId";

            using (SqlConnection conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@OtpId", otpId);
                cmd.Parameters.AddWithValue("@LockIfMax", lockIfMaxReached ? 1 : 0);
                cmd.ExecuteNonQuery();
            }
        }

        public void MarkVerifiedAndUsed(int otpId)
        {
            if (!DatabaseHelper.ShouldUseSqlServer())
            {
                JsonStoreHelper.Write(data =>
                {
                    OtpRecord record = data.OtpRequests.FirstOrDefault(r => r.OtpId == otpId);
                    if (record != null)
                    {
                        record.IsUsed = true;
                        record.VerifiedAtUtc = DateTime.UtcNow;
                    }
                });
                return;
            }

            const string sql = @"
UPDATE dbo.OtpRequests
SET IsUsed = 1,
    VerifiedAtUtc = SYSUTCDATETIME()
WHERE OtpId = @OtpId";

            using (SqlConnection conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@OtpId", otpId);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteOtpById(int otpId)
        {
            if (!DatabaseHelper.ShouldUseSqlServer())
            {
                JsonStoreHelper.Write(data =>
                {
                    data.OtpRequests.RemoveAll(r => r.OtpId == otpId);
                });
                return;
            }

            const string sql = "DELETE FROM dbo.OtpRequests WHERE OtpId = @OtpId";
            using (SqlConnection conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@OtpId", otpId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
