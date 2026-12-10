using System;
using System.Web.Security;
using System.Web.UI;
using OtpSmsModule.Data;
using OtpSmsModule.Helpers;
using OtpSmsModule.Models;

public partial class Dashboard : Page
{
    private readonly UserRepository _userRepo = new UserRepository();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (User == null || User.Identity == null || !User.Identity.IsAuthenticated)
        {
            Response.Redirect("~/Login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            if (Request.QueryString["welcome"] == "1")
            {
                PageHelper.ShowAlert(pnlAlert, lblAlert,
                    "Mobile number verified! Your account has been created successfully.", "success");
            }

            try
            {
                UserRecord user = _userRepo.GetByPhone(User.Identity.Name);
                if (user == null)
                {
                    FormsAuthentication.SignOut();
                    Response.Redirect("~/Login.aspx");
                    return;
                }

                litFullName.Text = Server.HtmlEncode(user.FullName);
                litPhone.Text = Server.HtmlEncode(user.PhoneE164);
                litCreatedAt.Text = user.CreatedAtUtc.ToString("yyyy-MM-dd HH:mm:ss");
            }
            catch (Exception ex)
            {
                PageHelper.ShowAlert(pnlAlert, lblAlert, PageHelper.FormatFriendlyError(ex), "danger");
            }
        }
    }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        FormsAuthentication.SignOut();
        Session.Clear();
        Response.Redirect("~/Login.aspx");
    }
}
