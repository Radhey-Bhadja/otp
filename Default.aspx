<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Home</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="auth-card wide-card">
        <h1 class="card-title">ASP.NET Web Forms SMS OTP Module</h1>
        <p class="card-subtitle">
            Complete Registration &amp; Forgot Password module using Mobile Number SMS OTP in C# (.NET Framework 4.8 + SQL Server / LocalDB).
        </p>

        <div class="feature-grid">
            <div class="feature-box">
                <h3>1. Mobile OTP Registration</h3>
                <p>Verify user mobile numbers with a 6-digit hashed OTP before creating their account.</p>
                <a class="btn btn-primary" href="Register.aspx">Register Now</a>
            </div>
            <div class="feature-box">
                <h3>2. Forgot Password Reset</h3>
                <p>Reset forgotten passwords securely via SMS OTP verification and PBKDF2 hashing.</p>
                <a class="btn btn-secondary" href="ForgotPassword.aspx">Reset Password</a>
            </div>
            <div class="feature-box">
                <h3>3. Account Login</h3>
                <p>Sign in with your verified mobile number and password to view your dashboard.</p>
                <a class="btn btn-secondary" href="Login.aspx">Login</a>
            </div>
        </div>

        <div class="alert alert-info">
            <strong>Free SMS Setup:</strong> Works immediately in <strong>Simulator</strong> mode (zero setup), or switch
            <code>SmsMode</code> to <strong>Textbee</strong> in <code>Web.config</code> to send real free SMS through your own Android phone SIM.
        </div>
    </div>
</asp:Content>
