using System;
using System.Web.Security;
using System.Web.UI;
using OtpSmsModule.Data;
using OtpSmsModule.Helpers;
using OtpSmsModule.Models;
using OtpSmsModule.Security;

public partial class Login : Page
{
    private readonly UserRepository _userRepo = new UserRepository();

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

            if (Request.QueryString["reset"] == "1")
            {
                PageHelper.ShowAlert(pnlAlert, lblAlert,
                    "Your password has been reset successfully. Please login with your new password.", "success");
            }
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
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
            UserRecord user = _userRepo.GetByPhone(phoneE164);
            if (user == null || !CryptoHelper.VerifyPassword(txtPassword.Text, user.PasswordHash))
            {
                PageHelper.ShowAlert(pnlAlert, lblAlert, "Invalid mobile number or password.", "danger");
                return;
            }

            FormsAuthentication.SetAuthCookie(user.PhoneE164, false);
            Response.Redirect("~/Dashboard.aspx");
        }
        catch (Exception ex)
        {
            PageHelper.ShowAlert(pnlAlert, lblAlert, PageHelper.FormatFriendlyError(ex), "danger");
        }
    }
}
