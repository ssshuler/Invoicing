function Get-Settings {
    param (
        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$SettingsPath
    )
    Get-Content -LiteralPath $SettingsPath -Raw -ErrorAction Stop | ConvertFrom-Json -ErrorAction Stop
}

function Get-TenantProperties {
    param (
        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$SettingsPath,
        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$TenantCode
    )
    $settings = Get-Settings -SettingsPath $SettingsPath
    if ($null -eq $settings.tenants) {
        throw "Settings file '$SettingsPath' does not contain a tenants section."
    }
    $tenantProperties = $settings.tenants.PSObject.Properties[$TenantCode]
    if ($null -eq $tenantProperties) {
        throw "Unknown tenant account code '$TenantCode'."
    }
    return $tenantProperties.Value
}

function Get-TenantProperty {
    param (
        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$SettingsPath,
        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$TenantCode,
        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$PropertyName
    )
    $tenantProperties = Get-TenantProperties -SettingsPath $SettingsPath -TenantCode $TenantCode
    $result = $tenantProperties.$PropertyName
    return [string]$result
}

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
    $result = Get-TenantProperty -SettingsPath $SettingsPath -TenantCode $TenantCode -PropertyName 'email'
    if ([string]::IsNullOrWhiteSpace($result)) {
        throw "Tenant account code '$TenantCode' does not have an email address configured."
    }
    return [string]$result
}

function Format-Template {
    [CmdletBinding()]
    param (
        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$Template,
        [Parameter(Mandatory = $true)]
        [ValidateNotNull()]
        $Values
    )
    $pattern = '\{([^{}]+)\}'
    $evaluator = [System.Text.RegularExpressions.MatchEvaluator] {
        param($match)
        $token = $match.Groups[1].Value
        $escapedDoubleQuote = [guid]::NewGuid().ToString('N')
        $escapedSingleQuote = [guid]::NewGuid().ToString('N')
        $questionMark = [guid]::NewGuid().ToString('N')
        $protectedToken = $token.Replace('\"', $escapedDoubleQuote).Replace("\'", $escapedSingleQuote)
        $protectedToken = [regex]::Replace($protectedToken, '(["''])(.*?)\1', {
                param($literalMatch)
                return $literalMatch.Value.Replace('?', $questionMark)
            })
        $candidates = $protectedToken -split '\?'
        foreach ($candidate in $candidates) {
            $candidate = $candidate.Replace($questionMark, '?').Replace($escapedDoubleQuote, '"').Replace($escapedSingleQuote, "'")
            if ($candidate.Length -ge 2 -and (($candidate.StartsWith('"') -and $candidate.EndsWith('"')) -or ($candidate.StartsWith("'") -and $candidate.EndsWith("'")))) {
                return $candidate.Substring(1, $candidate.Length - 2)
            }
            $property = $null
            if ($Values -is [System.Collections.IDictionary]) {
                if ($Values.Contains($candidate)) {
                    return [string]$Values[$candidate]
                }
            }
            else {
                $property = $Values.PSObject.Properties[$candidate]
                if ($null -ne $property) {
                    return [string]$property.Value
                }
            }
        }
        throw "Undefined token value for {$token}."
    }
    return [System.Text.RegularExpressions.Regex]::Replace($Template, $pattern, $evaluator)
}

function Get-EmailSettings {
    param (
        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$SettingsPath
    )
    $settings = (Get-Settings -SettingsPath $SettingsPath).email
    if ($null -eq $settings) {
        throw "Settings file '$SettingsPath' does not contain an email section."
    }
    $port = if ($null -ne $settings.port ) { $settings.port } else { 587 }
    if ($port -lt 1 -or $port -gt 65535) {
        throw "email.port value '$port' is outside the valid range (1-65535)."
    }
    $useSsl = if ($null -ne $settings.usessl ) { $settings.usessl } else { $true }
    if(!$settings.host){
        throw "email.host value is empty"
    }
    if (!$settings.user) {
        throw "email.user value is empty"
    }
    if (!$settings.password) {
        throw "email.password value is empty"
    }
    try {
        $address = [System.Net.Mail.MailAddress]::new($settings.from)
        if ($address.Address -ne $settings.from) {
            throw "Invalid email address."
        }
    } catch {
        throw "email.from value '$($settings.from)' is not a valid email address."
    }
    if (!$settings.subject) {
        throw "email.subject value is empty"
    }
    if (!$settings.body) {
        throw "email.body value is empty"
    }
    [PSCustomObject]@{
        Host = $settings.host
        Port = $port
        User = $settings.user
        From = $settings.from
        Password = $settings.password
        Subject = $settings.subject
        Body = $settings.body
        UseSsl = $useSsl
    }
}

Export-ModuleMember -Function Get-TenantEmail, Get-TenantProperty, Get-TenantProperties, Format-Template, Get-EmailSettings