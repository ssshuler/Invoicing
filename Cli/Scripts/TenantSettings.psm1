function Get-TenantEmail {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$SettingsPath,
        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$TenantCode
    )
    $settings = Get-Content -LiteralPath $SettingsPath -Raw -ErrorAction Stop | ConvertFrom-Json -ErrorAction Stop
    if ($null -eq $settings.tenants) {
        throw "Settings file '$SettingsPath' does not contain a tenants section."
    }
    $tenantProperty = $settings.tenants.PSObject.Properties[$TenantCode]
    if ($null -eq $tenantProperty) {
        throw "Unknown tenant account code '$TenantCode'."
    }
    $email = $tenantProperty.Value.email
    if ([string]::IsNullOrWhiteSpace($email)) {
        throw "Tenant account code '$TenantCode' does not have an email address configured."
    }
    return [string]$email
}

Export-ModuleMember -Function Get-TenantEmail
