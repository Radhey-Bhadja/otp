using System;
using System.Configuration;
using OtpSmsModule.Data;
using OtpSmsModule.Models;
using OtpSmsModule.Security;
using OtpSmsModule.Sms;

namespace OtpSmsModule.Services
{
    public class OtpSendOutcome
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int CooldownRemainingSeconds { get; set; }
        public string DevPreviewOtp { get; set; }
        public string ProviderName { get; set; }
    }

    public class OtpVerifyOutcome
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// Coordinates OTP generation, rate limiting, SMS dispatch, and verification.
    /// </summary>
    public class OtpService
    {
        private readonly OtpRepository _otpRepo = new OtpRepository();

        public int ExpiryMinutes
        {
            get { return ReadIntSetting("OtpExpiryMinutes", 5); }
        }

        public int ResendCooldownSeconds
        {
            get { return ReadIntSetting("OtpResendCooldownSeconds", 60); }
        }

        public int MaxVerifyAttempts
        {
            get { return ReadIntSetting("OtpMaxVerifyAttempts", 5); }
        }

        public int MaxRequestsPerHour
        {
            get { return ReadIntSetting("OtpMaxRequestsPerHour", 5); }
        }

        public OtpSendOutcome SendOtp(string phoneE164, string purpose)
        {
            DateTime? lastSentUtc = _otpRepo.GetLatestRequestTimeUtc(phoneE164, purpose);
            if (lastSentUtc.HasValue)
            {
                double elapsed = (DateTime.UtcNow - lastSentUtc.Value).TotalSeconds;
                if (elapsed < ResendCooldownSeconds)
                {
                    int remaining = Math.Max(1, (int)Math.Ceiling(ResendCooldownSeconds - elapsed));
                    return new OtpSendOutcome
                    {
                        Success = false,
                        CooldownRemainingSeconds = remaining,
                        Message = string.Format("Please wait {0} seconds before requesting another OTP.", remaining)
                    };
                }
            }

            int requestsInHour = _otpRepo.CountRecentRequests(phoneE164, purpose, 60);
            if (requestsInHour >= MaxRequestsPerHour)
            {
                return new OtpSendOutcome
                {
                    Success = false,
                    Message = "Too many OTP requests for this number. Please try again after 1 hour."
                };
            }

            string otpCode = CryptoHelper.GenerateNumericOtp(6);
            string saltHex = CryptoHelper.GenerateRandomSaltHex(16);
            string otpHash = CryptoHelper.HashOtp(otpCode, saltHex);

            ISmsSender smsSender = SmsSenderFactory.Create();

            // Invalidate older unused OTPs before storing the new one
            _otpRepo.InvalidateActiveOtps(phoneE164, purpose);

            int otpId = _otpRepo.CreateOtpRequest(
                phoneE164,
                purpose,
                saltHex,
                otpHash,
                MaxVerifyAttempts,
                ExpiryMinutes,
                smsSender.ProviderName);

            SmsSendResult smsResult = smsSender.SendOtp(phoneE164, otpCode, purpose, ExpiryMinutes);
            if (!smsResult.Success)
            {
                // Roll back the failed OTP record so user isn't penalized by cooldown/rate limits
                _otpRepo.DeleteOtpById(otpId);
                return new OtpSendOutcome
                {
                    Success = false,
                    ProviderName = smsResult.ProviderName,
                    Message = smsResult.ErrorMessage ?? "Failed to send SMS OTP."
                };
            }

            return new OtpSendOutcome
            {
                Success = true,
                CooldownRemainingSeconds = ResendCooldownSeconds,
                ProviderName = smsResult.ProviderName,
                DevPreviewOtp = smsResult.DevPreviewOtp,
                Message = string.Format("A 6-digit OTP has been sent via {0}. It expires in {1} minutes.",
                    smsResult.ProviderName, ExpiryMinutes)
            };
        }

        public OtpVerifyOutcome VerifyOtp(string phoneE164, string purpose, string submittedOtp)
        {
            string cleanOtp = (submittedOtp ?? string.Empty).Trim();
            if (cleanOtp.Length != 6)
            {
                return new OtpVerifyOutcome
                {
                    Success = false,
                    Message = "Please enter the 6-digit OTP code."
                };
            }

            OtpRecord record = _otpRepo.GetLatestActiveOtp(phoneE164, purpose);
            if (record == null)
            {
                return new OtpVerifyOutcome
                {
                    Success = false,
                    Message = "No active OTP found. Please request a new OTP."
                };
            }

            if (DateTime.UtcNow > record.ExpiresAtUtc)
            {
                _otpRepo.InvalidateActiveOtps(phoneE164, purpose);
                return new OtpVerifyOutcome
                {
                    Success = false,
                    Message = "This OTP has expired. Please request a new OTP."
                };
            }

            if (record.AttemptCount >= record.MaxAttempts)
            {
                _otpRepo.InvalidateActiveOtps(phoneE164, purpose);
                return new OtpVerifyOutcome
                {
                    Success = false,
                    Message = "Maximum verification attempts exceeded. Please request a new OTP."
                };
            }

            bool isValid = CryptoHelper.VerifyOtpHash(cleanOtp, record.OtpSalt, record.OtpHash);
            if (!isValid)
            {
                _otpRepo.IncrementAttempt(record.OtpId, lockIfMaxReached: true);
                int attemptsLeft = Math.Max(0, record.MaxAttempts - (record.AttemptCount + 1));

                return new OtpVerifyOutcome
                {
                    Success = false,
                    Message = attemptsLeft > 0
                        ? string.Format("Invalid OTP. {0} attempt(s) remaining.", attemptsLeft)
                        : "Invalid OTP. Maximum attempts reached; please request a new OTP."
                };
            }

            _otpRepo.MarkVerifiedAndUsed(record.OtpId);
            return new OtpVerifyOutcome
            {
                Success = true,
                Message = "OTP verified successfully."
            };
        }

        private static int ReadIntSetting(string key, int fallback)
        {
            int parsed;
            return int.TryParse(ConfigurationManager.AppSettings[key], out parsed) && parsed > 0
                ? parsed
                : fallback;
        }
    }
}
