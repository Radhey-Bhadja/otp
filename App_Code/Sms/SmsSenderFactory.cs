using System;
using System.Configuration;

namespace OtpSmsModule.Sms
{
    public static class SmsSenderFactory
    {
        public static ISmsSender Create()
        {
            string mode = (ConfigurationManager.AppSettings["SmsMode"] ?? "Simulator").Trim();

            if (string.Equals(mode, "Textbee", StringComparison.OrdinalIgnoreCase))
                return new TextbeeSmsSender();

            return new SimulatorSmsSender();
        }
    }
}
