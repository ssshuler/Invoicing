setlocal

if "%~1"=="" (
    echo Usage: "%~nx0" ^<account-code^>
    exit /b 2
)

powershell.exe -NoProfile -NonInteractive -ExecutionPolicy Bypass -File "%~dp0invoice.ps1" -Account "%~1" -SettingsPath "%~dp0settings.json"
exit /b %errorlevel%