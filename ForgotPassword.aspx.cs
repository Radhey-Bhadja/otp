using System;
using System.Web.UI;
using OtpSmsModule.Data;
using OtpSmsModule.Helpers;
using OtpSmsModule.Models;
using OtpSmsModule.Security;
using OtpSmsModule.Services;

public partial class ForgotPassword : Page
{
    private const string SessionTargetPhoneKey = "Fp_TargetPhone";
    private const string SessionVerifiedPhoneKey = "Fp_VerifiedPhone";
    private const string SessionVerifiedAtKey = "Fp_VerifiedAtUtc";
    private const string SessionDevOtpKey = "Fp_DevPreviewOtp";

    private readonly UserRepository _userRepo = new UserRepository();
    private readonly OtpService _otpService = new OtpService();

    protected void Page_Load(object sender, EventArgs e)
    {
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
            if (!_userRepo.PhoneExists(phoneE164))
            {
                PageHelper.ShowAlert(pnlAlert, lblAlert,
                    "No account is registered with that mobile number.", "danger");
                return;
            }

            Session[SessionTargetPhoneKey] = phoneE164;
            Session.Remove(SessionVerifiedPhoneKey);
            Session.Remove(SessionVerifiedAtKey);

            OtpSendOutcome sendResult = _otpService.SendOtp(phoneE164, OtpPurpose.ForgotPassword);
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
            string targetPhone = Session[SessionTargetPhoneKey] as string;
            if (!string.IsNullOrEmpty(targetPhone))
                ShowStep2(targetPhone, Session[SessionDevOtpKey] as string, 0);
            return;
        }

        string phoneE164 = Session[SessionTargetPhoneKey] as string;
        if (string.IsNullOrEmpty(phoneE164))
        {
            PageHelper.ShowAlert(pnlAlert, lblAlert, "Your reset session expired. Please enter your mobile number again.", "danger");
            ShowStep1();
            return;
        }

        try
        {
            OtpVerifyOutcome verifyResult = _otpService.VerifyOtp(phoneE164, OtpPurpose.ForgotPassword, txtOtp.Text);
            if (!verifyResult.Success)
            {
                PageHelper.ShowAlert(pnlAlert, lblAlert, verifyResult.Message, "danger");
                ShowStep2(phoneE164, Session[SessionDevOtpKey] as string, 0);
                return;
            }

            Session[SessionVerifiedPhoneKey] = phoneE164;
            Session[SessionVerifiedAtKey] = DateTime.UtcNow;
            Session.Remove(SessionDevOtpKey);

            PageHelper.ShowAlert(pnlAlert, lblAlert, "OTP verified! Please enter your new password.", "success");
            ShowStep3();
        }
        catch (Exception ex)
        {
            PageHelper.ShowAlert(pnlAlert, lblAlert, PageHelper.FormatFriendlyError(ex), "danger");
            ShowStep2(phoneE164, Session[SessionDevOtpKey] as string, 0);
        }
    }

    protected void btnResendOtp_Click(object sender, EventArgs e)
    {
        string phoneE164 = Session[SessionTargetPhoneKey] as string;
        if (string.IsNullOrEmpty(phoneE164))
        {
            PageHelper.ShowAlert(pnlAlert, lblAlert, "Session expired. Please start again.", "danger");
            ShowStep1();
            return;
        }

        try
        {
            OtpSendOutcome sendResult = _otpService.SendOtp(phoneE164, OtpPurpose.ForgotPassword);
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

    protected void btnResetPassword_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
            return;

        string verifiedPhone = Session[SessionVerifiedPhoneKey] as string;
        DateTime? verifiedAtUtc = Session[SessionVerifiedAtKey] as DateTime?;

        if (string.IsNullOrEmpty(verifiedPhone) || !verifiedAtUtc.HasValue ||
            (DateTime.UtcNow - verifiedAtUtc.Value).TotalMinutes > 10)
        {
            ClearResetSession();
            PageHelper.ShowAlert(pnlAlert, lblAlert, "OTP verification expired. Please verify your mobile number again.", "danger");
            ShowStep1();
            return;
        }

        try
        {
            string newPasswordHash = CryptoHelper.HashPassword(txtNewPassword.Text);
            bool updated = _userRepo.UpdatePasswordByPhone(verifiedPhone, newPasswordHash);
            ClearResetSession();

            if (!updated)
            {
                PageHelper.ShowAlert(pnlAlert, lblAlert, "Account not found. Please register a new account.", "danger");
                ShowStep1();
                return;
            }

            Response.Redirect("~/Login.aspx?reset=1");
        }
        catch (Exception ex)
        {
            PageHelper.ShowAlert(pnlAlert, lblAlert, PageHelper.FormatFriendlyError(ex), "danger");
            ShowStep3();
        }
    }

    protected void lnkChangeNumber_Click(object sender, EventArgs e)
    {
        ClearResetSession();
        PageHelper.HideAlert(pnlAlert);
        ShowStep1();
    }

    private void ShowStep1()
    {
        pnlStep1.Visible = true;
        pnlStep2.Visible = false;
        pnlStep3.Visible = false;
        pnlDevOtp.Visible = false;
        step1Pill.Attributes["class"] = "step-pill active";
        step2Pill.Attributes["class"] = "step-pill";
        step3Pill.Attributes["class"] = "step-pill";
    }

    private void ShowStep2(string phoneE164, string devPreviewOtp, int cooldownSeconds)
    {
        pnlStep1.Visible = false;
        pnlStep2.Visible = true;
        pnlStep3.Visible = false;
        litMaskedPhone.Text = Server.HtmlEncode(PhoneHelper.MaskPhone(phoneE164));
        step1Pill.Attributes["class"] = "step-pill done";
        step2Pill.Attributes["class"] = "step-pill active";
        step3Pill.Attributes["class"] = "step-pill";

        PageHelper.ShowDevOtpBanner(pnlDevOtp, lblDevOtp, devPreviewOtp);

        if (cooldownSeconds > 0)
        {
            string script = string.Format(
                "window.startOtpResendCountdown('{0}', {1});",
                btnResendOtp.ClientID, cooldownSeconds);
            ClientScript.RegisterStartupScript(GetType(), "FpCountdown", script, true);
        }
    }

    private void ShowStep3()
    {
        pnlStep1.Visible = false;
        pnlStep2.Visible = false;
        pnlStep3.Visible = true;
        pnlDevOtp.Visible = false;
        step1Pill.Attributes["class"] = "step-pill done";
        step2Pill.Attributes["class"] = "step-pill done";
        step3Pill.Attributes["class"] = "step-pill active";
    }

    private void ClearResetSession()
    {
        Session.Remove(SessionTargetPhoneKey);
        Session.Remove(SessionVerifiedPhoneKey);
        Session.Remove(SessionVerifiedAtKey);
        Session.Remove(SessionDevOtpKey);
    }
}
