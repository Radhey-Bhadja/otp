<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="Dashboard" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Dashboard</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="auth-card wide-card">
        <h1 class="card-title">Account Dashboard</h1>
        <p class="card-subtitle">You are signed in with a verified mobile number.</p>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert">
            <asp:Label ID="lblAlert" runat="server" />
        </asp:Panel>

        <div class="feature-grid">
            <div class="feature-box">
                <h3>Full Name</h3>
                <p><asp:Literal ID="litFullName" runat="server" /></p>
            </div>
            <div class="feature-box">
                <h3>Verified Mobile</h3>
                <p><asp:Literal ID="litPhone" runat="server" /></p>
            </div>
            <div class="feature-box">
                <h3>Registered (UTC)</h3>
                <p><asp:Literal ID="litCreatedAt" runat="server" /></p>
            </div>
        </div>

        <div class="btn-row">
            <a class="btn btn-secondary" href="ForgotPassword.aspx">Change / Reset Password</a>
            <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="btn btn-secondary" OnClick="btnLogout_Click" />
        </div>
    </div>
</asp:Content>
