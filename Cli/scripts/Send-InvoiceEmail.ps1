[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$TenantCode,
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$PdfPath,
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$SettingsPath
)
Import-Module (Join-Path $PSScriptRoot 'Email.psm1') -Force
Import-Module (Join-Path $PSScriptRoot 'Settings.psm1') -Force
$email = New-TenantEmail -SettingsPath $SettingsPath -TenantCode $TenantCode -AttachmentPath $PdfPath
$emailSettings = Get-EmailSettings -SettingsPath $SettingsPath
Send-TenantEmail -Email $email -EmailSettings $emailSettings
