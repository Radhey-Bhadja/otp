using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web.Configuration;
using System.Web.UI;
using OtpSmsModule.Data;
using OtpSmsModule.Helpers;
using OtpSmsModule.Security;
using OtpSmsModule.Sms;

public partial class SmsSetup : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Request.IsLocal)
        {
            pnlMain.Visible = false;
            pnlLocalOnlyNotice.Visible = true;
            return;
        }

        if (!IsPostBack)
        {
            PageHelper.PopulateCountryCodes(ddlCountryCode);
            LoadCurrentSettings();
            LoadLogPreview();
        }
    }

    protected void btnSaveConfig_Click(object sender, EventArgs e)
    {
        if (!Request.IsLocal)
            return;

        try
        {
            Configuration config = WebConfigurationManager.OpenWebConfiguration("~");
            SetSetting(config, "SmsMode", ddlSmsMode.SelectedValue);
            SetSetting(config, "TextbeeApiKey", (txtApiKey.Text ?? string.Empty).Trim());
            SetSetting(config, "TextbeeDeviceId", (txtDeviceId.Text ?? string.Empty).Trim());
            SetSetting(config, "TextbeeSimSlotIndex", (txtSimSlot.Text ?? string.Empty).Trim());
            SetSetting(config, "ShowDevOtpOnScreen", ddlSmsMode.SelectedValue == "Simulator" ? "true" : "false");
            config.Save();

            PageHelper.ShowAlert(pnlAlert, lblAlert,
                "Saved settings to Web.config. Active SMS mode is now: " + ddlSmsMode.SelectedValue, "success");
            LoadStatusLabels();
        }
        catch (Exception ex)
        {
            PageHelper.ShowAlert(pnlAlert, lblAlert, "Unable to save Web.config: " + ex.Message, "danger");
        }
    }

    protected void btnSendTestSms_Click(object sender, EventArgs e)
    {
        if (!Request.IsLocal || !Page.IsValid)
            return;

        string phoneE164 = PhoneHelper.NormalizeE164(ddlCountryCode.SelectedValue, txtTestPhone.Text);
        if (string.IsNullOrEmpty(phoneE164))
        {
            PageHelper.ShowAlert(pnlAlert, lblAlert, "Please enter a valid mobile number.", "danger");
            return;
        }

        string testOtp = CryptoHelper.GenerateNumericOtp(6);
        string selectedMode = ddlSmsMode.SelectedValue;

        SmsSendResult result;
        if (string.Equals(selectedMode, "Textbee", StringComparison.OrdinalIgnoreCase))
        {
            var senderImpl = new TextbeeSmsSender();
            string message = string.Format("PulseAuth Test SMS: Your test OTP is {0}.", testOtp);
            result = senderImpl.SendRawMessage(phoneE164, message, txtApiKey.Text, txtDeviceId.Text, txtSimSlot.Text);
        }
        else
        {
            var sim = new SimulatorSmsSender();
            result = sim.SendOtp(phoneE164, testOtp, "Test", 5);
        }

        if (result.Success)
        {
            string info = string.IsNullOrEmpty(result.DevPreviewOtp)
                ? string.Format("Test SMS sent via {0} to {1}!", result.ProviderName, phoneE164)
                : string.Format("Test SMS logged via Simulator for {0}. Test OTP: {1}", phoneE164, result.DevPreviewOtp);
            PageHelper.ShowAlert(pnlAlert, lblAlert, info, "success");
        }
        else
        {
            PageHelper.ShowAlert(pnlAlert, lblAlert, result.ErrorMessage ?? "Failed to send test SMS.", "danger");
        }

        LoadStatusLabels();
        LoadLogPreview();
    }

    protected void btnRefreshLog_Click(object sender, EventArgs e)
    {
        LoadStatusLabels();
        LoadLogPreview();
    }

    private void LoadCurrentSettings()
    {
        string mode = (ConfigurationManager.AppSettings["SmsMode"] ?? "Simulator").Trim();
        if (ddlSmsMode.Items.FindByValue(mode) != null)
            ddlSmsMode.SelectedValue = mode;

        txtApiKey.Text = ConfigurationManager.AppSettings["TextbeeApiKey"] ?? string.Empty;
        txtDeviceId.Text = ConfigurationManager.AppSettings["TextbeeDeviceId"] ?? string.Empty;
        txtSimSlot.Text = ConfigurationManager.AppSettings["TextbeeSimSlotIndex"] ?? string.Empty;

        LoadStatusLabels();
    }

    private void LoadStatusLabels()
    {
        string storageText = DatabaseHelper.ActiveStorageLabel;
        if (!string.IsNullOrEmpty(DatabaseHelper.LastSqlError))
            storageText += " (SQL fallback reason: " + DatabaseHelper.LastSqlError + ")";

        litStorageStatus.Text = Server.HtmlEncode(storageText);
        litSmsModeStatus.Text = Server.HtmlEncode(ConfigurationManager.AppSettings["SmsMode"] ?? "Simulator");
    }

    private void LoadLogPreview()
    {
        string logPath = Server.MapPath("~/App_Data/DevSmsLog.txt");
        if (string.IsNullOrEmpty(logPath) || !File.Exists(logPath))
        {
            litDevLog.Text = "No simulated SMS logs yet. Send an OTP in Simulator mode to see entries here.";
            return;
        }

        string[] lines = File.ReadAllLines(logPath);
        string[] tail = lines.Skip(Math.Max(0, lines.Length - 12)).ToArray();
        litDevLog.Text = Server.HtmlEncode(string.Join(Environment.NewLine, tail));
    }

    private static void SetSetting(Configuration config, string key, string value)
    {
        if (config.AppSettings.Settings[key] != null)
            config.AppSettings.Settings[key].Value = value ?? string.Empty;
        else
            config.AppSettings.Settings.Add(key, value ?? string.Empty);
    }
}
