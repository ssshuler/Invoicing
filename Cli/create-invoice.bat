@echo off
set ACCOUNT=003BAL
set TENANT_EMAIL=bill.cooper@giraffesdoexist.com
set OUT=%TEMP%\invoice-%ACCOUNT%.txt
giraffesdoexist.tevton.Invoicing.Cli.exe --account %ACCOUNT% > "%OUT%"
if errorlevel 1 exit /b 1
set /p PDF=<"%OUT%"
powershell -NoProfile -Command "Send-MailMessage -From 'rentals@tevton.com' -To '%TENANT_EMAIL%' -Subject 'Invoice' -Body 'Please find your invoice attached.' -Attachments '%PDF%' -SmtpServer 'smtp.example.com' -Port 587 -UseSsl -Credential (Import-Clixml '%USERPROFILE%\smtp-cred.xml')"
exit /b %errorlevel%