BeforeAll {
    $repositoryRoot = $PSScriptRoot
    while (-not (Test-Path (Join-Path $repositoryRoot 'Invoicing.slnx'))) {
        $parent = Split-Path $repositoryRoot -Parent
        if ($parent -eq $repositoryRoot) {
            throw 'Could not locate repository root.'
        }
        $repositoryRoot = $parent
    }
    $settingsPath = Join-Path $repositoryRoot 'Tests\fixtures\settings.json'
    $modulePath = Join-Path $repositoryRoot 'Cli\Scripts\Settings.psm1'
    if (Test-Path $modulePath) {
        Import-Module $modulePath -Force
    }
    function New-TestSettingsFile {
        param([Parameter(Mandatory = $true)]$Settings)
        $path = Join-Path $TestDrive 'settings.json'
        $Settings | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $path
        return $path
    }
}

Describe 'Get-EmailSettings' {
    It 'Returns SMTP and email template settings' {
        $result = Get-EmailSettings -SettingsPath $settingsPath
        $result.Host | Should -Be 'smtp.giraffesdoexist.com'
        $result.Port | Should -Be 587
        $result.User | Should -Be 'smtpuser'
        $result.Password | Should -Be 'smtppassword'
        $result.From | Should -Be 'rentals@tevton.com'
        $result.EmailTemplate.Subject | Should -Be 'Your garage rental invoice'
        $result.EmailTemplate.Body | Should -HaveCount 4
    }
    It 'Uses port 587 when SMTP port is omitted' {
        $settings = Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json
        $null = $settings.email.PSObject.Properties.Remove('port')
        $path = New-TestSettingsFile -Settings $settings
        (Get-EmailSettings -SettingsPath $path).Port | Should -Be 587
    }
    It 'Enables TLS by default' {
        $settings = Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json
        (Get-EmailSettings -SettingsPath (New-TestSettingsFile -Settings $settings)).UseSsl | Should -BeTrue
    }
    It 'Allows explicitly disabling TLS' {
        $settings = Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json
        $settings.email.useSsl = $false
        $path = New-TestSettingsFile -Settings $settings
        (Get-EmailSettings -SettingsPath $path).UseSsl | Should -BeFalse
    }
    It 'Throws when a required SMTP setting is missing' -TestCases @(
        @{ Property = 'host'; Expected = 'email.host' },
        @{ Property = 'user'; Expected = 'email.user' },
        @{ Property = 'password'; Expected = 'email.password' },
        @{ Property = 'from'; Expected = 'email.from' }
    ) {
        param($Property, $Expected)
        $settings = Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json
        $null = $settings.email.PSObject.Properties.Remove($Property)
        $path = New-TestSettingsFile -Settings $settings
        { Get-EmailSettings -SettingsPath $path } | Should -Throw -ExpectedMessage "*$Expected*"
    }
    It 'Throws when the email section is missing' {
        $settings = Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json
        $null = $settings.PSObject.Properties.Remove('email')
        $path = New-TestSettingsFile -Settings $settings
        { Get-EmailSettings -SettingsPath $path } | Should -Throw -ExpectedMessage '*email section*'
    }
    It 'Throws when the email template is missing' {
        $settings = Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json
        $null = $settings.email.PSObject.Properties.Remove('emailTemplate')
        $path = New-TestSettingsFile -Settings $settings
        { Get-EmailSettings -SettingsPath $path } | Should -Throw -ExpectedMessage '*email.emailTemplate*'
    }
    It 'Throws when the email subject is missing' {
        $settings = Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json
        $null = $settings.email.emailTemplate.PSObject.Properties.Remove('subject')
        $path = New-TestSettingsFile -Settings $settings
        { Get-EmailSettings -SettingsPath $path } | Should -Throw -ExpectedMessage '*email.emailTemplate.subject*'
    }
    It 'Throws when the email body is missing' {
        $settings = Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json
        $null = $settings.email.emailTemplate.PSObject.Properties.Remove('body')
        $path = New-TestSettingsFile -Settings $settings
        { Get-EmailSettings -SettingsPath $path } | Should -Throw -ExpectedMessage '*email.emailTemplate.body*'
    }
    It 'Throws when the email body is empty' {
        $settings = Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json
        $settings.email.emailTemplate.body = @()
        $path = New-TestSettingsFile -Settings $settings
        { Get-EmailSettings -SettingsPath $path } | Should -Throw -ExpectedMessage '*email.emailTemplate.body*'
    }
    It 'Throws when SMTP port is outside the valid range' {
        $settings = Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json
        $settings.email.port = 70000
        $path = New-TestSettingsFile -Settings $settings
        { Get-EmailSettings -SettingsPath $path } | Should -Throw -ExpectedMessage '*port*'
    }
    It 'Throws when sender address is invalid' {
        $settings = Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json
        $settings.email.from = 'not-an-email-address'
        $path = New-TestSettingsFile -Settings $settings
        { Get-EmailSettings -SettingsPath $path } | Should -Throw -ExpectedMessage '*from*'
    }
}
