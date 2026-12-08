Import-Module (Join-Path $PSScriptRoot 'common.psm1') -Force

Describe 'Get-EmailSettings' {
    BeforeAll {
        [Diagnostics.CodeAnalysis.SuppressMessageAttribute('PSUseDeclaredVarsMoreThanAssignments', '', Justification = "used later in other blocks")]
        $testContext = Initialize-TestEnvironment -ModulePath 'Cli\Scripts\Settings.psm1'
        function New-TestSettingsFile {
            param([Parameter(Mandatory = $true)]$Settings)
            $path = Join-Path $TestDrive 'settings.json'
            $Settings | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $path
            return $path
        }
    }

    BeforeEach {
        [Diagnostics.CodeAnalysis.SuppressMessageAttribute('PSUseDeclaredVarsMoreThanAssignments', '', Justification = "used later in other blocks")]
        $settings = Get-Content -LiteralPath $testContext.SettingsPath -Raw | ConvertFrom-Json
    }

    It 'Returns SMTP and email template settings' {
        $result = Get-EmailSettings -SettingsPath $testContext.SettingsPath
        $result.Host | Should -Be 'smtp.giraffesdoexist.com'
        $result.Port | Should -Be 587
        $result.User | Should -Be 'smtpuser'
        $result.Password | Should -Be 'smtppassword'
        $result.From | Should -Be 'rentals@tevton.com'
        $result.Subject | Should -Be 'Your garage rental invoice for {propertyAddress}'
        $result.Body | Should -HaveCount 4
    }
    It 'Uses port 587 when SMTP port is omitted' {
        $null = $settings.email.PSObject.Properties.Remove('port')
        $path = New-TestSettingsFile -Settings $settings
        (Get-EmailSettings -SettingsPath $path).Port | Should -Be 587
    }
    It 'Enables TLS by default' {
        (Get-EmailSettings -SettingsPath (New-TestSettingsFile -Settings $settings)).UseSsl | Should -BeTrue
    }
    It 'Allows explicitly disabling TLS' {
        $settings.email | Add-Member -MemberType NoteProperty -Name useSsl -Value $false -Force
        $settings.email.useSsl = $false
        $path = New-TestSettingsFile -Settings $settings
        (Get-EmailSettings -SettingsPath $path).UseSsl | Should -BeFalse
    }
    It 'Throws when a required SMTP setting is missing' -TestCases @(
        @{ Property = 'host'; Expected = 'email.host' },
        @{ Property = 'user'; Expected = 'email.user' },
        @{ Property = 'password'; Expected = 'email.password' },
        @{ Property = 'from'; Expected = 'email.from' },
        @{ Property = 'body'; Expected = 'email.body' },
        @{ Property = 'subject'; Expected = 'email.subject' }
    ) {
        param($Property, $Expected)
        $settings = Get-Content -LiteralPath $testContext.SettingsPath -Raw | ConvertFrom-Json
        $null = $settings.email.PSObject.Properties.Remove($Property)
        $path = New-TestSettingsFile -Settings $settings
        { Get-EmailSettings -SettingsPath $path } | Should -Throw -ExpectedMessage "*$Expected*"
    }
    It 'Throws when the email section is missing' {
        $null = $settings.PSObject.Properties.Remove('email')
        $path = New-TestSettingsFile -Settings $settings
        { Get-EmailSettings -SettingsPath $path } | Should -Throw -ExpectedMessage '*email section*'
    }
    It 'Throws when the email body is empty' {
        $settings.email.body = @()
        $path = New-TestSettingsFile -Settings $settings
        { Get-EmailSettings -SettingsPath $path } | Should -Throw -ExpectedMessage '*email.body*'
    }
    It 'Throws when SMTP port is outside the valid range' {
        $settings.email.port = 70000
        $path = New-TestSettingsFile -Settings $settings
        { Get-EmailSettings -SettingsPath $path } | Should -Throw -ExpectedMessage '*port*'
    }
    It 'Throws when sender address is invalid' {
        $settings.email.from = 'not-an-email-address'
        $path = New-TestSettingsFile -Settings $settings
        { Get-EmailSettings -SettingsPath $path } | Should -Throw -ExpectedMessage '*from*'
    }
}
