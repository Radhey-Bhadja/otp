# PulseAuth — ASP.NET Web Forms SMS OTP Module (C# / .NET Framework 4.8)

A complete, zero-cost, zero-NuGet **Mobile SMS OTP** authentication module for **Classic ASP.NET Web Forms (`.aspx` / `.aspx.cs`)** with modern UI, **SQL Server / LocalDB** support (with automatic local JSON store fallback if SQL Server is not running), and free SMS delivery.

## Features Included
- **User Registration with Mobile SMS OTP** (`Register.aspx`) — 2-step flow with 6-box segmented OTP input, password strength meter, show/hide toggle, and 60s resend countdown.
- **Forgot Password Reset with Mobile SMS OTP** (`ForgotPassword.aspx`) — 3-step verified OTP reset flow.
- **Mobile + Password Login** (`Login.aspx`) & **Protected Dashboard** (`Dashboard.aspx`).
- **Built-in SMS Setup & Live Test Console** (`SmsSetup.aspx`, localhost-only) — Configure Simulator vs Textbee directly from the UI and send a 1-click test SMS.
- **One-Click Windows Launcher** (`Run-App.bat`) — Starts LocalDB + IIS Express and opens the app in your browser.

## Free SMS Modes (No Payment / No Credit Card Required)

1. **`Simulator` (Default — Works Immediately)**
   - Shows a realistic **Simulator SMS Preview** card with a 1-click **Auto-Fill OTP** button and logs messages to `App_Data/DevSmsLog.txt`.
2. **`Textbee` (Free Real SMS via Your Android Phone + SIM)**
   - Create a free account at [textbee.dev](https://textbee.dev), install the Textbee Android app, and copy your **API Key** (and optional **Device ID**).
   - Open `SmsSetup.aspx` (or edit `Web.config`) to switch `SmsMode` to `Textbee`, paste your key, and test sending real SMS immediately.

## How to Run

### Easiest Way (Windows)
Double-click **`Run-App.bat`** — it launches IIS Express on `http://localhost:5080` and opens `Default.aspx` in your browser.

### Visual Studio
1. Open Visual Studio -> **File** -> **Open** -> **Web Site...** and select this folder.
2. Press **F5** or **Ctrl+F5**.

## Storage (`StorageMode` in `Web.config`)
- **`Auto` (default):** Automatically uses SQL Server / `(LocalDB)\MSSQLLocalDB` (`OtpAuthDb`) when reachable, and seamlessly falls back to `App_Data/OtpAuthStore.json` if SQL Server is unavailable.
- **`SqlServer`:** Strictly uses SQL Server / LocalDB (`Database/Schema.sql`).
- **`JsonFile`:** Stores users and OTPs locally in `App_Data/OtpAuthStore.json` without SQL Server.
