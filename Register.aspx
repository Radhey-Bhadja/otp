<%@ Page Title="Register" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Register.aspx.cs" Inherits="Register" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Register</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="auth-card">
        <div class="card-header">
            <div class="card-icon" aria-hidden="true">
                <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">
                    <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"></path>
                    <circle cx="9" cy="7" r="4"></circle>
                    <line x1="19" y1="8" x2="19" y2="14"></line>
                    <line x1="22" y1="11" x2="16" y2="11"></line>
                </svg>
            </div>
            <div>
                <h1 class="card-title">Create Account</h1>
                <p class="card-subtitle">Verify your mobile number via SMS OTP to register.</p>
            </div>
        </div>

        <div class="stepper">
            <div id="step1Pill" runat="server" class="step-pill active">1. Your Details</div>
            <div id="step2Pill" runat="server" class="step-pill">2. Verify SMS OTP</div>
        </div>

        <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert">
            <asp:Label ID="lblAlert" runat="server" />
        </asp:Panel>

        <!-- STEP 1: User Details & Send OTP -->
        <asp:Panel ID="pnlStep1" runat="server" DefaultButton="btnSendOtp">
            <div class="form-group">
                <label class="form-label" for="<%= txtFullName.ClientID %>">Full Name</label>
                <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g. Radhey Bhadja" />
                <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName"
                    ValidationGroup="RegStep1" ErrorMessage="Full name is required." CssClass="val-error" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label class="form-label" for="<%= txtPhone.ClientID %>">Mobile Number</label>
                <div class="phone-row">
                    <asp:DropDownList ID="ddlCountryCode" runat="server" CssClass="form-control phone-cc" />
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" MaxLength="15"
                        data-digits-only="true" placeholder="9876543210" />
                </div>
                <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone"
                    ValidationGroup="RegStep1" ErrorMessage="Mobile number is required." CssClass="val-error" Display="Dynamic" />
                <asp:RegularExpressionValidator ID="revPhone" runat="server" ControlToValidate="txtPhone"
                    ValidationGroup="RegStep1" ValidationExpression="^\d{7,15}$"
                    ErrorMessage="Enter 7 to 15 digits without spaces." CssClass="val-error" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label class="form-label" for="<%= txtPassword.ClientID %>">Password</label>
                <div class="input-with-toggle">
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password"
                        MaxLength="100" placeholder="At least 6 characters" />
                    <button type="button" class="toggle-eye-btn" data-toggle-password="<%= txtPassword.ClientID %>">Show</button>
                </div>
                <div class="strength-meter">
                    <div class="strength-track"><div id="regStrengthFill" class="strength-fill"></div></div>
                    <span id="regStrengthLabel" class="strength-label"></span>
                </div>
                <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                    ValidationGroup="RegStep1" ErrorMessage="Password is required." CssClass="val-error" Display="Dynamic" />
                <asp:RegularExpressionValidator ID="revPassword" runat="server" ControlToValidate="txtPassword"
                    ValidationGroup="RegStep1" ValidationExpression="^.{6,100}$"
                    ErrorMessage="Password must be at least 6 characters." CssClass="val-error" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label class="form-label" for="<%= txtConfirmPassword.ClientID %>">Confirm Password</label>
                <div class="input-with-toggle">
                    <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password"
                        MaxLength="100" placeholder="Re-enter your password" />
                    <button type="button" class="toggle-eye-btn" data-toggle-password="<%= txtConfirmPassword.ClientID %>">Show</button>
                </div>
                <asp:RequiredFieldValidator ID="rfvConfirm" runat="server" ControlToValidate="txtConfirmPassword"
                    ValidationGroup="RegStep1" ErrorMessage="Please confirm your password." CssClass="val-error" Display="Dynamic" />
                <asp:CompareValidator ID="cvPassword" runat="server" ControlToValidate="txtConfirmPassword"
                    ControlToCompare="txtPassword" ValidationGroup="RegStep1"
                    ErrorMessage="Passwords do not match." CssClass="val-error" Display="Dynamic" />
            </div>

            <asp:Button ID="btnSendOtp" runat="server" Text="Send Verification OTP" CssClass="btn btn-primary"
                ValidationGroup="RegStep1" OnClick="btnSendOtp_Click" />
        </asp:Panel>

        <!-- STEP 2: Verify OTP -->
        <asp:Panel ID="pnlStep2" runat="server" Visible="false" DefaultButton="btnVerifyOtp">
            <p class="card-subtitle" style="margin-bottom: 14px;">
                Enter the 6-digit SMS code sent to <strong><asp:Literal ID="litMaskedPhone" runat="server" /></strong>
            </p>

            <asp:Panel ID="pnlDevOtp" runat="server" Visible="false" CssClass="sms-phone-preview">
                <div class="sms-phone-header">
                    <span>Simulator SMS Preview</span>
                    <span>Messages &bull; Now</span>
                </div>
                <div class="sms-phone-body">
                    <div class="sms-phone-text">
                        Your verification OTP is <asp:Label ID="lblDevOtp" runat="server" CssClass="dev-otp-code" />
                    </div>
                    <button type="button" class="btn-autofill" onclick="window.autoFillDevOtp(document.getElementById('<%= lblDevOtp.ClientID %>').innerText)">
                        Auto-Fill OTP
                    </button>
                </div>
            </asp:Panel>

            <div class="form-group">
                <label class="form-label">Enter 6-Digit OTP</label>
                <div id="regOtpBoxes" class="otp-boxes" aria-label="6-digit OTP input">
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-digit" autocomplete="one-time-code" aria-label="Digit 1" />
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-digit" aria-label="Digit 2" />
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-digit" aria-label="Digit 3" />
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-digit" aria-label="Digit 4" />
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-digit" aria-label="Digit 5" />
                    <input type="text" inputmode="numeric" maxlength="1" class="otp-digit" aria-label="Digit 6" />
                </div>
                <asp:TextBox ID="txtOtp" runat="server" CssClass="otp-hidden-input" MaxLength="6" />
                <asp:RequiredFieldValidator ID="rfvOtp" runat="server" ControlToValidate="txtOtp"
                    ValidationGroup="RegStep2" ErrorMessage="Please enter the 6-digit OTP." CssClass="val-error" Display="Dynamic" />
                <asp:RegularExpressionValidator ID="revOtp" runat="server" ControlToValidate="txtOtp"
                    ValidationGroup="RegStep2" ValidationExpression="^\d{6}$"
                    ErrorMessage="OTP must be exactly 6 digits." CssClass="val-error" Display="Dynamic" />
            </div>

            <asp:Button ID="btnVerifyOtp" runat="server" Text="Verify &amp; Create Account" CssClass="btn btn-primary"
                ValidationGroup="RegStep2" OnClick="btnVerifyOtp_Click" />

            <div class="btn-row">
                <asp:Button ID="btnResendOtp" runat="server" Text="Resend OTP" CssClass="btn btn-secondary"
                    CausesValidation="false" OnClick="btnResendOtp_Click" />
                <asp:LinkButton ID="lnkChangeNumber" runat="server" CssClass="btn btn-link"
                    CausesValidation="false" OnClick="lnkChangeNumber_Click">Change mobile number</asp:LinkButton>
            </div>
        </asp:Panel>

        <div class="card-footer-links">
            Already have an account? <a href="Login.aspx">Login here</a>
        </div>
    </div>
</asp:Content>

<asp:Content ID="ScriptsC" ContentPlaceHolderID="ScriptsContent" runat="server">
    <script>
        if (window.bindPasswordStrength) {
            window.bindPasswordStrength("<%= txtPassword.ClientID %>", "regStrengthFill", "regStrengthLabel");
        }
        if (window.initOtpBoxes) {
            window.initOtpBoxes("regOtpBoxes", "<%= txtOtp.ClientID %>");
        }
    </script>
</asp:Content>
