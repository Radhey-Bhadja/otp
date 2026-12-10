<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Login</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="auth-card">
        <div class="card-header">
            <div class="card-icon" aria-hidden="true">
                <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
                    <path d="M15 3h4a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2h-4"></path>
                    <polyline points="10 17 15 12 10 7"></polyline>
                    <line x1="15" y1="12" x2="3" y2="12"></line>
                </svg>
            </div>
            <div>
                <h1 class="card-title">Welcome Back</h1>
                <p class="card-subtitle">Sign in using your verified mobile number and password.</p>
            </div>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert">
            <asp:Label ID="lblAlert" runat="server" />
        </asp:Panel>

        <asp:Panel ID="pnlLogin" runat="server" DefaultButton="btnLogin">
            <div class="form-group">
                <label class="form-label" for="<%= txtPhone.ClientID %>">Mobile Number</label>
                <div class="phone-row">
                    <asp:DropDownList ID="ddlCountryCode" runat="server" CssClass="form-control phone-cc" />
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" MaxLength="15"
                        data-digits-only="true" placeholder="9876543210" />
                </div>
                <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone"
                    ValidationGroup="LoginGroup" ErrorMessage="Mobile number is required." CssClass="val-error" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label class="form-label" for="<%= txtPassword.ClientID %>">Password</label>
                <div class="input-with-toggle">
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password"
                        MaxLength="100" placeholder="Enter your password" />
                    <button type="button" class="toggle-eye-btn" data-toggle-password="<%= txtPassword.ClientID %>">Show</button>
                </div>
                <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                    ValidationGroup="LoginGroup" ErrorMessage="Password is required." CssClass="val-error" Display="Dynamic" />
            </div>

            <asp:Button ID="btnLogin" runat="server" Text="Sign In" CssClass="btn btn-primary"
                ValidationGroup="LoginGroup" OnClick="btnLogin_Click" />
        </asp:Panel>

        <div class="card-footer-links">
            <a href="ForgotPassword.aspx">Forgot Password?</a>
            &nbsp;&middot;&nbsp;
            <a href="Register.aspx">Create Account</a>
        </div>
    </div>
</asp:Content>
