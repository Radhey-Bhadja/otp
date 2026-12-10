<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Home</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="auth-card wide-card">
        <div class="hero-banner">
            <h1>Mobile SMS OTP Authentication</h1>
            <p>
                Free, ready-to-run ASP.NET Web Forms (C#) module for Registration &amp; Forgot Password with 6-digit SMS OTP verification.
            </p>
        </div>

        <div class="feature-grid">
            <div class="feature-box">
                <div>
                    <h3>1. Register with Mobile OTP</h3>
                    <p>Verify the user's mobile number with a 6-digit hashed OTP before saving the account.</p>
                </div>
                <a class="btn btn-primary" href="Register.aspx">Create Account</a>
            </div>
            <div class="feature-box">
                <div>
                    <h3>2. Forgot Password Reset</h3>
                    <p>Reset forgotten passwords securely via 3-step SMS OTP verification.</p>
                </div>
                <a class="btn btn-secondary" href="ForgotPassword.aspx">Reset Password</a>
            </div>
            <div class="feature-box">
                <div>
                    <h3>3. Sign In</h3>
                    <p>Authenticate with your verified mobile number and PBKDF2-hashed password.</p>
                </div>
                <a class="btn btn-secondary" href="Login.aspx">Login</a>
            </div>
            <div class="feature-box">
                <div>
                    <h3>4. Free SMS Setup &amp; Test</h3>
                    <p>Test Simulator mode or connect your Android SIM via Textbee (no credit card).</p>
                </div>
                <a class="btn btn-secondary" href="SmsSetup.aspx">Configure &amp; Test SMS</a>
            </div>
        </div>

        <div class="alert alert-info" style="margin-bottom:0;">
            <strong>Active Storage:</strong> <%= Server.HtmlEncode(OtpSmsModule.Data.DatabaseHelper.ActiveStorageLabel) %>
            &nbsp;&middot;&nbsp;
            Works immediately out of the box in <strong>Simulator</strong> mode, or switch to <strong>Textbee</strong> on the <a href="SmsSetup.aspx">SMS Setup</a> page for real free SMS.
        </div>
    </div>
</asp:Content>
