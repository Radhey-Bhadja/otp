using System;
using System.Web;
using System.Web.UI.WebControls;

namespace OtpSmsModule.Helpers
{
    public static class PageHelper
    {
        public static void ShowAlert(Panel alertPanel, Label alertLabel, string message, string cssVariant)
        {
            alertLabel.Text = HttpUtility.HtmlEncode(message);
            alertPanel.CssClass = "alert alert-" + cssVariant;
            alertPanel.Visible = true;
        }

        public static void HideAlert(Panel alertPanel)
        {
            alertPanel.Visible = false;
        }

        public static void ShowDevOtpBanner(Panel devPanel, Label devOtpLabel, string devPreviewOtp)
        {
            if (!string.IsNullOrEmpty(devPreviewOtp))
            {
                devOtpLabel.Text = HttpUtility.HtmlEncode(devPreviewOtp);
                devPanel.Visible = true;
            }
            else
            {
                devPanel.Visible = false;
            }
        }

        public static void PopulateCountryCodes(DropDownList ddl)
        {
            if (ddl.Items.Count > 0)
                return;

            ddl.Items.Add(new ListItem("+91 (India)", "+91"));
            ddl.Items.Add(new ListItem("+1 (US / Canada)", "+1"));
            ddl.Items.Add(new ListItem("+44 (UK)", "+44"));
            ddl.Items.Add(new ListItem("+61 (Australia)", "+61"));
            ddl.Items.Add(new ListItem("+971 (UAE)", "+971"));
            ddl.Items.Add(new ListItem("+65 (Singapore)", "+65"));
            ddl.Items.Add(new ListItem("+49 (Germany)", "+49"));
            ddl.Items.Add(new ListItem("+81 (Japan)", "+81"));
        }

        public static string FormatFriendlyError(Exception ex)
        {
            return "Database or server error: " + ex.Message +
                   " (Check OtpDbConnection in Web.config and ensure SQL Server / LocalDB is running.)";
        }
    }
}
