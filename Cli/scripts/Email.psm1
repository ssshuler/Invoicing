Import-Module (Join-Path $PSScriptRoot 'Settings.psm1') -Force

function New-TenantEmail {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$SettingsPath,
        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$TenantCode,
        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$AttachmentPath
    )
    if (-not (Test-Path -LiteralPath $AttachmentPath -PathType Leaf)) {
        throw "Email attachment '$AttachmentPath' does not exist."
    }
    if ([System.IO.Path]::GetExtension($AttachmentPath) -ine '.pdf') {
        throw "Email attachment '$AttachmentPath' must be a PDF file."
    }
    $emailSettings = Get-EmailSettings -SettingsPath $SettingsPath
    $tenantName = Get-TenantProperty -SettingsPath $SettingsPath -TenantCode $TenantCode -PropertyName 'name'
    $contactName = Get-TenantProperty -SettingsPath $SettingsPath -TenantCode $TenantCode -PropertyName 'contact_name'
    $tenantValues = @{ name = $tenantName }
    if (-not [string]::IsNullOrWhiteSpace($contactName)) {
        $tenantValues.contact_name = $contactName
    }
    $body = @($emailSettings.Body | ForEach-Object { Format-Template -Template $_ -Values $tenantValues }) -join [Environment]::NewLine
    [PSCustomObject]@{
        To = Get-TenantEmail -SettingsPath $SettingsPath -TenantCode $TenantCode
        Subject = Format-Template -Template $emailSettings.Subject -Values $tenantValues
        Body = $body
        AttachmentPath = (Resolve-Path -LiteralPath $AttachmentPath).Path
    }
}

function Send-TenantEmail {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory = $true)]
        [ValidateNotNull()]
        [PSCustomObject]$Email,
        [Parameter(Mandatory = $true)]
        [ValidateNotNull()]
        [PSCustomObject]$EmailSettings
    )
    if (-not (Test-Path -LiteralPath $Email.AttachmentPath -PathType Leaf)) {
        throw "Email attachment '$($Email.AttachmentPath)' does not exist."
    }
    $securePassword = ConvertTo-SecureString $EmailSettings.Password -AsPlainText -Force
    $credential = [System.Management.Automation.PSCredential]::new($EmailSettings.User, $securePassword)
    Send-SmtpMessage -From $EmailSettings.From -SmtpHost $EmailSettings.Host -SmtpPort $EmailSettings.Port -Credential $credential -UseSsl $EmailSettings.UseSsl -Email $Email
}

function Send-SmtpMessage {
    param(
        [string]$From,
        [string]$SmtpHost,
        [int]$SmtpPort,
        [System.Management.Automation.PSCredential]$Credential,
        [bool]$UseSsl,
        [PSCustomObject]$Email
    )
    $message = [System.Net.Mail.MailMessage]::new($From, $Email.To)
    $message.Subject = $Email.Subject
    $message.Body = $Email.Body
    $client = [System.Net.Mail.SmtpClient]::new($SmtpHost, $SmtpPort)
    try {
        $client.Credentials = $Credential.GetNetworkCredential()
        $client.EnableSsl = $UseSsl
        $message.Attachments.Add([System.Net.Mail.Attachment]::new($Email.AttachmentPath)) | Out-Null
        $client.Send($message)
    }
    finally {
        $message.Dispose()
        $client.Dispose()
    }
}

Export-ModuleMember -Function New-TenantEmail, Send-TenantEmail
