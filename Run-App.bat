@echo off
setlocal
echo Starting SQL Server LocalDB (if installed)...
where sqllocaldb >nul 2>&1
if %ERRORLEVEL%==0 (
    sqllocaldb start MSSQLLocalDB >nul 2>&1
)

set "IISEXPRESS=C:\Program Files\IIS Express\iisexpress.exe"
if not exist "%IISEXPRESS%" (
    set "IISEXPRESS=C:\Program Files (x86)\IIS Express\iisexpress.exe"
)

if not exist "%IISEXPRESS%" (
    echo ERROR: IIS Express was not found. Please open this folder as a Web Site in Visual Studio.
    pause
    exit /b 1
)

echo Opening http://localhost:5080/Default.aspx in your browser...
start "" "http://localhost:5080/Default.aspx"
echo Running IIS Express for "%~dp0" on port 5080 (Close this window to stop the server)...
"%IISEXPRESS%" /path:"%~dp0." /port:5080
