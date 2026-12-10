using System.Text.RegularExpressions;

namespace OtpSmsModule.Helpers
{
    /// <summary>
    /// Normalizes and validates mobile numbers into E.164 format (e.g. +919876543210).
    /// </summary>
    public static class PhoneHelper
    {
        private static readonly Regex E164Regex = new Regex(@"^\+[1-9]\d{7,14}$", RegexOptions.Compiled);

        /// <summary>
        /// Combines a country calling code and local mobile number into E.164 format.
        /// Returns null if the resulting number is invalid.
        /// </summary>
        public static string NormalizeE164(string countryCode, string localNumber)
        {
            string ccDigits = Regex.Replace(countryCode ?? string.Empty, @"\D", "");
            string numDigits = Regex.Replace(localNumber ?? string.Empty, @"\D", "");

            if (string.IsNullOrEmpty(numDigits))
                return null;

            // Strip leading zeros on local number (common when users type 09876543210)
            numDigits = numDigits.TrimStart('0');

            string candidate;
            if (!string.IsNullOrEmpty(ccDigits))
            {
                // Avoid double country code if user pasted full number with country code
                if (numDigits.StartsWith(ccDigits) && numDigits.Length >= ccDigits.Length + 7)
                    candidate = "+" + numDigits;
                else
                    candidate = "+" + ccDigits + numDigits;
            }
            else
            {
                candidate = "+" + numDigits;
            }

            return E164Regex.IsMatch(candidate) ? candidate : null;
        }

        /// <summary>
        /// Masks a phone number for UI display, keeping country code prefix and last 4 digits.
        /// </summary>
        public static string MaskPhone(string phoneE164)
        {
            if (string.IsNullOrEmpty(phoneE164) || phoneE164.Length < 7)
                return phoneE164 ?? string.Empty;

            int visiblePrefix = phoneE164.Length > 10 ? 3 : 2;
            int visibleSuffix = 4;
            int maskedLen = phoneE164.Length - visiblePrefix - visibleSuffix;
            if (maskedLen <= 0)
                return phoneE164;

            return phoneE164.Substring(0, visiblePrefix)
                + new string('*', maskedLen)
                + phoneE164.Substring(phoneE164.Length - visibleSuffix);
        }
    }
}
