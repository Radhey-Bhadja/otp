<%@ Page Title="SMS Setup & Test" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="SmsSetup.aspx.cs" Inherits="SmsSetup" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">SMS Setup &amp; Test</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="auth-card wide-card">
        <div class="card-header">
            <div class="card-icon" aria-hidden="true">
                <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
                    <path d="M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z"></path>
                </svg>
            </div>
            <div>
                <h1 class="card-title">SMS Gateway Setup &amp; Live Test</h1>
                <p class="card-subtitle">Configure Simulator or free Android SMS via Textbee.dev (localhost only).</p>
            </div>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert">
            <asp:Label ID="lblAlert" runat="server" />
        </asp:Panel>

        <asp:Panel ID="pnlLocalOnlyNotice" runat="server" Visible="false" CssClass="alert alert-danger">
            Configuration changes and SMS logs are restricted to localhost requests for security.
        </asp:Panel>

        <asp:Panel ID="pnlMain" runat="server">
            <div class="feature-grid">
                <div class="feature-box">
                    <h3>Active Storage</h3>
                    <p class="stat-value"><asp:Literal ID="litStorageStatus" runat="server" /></p>
                </div>
                <div class="feature-box">
                    <h3>Active SMS Mode</h3>
                    <p class="stat-value"><asp:Literal ID="litSmsModeStatus" runat="server" /></p>
                </div>
            </div>

            <div class="form-group">
                <label class="form-label" for="<%= ddlSmsMode.ClientID %>">SMS Provider Mode</label>
                <asp:DropDownList ID="ddlSmsMode" runat="server" CssClass="form-control">
                    <asp:ListItem Value="Simulator" Text="Simulator (Free Offline Testing - Shows OTP on screen & logs to App_Data)" />
                    <asp:ListItem Value="Textbee" Text="Textbee (Free Real SMS via your own Android phone SIM - textbee.dev)" />
                </asp:DropDownList>
            </div>

            <div class="form-group">
                <label class="form-label" for="<%= txtApiKey.ClientID %>">Textbee API Key (from textbee.dev dashboard)</label>
                <asp:TextBox ID="txtApiKey" runat="server" CssClass="form-control" placeholder="Paste your Textbee x-api-key (leave blank in Simulator mode)" />
            </div>

            <div class="phone-row">
                <div class="form-group" style="flex:1;">
                    <label class="form-label" for="<%= txtDeviceId.ClientID %>">Textbee Device ID (Optional)</label>
                    <asp:TextBox ID="txtDeviceId" runat="server" CssClass="form-control" placeholder="Leave blank to use default Android device" />
                </div>
                <div class="form-group" style="width:180px;">
                    <label class="form-label" for="<%= txtSimSlot.ClientID %>">SIM Slot (Optional)</label>
                    <asp:TextBox ID="txtSimSlot" runat="server" CssClass="form-control" data-digits-only="true" placeholder="0 = SIM1, 1 = SIM2" />
                </div>
            </div>

            <div class="btn-row" style="margin-top:6px; margin-bottom:22px;">
                <asp:Button ID="btnSaveConfig" runat="server" Text="Save Settings to Web.config" CssClass="btn btn-primary"
                    style="width:auto;" CausesValidation="false" OnClick="btnSaveConfig_Click" />
                <a class="btn btn-secondary" href="Register.aspx">Go to Register Page</a>
            </div>

            <hr style="border:none; border-top:1px solid var(--border); margin: 22px 0;" />

            <h2 style="font-size:1.1rem; margin:0 0 8px;">Send a Quick Test SMS</h2>
            <p class="card-subtitle" style="margin-bottom:14px;">
                Verify your active SMS configuration without creating a user account.
            </p>

            <div class="form-group">
                <label class="form-label" for="<%= txtTestPhone.ClientID %>">Target Mobile Number</label>
                <div class="phone-row">
                    <asp:DropDownList ID="ddlCountryCode" runat="server" CssClass="form-control phone-cc" />
                    <asp:TextBox ID="txtTestPhone" runat="server" CssClass="form-control" MaxLength="15"
                        data-digits-only="true" placeholder="9876543210" />
                    <asp:Button ID="btnSendTestSms" runat="server" Text="Send Test SMS" CssClass="btn btn-secondary"
                        ValidationGroup="TestSmsGroup" OnClick="btnSendTestSms_Click" />
                </div>
                <asp:RequiredFieldValidator ID="rfvTestPhone" runat="server" ControlToValidate="txtTestPhone"
                    ValidationGroup="TestSmsGroup" ErrorMessage="Enter a mobile number to test." CssClass="val-error" Display="Dynamic" />
            </div>

            <div style="margin-top:20px;">
                <div class="btn-row" style="margin-top:0;">
                    <strong style="font-size:0.9rem;">Recent Simulator SMS Log (App_Data/DevSmsLog.txt)</strong>
                    <asp:Button ID="btnRefreshLog" runat="server" Text="Refresh Log" CssClass="btn btn-secondary btn-sm"
                        CausesValidation="false" OnClick="btnRefreshLog_Click" />
                </div>
                <div class="log-viewer"><asp:Literal ID="litDevLog" runat="server" /></div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
