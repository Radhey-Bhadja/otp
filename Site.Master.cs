using System;
using System.Configuration;
using System.Web.Security;
using System.Web.UI;

public partial class SiteMaster : MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string mode = (ConfigurationManager.AppSettings["SmsMode"] ?? "Simulator").Trim();
        bool isLive = string.Equals(mode, "Textbee", StringComparison.OrdinalIgnoreCase);

        litSmsMode.Text = Server.HtmlEncode(isLive ? "SMS: Textbee Live" : "SMS: Simulator");
        badgeSmsMode.Attributes["class"] = isLive ? "mode-badge live" : "mode-badge";

        bool isAuthenticated = Context.User != null && Context.User.Identity != null && Context.User.Identity.IsAuthenticated;
        phGuestLinks.Visible = !isAuthenticated;
        phAuthLinks.Visible = isAuthenticated;
    }

    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        FormsAuthentication.SignOut();
        Session.Clear();
        Response.Redirect("~/Login.aspx");
    }
}
