using System;
using System.Web.Security;
using System.Web.UI;
using OtpSmsModule.Data;
using OtpSmsModule.Helpers;
using OtpSmsModule.Models;
using OtpSmsModule.Security;
using OtpSmsModule.Services;

public partial class Register : Page
{
    private const string SessionPhoneKey = "Reg_PendingPhone";
    private const string SessionNameKey = "Reg_PendingName";
    private const string SessionHashKey = "Reg_PendingPasswordHash";
    private const string SessionDevOtpKey = "Reg_DevPreviewOtp";

    private readonly UserRepository _userRepo = new UserRepository();
    private readonly OtpService _otpService = new OtpService();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (User != null && User.Identity != null && User.Identity.IsAuthenticated)
        {
            Response.Redirect("~/Dashboard.aspx");
            return;
        }

        if (!IsPostBack)
        {
            PageHelper.PopulateCountryCodes(ddlCountryCode);
            ShowStep1();
        }
    }

    protected void btnSendOtp_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
            return;

        PageHelper.HideAlert(pnlAlert);

        string phoneE164 = PhoneHelper.NormalizeE164(ddlCountryCode.SelectedValue, txtPhone.Text);
        if (string.IsNullOrEmpty(phoneE164))
        {
            PageHelper.ShowAlert(pnlAlert, lblAlert, "Please enter a valid mobile number.", "danger");
            return;
        }

        try
        {
            if (_userRepo.PhoneExists(phoneE164))
            {
                PageHelper.ShowAlert(pnlAlert, lblAlert,
                    "This mobile number is already registered. Please login or use Forgot Password.", "danger");
                return;
            }

            string passwordHash = CryptoHelper.HashPassword(txtPassword.Text);
            Session[SessionPhoneKey] = phoneE164;
            Session[SessionNameKey] = txtFullName.Text.Trim();
            Session[SessionHashKey] = passwordHash;

            OtpSendOutcome sendResult = _otpService.SendOtp(phoneE164, OtpPurpose.Registration);
            if (!sendResult.Success)
            {
                PageHelper.ShowAlert(pnlAlert, lblAlert, sendResult.Message, "danger");
                if (sendResult.CooldownRemainingSeconds > 0)
                {
                    ShowStep2(phoneE164, Session[SessionDevOtpKey] as string, sendResult.CooldownRemainingSeconds);
                }
                return;
            }

            Session[SessionDevOtpKey] = sendResult.DevPreviewOtp;
            txtOtp.Text = string.Empty;
            PageHelper.ShowAlert(pnlAlert, lblAlert, sendResult.Message, "success");
            ShowStep2(phoneE164, sendResult.DevPreviewOtp, sendResult.CooldownRemainingSeconds);
        }
        catch (Exception ex)
        {
            PageHelper.ShowAlert(pnlAlert, lblAlert, PageHelper.FormatFriendlyError(ex), "danger");
        }
    }

    protected void btnVerifyOtp_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
        {
            string pendingPhone = Session[SessionPhoneKey] as string;
            if (!string.IsNullOrEmpty(pendingPhone))
                ShowStep2(pendingPhone, Session[SessionDevOtpKey] as string, 0);
            return;
        }

        string phoneE164 = Session[SessionPhoneKey] as string;
        string fullName = Session[SessionNameKey] as string;
        string passwordHash = Session[SessionHashKey] as string;

        if (string.IsNullOrEmpty(phoneE164) || string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(passwordHash))
        {
            PageHelper.ShowAlert(pnlAlert, lblAlert, "Your registration session expired. Please start again.", "danger");
            ShowStep1();
            return;
        }

        try
        {
            OtpVerifyOutcome verifyResult = _otpService.VerifyOtp(phoneE164, OtpPurpose.Registration, txtOtp.Text);
            if (!verifyResult.Success)
            {
                PageHelper.ShowAlert(pnlAlert, lblAlert, verifyResult.Message, "danger");
                ShowStep2(phoneE164, Session[SessionDevOtpKey] as string, 0);
                return;
            }

            if (_userRepo.PhoneExists(phoneE164))
            {
                ClearPendingSession();
                PageHelper.ShowAlert(pnlAlert, lblAlert, "This mobile number was already registered. Please login.", "danger");
                ShowStep1();
                return;
            }

            _userRepo.CreateVerifiedUser(fullName, phoneE164, passwordHash);
            ClearPendingSession();

            FormsAuthentication.SetAuthCookie(phoneE164, false);
            Response.Redirect("~/Dashboard.aspx?welcome=1");
        }
        catch (Exception ex)
        {
            PageHelper.ShowAlert(pnlAlert, lblAlert, PageHelper.FormatFriendlyError(ex), "danger");
            ShowStep2(phoneE164, Session[SessionDevOtpKey] as string, 0);
        }
    }

    protected void btnResendOtp_Click(object sender, EventArgs e)
    {
        string phoneE164 = Session[SessionPhoneKey] as string;
        if (string.IsNullOrEmpty(phoneE164))
        {
            PageHelper.ShowAlert(pnlAlert, lblAlert, "Session expired. Please re-enter your details.", "danger");
            ShowStep1();
            return;
        }

        try
        {
            OtpSendOutcome sendResult = _otpService.SendOtp(phoneE164, OtpPurpose.Registration);
            if (!sendResult.Success)
            {
                PageHelper.ShowAlert(pnlAlert, lblAlert, sendResult.Message, "danger");
                ShowStep2(phoneE164, Session[SessionDevOtpKey] as string, sendResult.CooldownRemainingSeconds);
                return;
            }

            Session[SessionDevOtpKey] = sendResult.DevPreviewOtp;
            txtOtp.Text = string.Empty;
            PageHelper.ShowAlert(pnlAlert, lblAlert, sendResult.Message, "success");
            ShowStep2(phoneE164, sendResult.DevPreviewOtp, sendResult.CooldownRemainingSeconds);
        }
        catch (Exception ex)
        {
            PageHelper.ShowAlert(pnlAlert, lblAlert, PageHelper.FormatFriendlyError(ex), "danger");
            ShowStep2(phoneE164, Session[SessionDevOtpKey] as string, 0);
        }
    }

    protected void lnkChangeNumber_Click(object sender, EventArgs e)
    {
        ClearPendingSession();
        PageHelper.HideAlert(pnlAlert);
        ShowStep1();
    }

    private void ShowStep1()
    {
        pnlStep1.Visible = true;
        pnlStep2.Visible = false;
        pnlDevOtp.Visible = false;
        step1Pill.Attributes["class"] = "step-pill active";
        step2Pill.Attributes["class"] = "step-pill";
    }

    private void ShowStep2(string phoneE164, string devPreviewOtp, int cooldownSeconds)
    {
        pnlStep1.Visible = false;
        pnlStep2.Visible = true;
        litMaskedPhone.Text = Server.HtmlEncode(PhoneHelper.MaskPhone(phoneE164));
        step1Pill.Attributes["class"] = "step-pill done";
        step2Pill.Attributes["class"] = "step-pill active";

        PageHelper.ShowDevOtpBanner(pnlDevOtp, lblDevOtp, devPreviewOtp);

        if (cooldownSeconds > 0)
        {
            string script = string.Format(
                "window.startOtpResendCountdown('{0}', {1});",
                btnResendOtp.ClientID, cooldownSeconds);
            ClientScript.RegisterStartupScript(GetType(), "RegCountdown", script, true);
        }
    }

    private void ClearPendingSession()
    {
        Session.Remove(SessionPhoneKey);
        Session.Remove(SessionNameKey);
        Session.Remove(SessionHashKey);
        Session.Remove(SessionDevOtpKey);
    }
}
