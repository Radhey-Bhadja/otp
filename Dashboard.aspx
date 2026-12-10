<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="Dashboard" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Dashboard</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="auth-card wide-card">
        <div class="card-header">
            <div class="card-icon" aria-hidden="true">
                <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
                    <path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"></path>
                    <circle cx="12" cy="7" r="4"></circle>
                </svg>
            </div>
            <div>
                <h1 class="card-title">Account Dashboard</h1>
                <p class="card-subtitle">Signed in with a verified mobile number.</p>
            </div>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert">
            <asp:Label ID="lblAlert" runat="server" />
        </asp:Panel>

        <div class="feature-grid">
            <div class="feature-box">
                <h3>Full Name</h3>
                <p class="stat-value"><asp:Literal ID="litFullName" runat="server" /></p>
            </div>
            <div class="feature-box">
                <h3>Verified Mobile</h3>
                <p class="stat-value"><asp:Literal ID="litPhone" runat="server" /></p>
            </div>
            <div class="feature-box">
                <h3>Registered (UTC)</h3>
                <p class="stat-value"><asp:Literal ID="litCreatedAt" runat="server" /></p>
            </div>
            <div class="feature-box">
                <h3>Active Storage</h3>
                <p class="stat-value"><%= Server.HtmlEncode(OtpSmsModule.Data.DatabaseHelper.ActiveStorageLabel) %></p>
            </div>
        </div>

        <div class="btn-row">
            <a class="btn btn-secondary" href="ForgotPassword.aspx">Change / Reset Password</a>
            <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="btn btn-secondary" OnClick="btnLogout_Click" />
        </div>
    </div>
</asp:Content>
