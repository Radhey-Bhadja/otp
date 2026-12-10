using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace OtpSmsModule.Sms
{
    /// <summary>
    /// Sends real SMS for free using your own Android phone + SIM via Textbee (https://textbee.dev).
    /// API endpoint: POST https://api.textbee.dev/api/v1/gateway/send-sms
    /// </summary>
    public class TextbeeSmsSender : ISmsSender
    {
        private const string EndpointUrl = "https://api.textbee.dev/api/v1/gateway/send-sms";
        private static readonly HttpClient SharedHttpClient;

        static TextbeeSmsSender()
        {
            // Required on .NET Framework 4.x so HTTPS calls to modern TLS 1.2+ endpoints succeed.
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            SharedHttpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(20)
            };
        }

        public string ProviderName
        {
            get { return "Textbee"; }
        }

        public SmsSendResult SendOtp(string phoneE164, string otpCode, string purpose, int expiryMinutes)
        {
            string apiKey = (ConfigurationManager.AppSettings["TextbeeApiKey"] ?? string.Empty).Trim();
            string deviceId = (ConfigurationManager.AppSettings["TextbeeDeviceId"] ?? string.Empty).Trim();
            string simSlotRaw = (ConfigurationManager.AppSettings["TextbeeSimSlotIndex"] ?? string.Empty).Trim();
            string appName = ConfigurationManager.AppSettings["AppName"] ?? "MyApp";

            if (string.IsNullOrEmpty(apiKey))
            {
                return new SmsSendResult
                {
                    Success = false,
                    ProviderName = ProviderName,
                    ErrorMessage = "TextbeeApiKey is empty in Web.config. Add your free key from textbee.dev or switch SmsMode to Simulator."
                };
            }

            string actionLabel = purpose == "ForgotPassword" ? "password reset" : "registration";
            string message = string.Format(
                "{0}: Your {1} OTP is {2}. It expires in {3} minutes. Never share this code with anyone.",
                appName, actionLabel, otpCode, expiryMinutes);

            var payload = new Dictionary<string, object>
            {
                { "recipients", new[] { phoneE164 } },
                { "message", message }
            };

            if (!string.IsNullOrEmpty(deviceId))
            {
                payload["deviceId"] = deviceId;
            }

            int simSlot;
            if (!string.IsNullOrEmpty(simSlotRaw) && int.TryParse(simSlotRaw, out simSlot))
            {
                payload["simSlotIndex"] = simSlot;
            }

            string jsonBody = new JavaScriptSerializer().Serialize(payload);

            try
            {
                // Run on thread pool to avoid AspNetSynchronizationContext deadlocks in Web Forms.
                return Task.Run(() => PostSmsAsync(apiKey, jsonBody)).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                return new SmsSendResult
                {
                    Success = false,
                    ProviderName = ProviderName,
                    ErrorMessage = "Unable to reach Textbee gateway: " + ex.Message
                };
            }
        }

        private async Task<SmsSendResult> PostSmsAsync(string apiKey, string jsonBody)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl))
            {
                request.Headers.Add("x-api-key", apiKey);
                request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await SharedHttpClient.SendAsync(request).ConfigureAwait(false))
                {
                    string responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (response.IsSuccessStatusCode)
                    {
                        return new SmsSendResult
                        {
                            Success = true,
                            ProviderName = ProviderName
                        };
                    }

                    return new SmsSendResult
                    {
                        Success = false,
                        ProviderName = ProviderName,
                        ErrorMessage = string.Format(
                            "Textbee gateway returned HTTP {0}: {1}",
                            (int)response.StatusCode,
                            string.IsNullOrWhiteSpace(responseText) ? response.ReasonPhrase : responseText)
                    };
                }
            }
        }
    }
}
