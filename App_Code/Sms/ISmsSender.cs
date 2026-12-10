namespace OtpSmsModule.Sms
{
    public class SmsSendResult
    {
        public bool Success { get; set; }
        public string ProviderName { get; set; }
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Populated only in Simulator mode when ShowDevOtpOnScreen is enabled.
        /// Never populated by live SMS providers.
        /// </summary>
        public string DevPreviewOtp { get; set; }
    }

    public interface ISmsSender
    {
        string ProviderName { get; }
        SmsSendResult SendOtp(string phoneE164, string otpCode, string purpose, int expiryMinutes);
    }
}
