using System;
using System.Configuration;
using System.IO;
using System.Web.Hosting;

namespace OtpSmsModule.Sms
{
    /// <summary>
    /// Free local/offline SMS simulator for development and testing without any SIM or API setup.
    /// Logs every OTP message to App_Data/DevSmsLog.txt and optionally returns the OTP for UI preview.
    /// </summary>
    public class SimulatorSmsSender : ISmsSender
    {
        private static readonly object FileLock = new object();

        public string ProviderName
        {
            get { return "Simulator"; }
        }

        public SmsSendResult SendOtp(string phoneE164, string otpCode, string purpose, int expiryMinutes)
        {
            string appName = ConfigurationManager.AppSettings["AppName"] ?? "MyApp";
            string message = string.Format(
                "{0}: Your {1} OTP is {2}. Valid for {3} minutes. Do not share this code.",
                appName, purpose, otpCode, expiryMinutes);

            try
            {
                string appDataDir = HostingEnvironment.MapPath("~/App_Data");
                if (!string.IsNullOrEmpty(appDataDir))
                {
                    if (!Directory.Exists(appDataDir))
                        Directory.CreateDirectory(appDataDir);

                    string logPath = Path.Combine(appDataDir, "DevSmsLog.txt");
                    string entry = string.Format(
                        "[{0:yyyy-MM-dd HH:mm:ss} UTC] TO: {1} | PURPOSE: {2} | MSG: {3}{4}",
                        DateTime.UtcNow, phoneE164, purpose, message, Environment.NewLine);

                    lock (FileLock)
                    {
                        File.AppendAllText(logPath, entry);
                    }
                }
            }
            catch
            {
                // Ignore file log errors so dev flow keeps working even under restricted permissions.
            }

            bool showOnScreen = string.Equals(
                ConfigurationManager.AppSettings["ShowDevOtpOnScreen"],
                "true",
                StringComparison.OrdinalIgnoreCase);

            return new SmsSendResult
            {
                Success = true,
                ProviderName = ProviderName,
                DevPreviewOtp = showOnScreen ? otpCode : null
            };
        }
    }
}
