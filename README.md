# ASP.NET Web Forms SMS OTP Module (C# / .NET Framework 4.8)

A complete, zero-cost, zero-NuGet **Mobile SMS OTP** authentication module for **Classic ASP.NET Web Forms (`.aspx` / `.aspx.cs`)** with **SQL Server / LocalDB** support for:

- **User Registration with Mobile SMS OTP** (`Register.aspx`)
- **Forgot Password Reset with Mobile SMS OTP** (`ForgotPassword.aspx`)
- **Mobile + Password Login** (`Login.aspx`)
- **Protected User Dashboard** (`Dashboard.aspx`)

## Free SMS Modes Included (No Payment / No Credit Card Required)

1. **`Simulator` (Default - Instant Local Testing)**
   - Works immediately with zero external setup.
   - Logs every generated OTP message to `App_Data/DevSmsLog.txt` and displays a Dev Mode preview banner on the screen (`ShowDevOtpOnScreen="true"`).
2. **`Textbee` (Free Real SMS via Your Android Phone + SIM)**
   - Uses [Textbee](https://textbee.dev) to send real SMS messages through your own Android phone's SIM card (free tier, no credit card).
   - Setup steps:
     1. Create a free account at `https://textbee.dev`.
     2. Install the Textbee Android app on your Android phone and link your device.
     3. Copy your **API Key** (and optionally **Device ID**) from the Textbee dashboard.
     4. Update `Web.config`:
        ```xml
        <add key="SmsMode" value="Textbee" />
        <add key="ShowDevOtpOnScreen" value="false" />
        <add key="TextbeeApiKey" value="YOUR_TEXTBEE_API_KEY" />
        <add key="TextbeeDeviceId" value="YOUR_DEVICE_ID_OPTIONAL" />
        ```

## Database Setup (SQL Server / LocalDB)

By default, `Web.config` points to `(LocalDB)\MSSQLLocalDB` with database `OtpAuthDb`.
- `Global.asax` and `App_Code/Data/DatabaseHelper.cs` automatically create `OtpAuthDb` and the `dbo.Users` / `dbo.OtpRequests` tables on first run if they don't exist yet.
- You can also run `Database/Schema.sql` manually in SQL Server Management Studio (SSMS) if using full SQL Server or SQL Express, and update `OtpDbConnection` in `Web.config`.

## How to Run

### Option 1: Visual Studio
1. Open Visual Studio -> **File** -> **Open** -> **Web Site...** and select this folder.
2. Press **F5** or **Ctrl+F5** to launch.

### Option 2: IIS Express (Command Line)
```powershell
& "C:\Program Files\IIS Express\iisexpress.exe" /path:"c:\Users\Radhe\Desktop\project ideas" /port:5080
```
Then open `http://localhost:5080/Register.aspx` in your browser.

## Security Features Built In
- Cryptographically random 6-digit OTPs (`RNGCryptoServiceProvider` with unbiased sampling)
- Salted SHA-256 OTP storage (plaintext OTPs are never saved in SQL Server)
- 5-minute OTP expiration, 60-second resend cooldown, max 5 wrong attempts per OTP, and hourly request throttling
- PBKDF2 (`Rfc2898DeriveBytes` SHA-256, 100,000 iterations) password hashing
- `Session`-backed pending registration/reset state (plaintext passwords never stored in `ViewState` or `Session`)
