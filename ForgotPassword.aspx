<%@ Page Title="Forgot Password" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="ForgotPassword" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Forgot Password</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="auth-card">
        <div class="card-header">
            <div class="card-icon" aria-hidden="true">
                <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
                    <rect x="3" y="11" width="18" height="11" rx="2" ry="2"></rect>
                    <path d="M7 11V7a5 5 0 0 1 10 0v4"></path>
                </svg>
            </div>
            <div>
                <h1 class="card-title">Reset Password</h1>
                <p class="card-subtitle">Verify your registered mobile number with an SMS OTP.</p>
            </div>
        </div>

        <div class="stepper">
            <div id="step1Pill" runat="server" class="step-pill active">1. Mobile</div>
            <div id="step2Pill" runat="server" class="step-pill">2. Verify OTP</div>
            <div id="step3Pill" runat="server" class="step-pill">3. New Password</div>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert">
            <asp:Label ID="lblAlert" runat="server" />
        </asp:Panel>

        <!-- STEP 1: Enter Mobile Number -->
        <asp:Panel ID="pnlStep1" runat="server" DefaultButton="btnSendOtp">
            <div class="form-group">
                <label class="form-label" for="<%= txtPhone.ClientID %>">Registered Mobile Number</label>
                <div class="phone-row">
                    <asp:DropDownList ID="ddlCountryCode" runat="server" CssClass="form-control phone-cc" />
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" MaxLength="15"
                        data-digits-only="true" placeholder="9876543210" />
                </div>
                <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone"
                    ValidationGroup="FpStep1" ErrorMessage="Mobile number is required." CssClass="val-error" Display="Dynamic" />
                <asp:RegularExpressionValidator ID="revPhone" runat="server" ControlToValidate="txtPhone"
                    ValidationGroup="FpStep1" ValidationExpression="^\d{7,15}$"
                    ErrorMessage="Enter 7 to 15 digits without spaces." CssClass="val-error" Display="Dynamic" />
            </div>

            <asp:Button ID="btnSendOtp" runat="server" Text="Send Reset OTP" CssClass="btn btn-primary"
                ValidationGroup="FpStep1" OnClick="btnSendOtp_Click" />
        </asp:Panel>

        <!-- STEP 2: Verify OTP -->
        <asp:Panel ID="pnlStep2" runat="server" Visible="false" DefaultButton="btnVerifyOtp">
            <p class="card-subtitle" style="margin-bottom: 14px;">
                Enter the 6-digit OTP sent to <strong><asp:Literal ID="litMaskedPhone" runat="server" /></strong>
            </p>

            <asp:Panel ID="pnlDevOtp" runat="server" Visible="false" CssClass="sms-phone-preview">
                <div class="sms-phone-header">
                    <span>Simulator SMS Preview</span>
                    <span>Messages &bull; Now</span>
                </div>
                <div class="sms-phone-body">
                    <div class="sms-phone-text">
                        Your reset OTP is <asp:Label ID="lblDevOtp" runat="server" CssClass="dev-otp-code" />
                    </div>
                    <button type="button" class="btn-autofill" onclick="window.autoFillDevOtp(document.getElementById('<%= lblDevOtp.ClientID %>').innerText)">
                        Auto-Fill OTP
                    </button>
                </div>
            </asp:Panel>

            <div class="form-group">
                <label class="form-label">Enter 6-Digit OTP</label>
                <div id="fpOtpBoxes" class="otp-boxes" aria-label="6-digit OTP input">
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-digit" autocomplete="one-time-code" aria-label="Digit 1" />
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-digit" aria-label="Digit 2" />
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-digit" aria-label="Digit 3" />
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-digit" aria-label="Digit 4" />
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-digit" aria-label="Digit 5" />
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-digit" aria-label="Digit 6" />
                </div>
                <asp:TextBox ID="txtOtp" runat="server" CssClass="otp-hidden-input" MaxLength="6" />
                <asp:RequiredFieldValidator ID="rfvOtp" runat="server" ControlToValidate="txtOtp"
                    ValidationGroup="FpStep2" ErrorMessage="Please enter the 6-digit OTP." CssClass="val-error" Display="Dynamic" />
                <asp:RegularExpressionValidator ID="revOtp" runat="server" ControlToValidate="txtOtp"
                    ValidationGroup="FpStep2" ValidationExpression="^\d{6}$"
                    ErrorMessage="OTP must be exactly 6 digits." CssClass="val-error" Display="Dynamic" />
            </div>

            <asp:Button ID="btnVerifyOtp" runat="server" Text="Verify OTP" CssClass="btn btn-primary"
                ValidationGroup="FpStep2" OnClick="btnVerifyOtp_Click" />

            <div class="btn-row">
                <asp:Button ID="btnResendOtp" runat="server" Text="Resend OTP" CssClass="btn btn-secondary"
                    CausesValidation="false" OnClick="btnResendOtp_Click" />
                <asp:LinkButton ID="lnkChangeNumber" runat="server" CssClass="btn btn-link"
                    CausesValidation="false" OnClick="lnkChangeNumber_Click">Use another number</asp:LinkButton>
            </div>
        </asp:Panel>

        <!-- STEP 3: Set New Password -->
        <asp:Panel ID="pnlStep3" runat="server" Visible="false" DefaultButton="btnResetPassword">
            <div class="form-group">
                <label class="form-label" for="<%= txtNewPassword.ClientID %>">New Password</label>
                <div class="input-with-toggle">
                    <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password"
                        MaxLength="100" placeholder="At least 6 characters" />
                    <button type="button" class="toggle-eye-btn" data-toggle-password="<%= txtNewPassword.ClientID %>">Show</button>
                </div>
                <div class="strength-meter">
                    <div class="strength-track"><div id="fpStrengthFill" class="strength-fill"></div></div>
                    <span id="fpStrengthLabel" class="strength-label"></span>
                </div>
                <asp:RequiredFieldValidator ID="rfvNewPass" runat="server" ControlToValidate="txtNewPassword"
                    ValidationGroup="FpStep3" ErrorMessage="New password is required." CssClass="val-error" Display="Dynamic" />
                <asp:RegularExpressionValidator ID="revNewPass" runat="server" ControlToValidate="txtNewPassword"
                    ValidationGroup="FpStep3" ValidationExpression="^.{6,100}$"
                    ErrorMessage="Password must be at least 6 characters." CssClass="val-error" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label class="form-label" for="<%= txtConfirmNewPassword.ClientID %>">Confirm New Password</label>
                <div class="input-with-toggle">
                    <asp:TextBox ID="txtConfirmNewPassword" runat="server" CssClass="form-control" TextMode="Password"
                        MaxLength="100" placeholder="Re-enter new password" />
                    <button type="button" class="toggle-eye-btn" data-toggle-password="<%= txtConfirmNewPassword.ClientID %>">Show</button>
                </div>
                <asp:RequiredFieldValidator ID="rfvConfirmNewPass" runat="server" ControlToValidate="txtConfirmNewPassword"
                    ValidationGroup="FpStep3" ErrorMessage="Please confirm your new password." CssClass="val-error" Display="Dynamic" />
                <asp:CompareValidator ID="cvNewPass" runat="server" ControlToValidate="txtConfirmNewPassword"
                    ControlToCompare="txtNewPassword" ValidationGroup="FpStep3"
                    ErrorMessage="Passwords do not match." CssClass="val-error" Display="Dynamic" />
            </div>

            <asp:Button ID="btnResetPassword" runat="server" Text="Update Password" CssClass="btn btn-primary"
                ValidationGroup="FpStep3" OnClick="btnResetPassword_Click" />
        </asp:Panel>

        <div class="card-footer-links">
            Remembered your password? <a href="Login.aspx">Back to Login</a>
        </div>
    </div>
</asp:Content>

<asp:Content ID="ScriptsC" ContentPlaceHolderID="ScriptsContent" runat="server">
    <script>
        if (window.bindPasswordStrength) {
            window.bindPasswordStrength("<%= txtNewPassword.ClientID %>", "fpStrengthFill", "fpStrengthLabel");
        }
        if (window.initOtpBoxes) {
            window.initOtpBoxes("fpOtpBoxes", "<%= txtOtp.ClientID %>");
        }
    </script>
</asp:Content>
