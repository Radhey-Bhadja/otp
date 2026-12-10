<%@ Application Language="C#" %>
<%@ Import Namespace="System" %>
<%@ Import Namespace="System.IO" %>
<%@ Import Namespace="OtpSmsModule.Data" %>

<script runat="server">
    void Application_Start(object sender, EventArgs e)
    {
        // Ensure App_Data exists for DevSmsLog.txt
        string appDataPath = Server.MapPath("~/App_Data");
        if (!Directory.Exists(appDataPath))
        {
            Directory.CreateDirectory(appDataPath);
        }

        // Best-effort auto-creation of OtpAuthDb database and tables in LocalDB/SQL Server.
        // If SQL Server isn't reachable yet, individual pages will show a clear connection message.
        try
        {
            DatabaseHelper.EnsureSchemaCreated();
        }
        catch
        {
            // Deferred to request-time error handling so app still boots cleanly.
        }
    }
</script>
