using System;

namespace OtpSmsModule.Models
{
    public static class OtpPurpose
    {
        public const string Registration = "Registration";
        public const string ForgotPassword = "ForgotPassword";
    }

    public class UserRecord
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string PhoneE164 { get; set; }
        public string PasswordHash { get; set; }
        public bool IsPhoneVerified { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? UpdatedAtUtc { get; set; }
    }

    public class OtpRecord
    {
        public int OtpId { get; set; }
        public string PhoneE164 { get; set; }
        public string Purpose { get; set; }
        public string OtpSalt { get; set; }
        public string OtpHash { get; set; }
        public int AttemptCount { get; set; }
        public int MaxAttempts { get; set; }
        public bool IsUsed { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
        public DateTime? VerifiedAtUtc { get; set; }
        public string DeliveryProvider { get; set; }
    }
}
