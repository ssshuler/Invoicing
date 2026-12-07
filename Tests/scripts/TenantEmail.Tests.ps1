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
    $settingsModulePath = Join-Path $repositoryRoot 'Cli\Scripts\Settings.psm1'
    $emailModulePath = Join-Path $repositoryRoot 'Cli\Scripts\Email.psm1'
    if (Test-Path $settingsModulePath) {
        Import-Module $settingsModulePath -Force
    }
    if (Test-Path $emailModulePath) {
        Import-Module $emailModulePath -Force
    }
}

Describe 'New-TenantEmail' {
    BeforeEach {
        $attachmentPath = Join-Path $TestDrive 'invoice.pdf'
        Set-Content -LiteralPath $attachmentPath -Value 'PDF test content'
    }
    It 'Prepares an email for John Doe' {
        $result = New-TenantEmail -SettingsPath $settingsPath -TenantCode '001JDOE' -AttachmentPath $attachmentPath
        $result.To | Should -Be 'john.doe@giraffesdoexist.com'
        $result.Subject | Should -Be 'Your garage rental invoice'
        $result.AttachmentPath | Should -Be $attachmentPath
    }
    It 'Prepares an email for Bill Cooper using contact_name' {
        $result = New-TenantEmail -SettingsPath $settingsPath -TenantCode '002BCOO' -AttachmentPath $attachmentPath
        $result.To | Should -Be 'bill.cooper@giraffesdoexist.com'
        $result.Body | Should -Match '^Dear Sylvie Cooper,'
    }
    It 'Uses tenant name when contact_name is not defined' {
        $result = New-TenantEmail -SettingsPath $settingsPath -TenantCode '001JDOE' -AttachmentPath $attachmentPath
        $result.Body | Should -Match '^Dear John Doe,'
    }
    It 'Joins email body lines using the platform newline' {
        $result = New-TenantEmail -SettingsPath $settingsPath -TenantCode '001JDOE' -AttachmentPath $attachmentPath
        $expected = @('Dear John Doe,', 'Please find your latest invoice attached.', 'Regards', 'Tevton') -join [Environment]::NewLine
        $result.Body | Should -Be $expected
    }
    It 'Formats template tokens in the subject' {
        $settings = Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json
        $settings.email.emailTemplate.subject = 'Invoice for {name}'
        $temporarySettingsPath = Join-Path $TestDrive 'settings.json'
        $settings | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $temporarySettingsPath
        $result = New-TenantEmail -SettingsPath $temporarySettingsPath -TenantCode '001JDOE' -AttachmentPath $attachmentPath
        $result.Subject | Should -Be 'Invoice for John Doe'
    }
    It 'Throws when tenant email address is missing' {
        $settings = Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json
        $settings.tenants.'001JDOE'.email = ''
        $temporarySettingsPath = Join-Path $TestDrive 'settings.json'
        $settings | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $temporarySettingsPath
        { New-TenantEmail -SettingsPath $temporarySettingsPath -TenantCode '001JDOE' -AttachmentPath $attachmentPath } | Should -Throw -ExpectedMessage '*does not have an email address*'
    }
    It 'Throws when tenant account code is unknown' {
        { New-TenantEmail -SettingsPath $settingsPath -TenantCode 'UNKNOWN' -AttachmentPath $attachmentPath } | Should -Throw -ExpectedMessage '*Unknown tenant account code*'
    }
    It 'Throws when attachment does not exist' {
        $missingPath = Join-Path $TestDrive 'missing.pdf'
        { New-TenantEmail -SettingsPath $settingsPath -TenantCode '001JDOE' -AttachmentPath $missingPath } | Should -Throw -ExpectedMessage '*attachment*'
    }
    It 'Throws when attachment path is not a PDF file' {
        $invalidPath = Join-Path $TestDrive 'invoice.txt'
        Set-Content -LiteralPath $invalidPath -Value 'not a PDF'
        { New-TenantEmail -SettingsPath $settingsPath -TenantCode '001JDOE' -AttachmentPath $invalidPath } | Should -Throw -ExpectedMessage '*PDF*'
    }
    It 'Throws when a template token is undefined' {
        $settings = Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json
        $settings.email.emailTemplate.body[0] = 'Dear {undefined_property},'
        $temporarySettingsPath = Join-Path $TestDrive 'settings.json'
        $settings | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $temporarySettingsPath
        { New-TenantEmail -SettingsPath $temporarySettingsPath -TenantCode '001JDOE' -AttachmentPath $attachmentPath } | Should -Throw -ExpectedMessage '*Undefined token value for {undefined_property}*'
    }
}
