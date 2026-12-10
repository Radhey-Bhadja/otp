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
    /// Supports both /api/v1/gateway/send-sms and /api/v1/gateway/devices/{deviceId}/send-sms.
    /// </summary>
    public class TextbeeSmsSender : ISmsSender
    {
        private const string DefaultEndpointUrl = "https://api.textbee.dev/api/v1/gateway/send-sms";
        private static readonly HttpClient SharedHttpClient;

        static TextbeeSmsSender()
        {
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
            string appName = ConfigurationManager.AppSettings["AppName"] ?? "PulseAuth";

            string actionLabel = purpose == "ForgotPassword" ? "password reset" : "registration";
            string message = string.Format(
                "{0}: Your {1} OTP is {2}. It expires in {3} minutes. Never share this code with anyone.",
                appName, actionLabel, otpCode, expiryMinutes);

            return SendRawMessage(phoneE164, message, apiKey, deviceId, simSlotRaw);
        }

        public SmsSendResult SendRawMessage(string phoneE164, string message, string apiKey, string deviceId, string simSlotRaw)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return new SmsSendResult
                {
                    Success = false,
                    ProviderName = ProviderName,
                    ErrorMessage = "TextbeeApiKey is empty. Configure it on the SMS Setup page (or Web.config), or switch SmsMode to Simulator."
                };
            }

            string cleanDeviceId = (deviceId ?? string.Empty).Trim();
            string endpoint = string.IsNullOrEmpty(cleanDeviceId)
                ? DefaultEndpointUrl
                : string.Format("https://api.textbee.dev/api/v1/gateway/devices/{0}/send-sms", Uri.EscapeDataString(cleanDeviceId));

            var payload = new Dictionary<string, object>
            {
                { "recipients", new[] { phoneE164 } },
                { "message", message }
            };

            if (!string.IsNullOrEmpty(cleanDeviceId))
            {
                payload["deviceId"] = cleanDeviceId;
            }

            int simSlot;
            if (!string.IsNullOrWhiteSpace(simSlotRaw) && int.TryParse(simSlotRaw.Trim(), out simSlot))
            {
                payload["simSlotIndex"] = simSlot;
            }

            string jsonBody = new JavaScriptSerializer().Serialize(payload);

            try
            {
                return Task.Run(() => PostSmsAsync(endpoint, apiKey.Trim(), jsonBody)).GetAwaiter().GetResult();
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

        private async Task<SmsSendResult> PostSmsAsync(string endpointUrl, string apiKey, string jsonBody)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Post, endpointUrl))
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
