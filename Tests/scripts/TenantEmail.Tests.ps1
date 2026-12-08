Import-Module (Join-Path $PSScriptRoot 'common.psm1') -Force

Describe 'New-TenantEmail' {
    BeforeAll {
        [Diagnostics.CodeAnalysis.SuppressMessageAttribute('PSUseDeclaredVarsMoreThanAssignments', '', Justification = "used later in other blocks")]
        $testContext = Initialize-TestEnvironment -ModulePath 'Cli\Scripts\Email.psm1'
        function New-TestSettingsFile {
            param([Parameter(Mandatory = $true)]$Settings)
            $path = Join-Path $TestDrive 'settings.json'
            $Settings | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $path
            $path
        }
    }
    BeforeEach {
        $attachmentPath = Join-Path $TestDrive 'invoice.pdf'
        Set-Content -LiteralPath $attachmentPath -Value 'PDF test content'
        $settings = Get-Content -LiteralPath $testContext.SettingsPath -Raw | ConvertFrom-Json
        $result = New-TenantEmail -SettingsPath $testContext.SettingsPath -TenantCode '001JDOE' -AttachmentPath $attachmentPath
    }
    It 'Prepares an email for John Doe' {
        $result.To | Should -Be 'john.doe@giraffesdoexist.com'
        $result.AttachmentPath | Should -Be $attachmentPath
    }
    It 'Prepares an email for Bill Cooper using contactName' {
        $result = New-TenantEmail -SettingsPath $testContext.SettingsPath -TenantCode '002BCOO' -AttachmentPath $attachmentPath
        $result.To | Should -Be 'bill.cooper@giraffesdoexist.com'
        $result.Body | Should -Match '^Dear Sylvie Cooper,'
    }
    It 'Uses tenant name when contactName is not defined' {
        $result.Body | Should -Match '^Dear John Doe,'
    }
    It 'Joins email body lines using the platform newline' {
        $expected = @('Dear John Doe,', 'Please find your latest invoice attached.', 'Regards', 'Tevton') -join [Environment]::NewLine
        $result.Body | Should -Be $expected
    }
    It 'Formats template tokens in the subject' {
        $result.Subject | Should -Be 'Your garage rental invoice for Garage 1 adjacent to 10 Downing Street SW1A 2AA'
    }
    It 'Does not break attachment path' {
        $attachmentPath | Should -Exist
        $path = New-TestSettingsFile -Settings $settings
        $email = New-TenantEmail -SettingsPath $path -TenantCode '001JDOE' -AttachmentPath $attachmentPath
        $email.AttachmentPath | Should -Exist
        $uncPath = Get-UncPath -filePath $attachmentPath
        $email = New-TenantEmail -SettingsPath $path -TenantCode '001JDOE' -AttachmentPath $uncPath
        $email.AttachmentPath | Should -Exist
        $email.AttachmentPath | Should -Be $uncPath
        $attachment = [System.Net.Mail.Attachment]::new($email.AttachmentPath)
        try {
            $attachment.Name | Should -Be 'invoice.pdf'
        }
        finally {
            $attachment.Dispose()
        }
    }
    It 'Throws when tenant email address is missing' {
        $settings.tenants.'001JDOE'.email = ''
        $path = New-TestSettingsFile -Settings $settings
        { New-TenantEmail -SettingsPath $path -TenantCode '001JDOE' -AttachmentPath $attachmentPath } | Should -Throw -ExpectedMessage '*does not have an email address*'
    }
    It 'Throws when tenant account code is unknown' {
        { New-TenantEmail -SettingsPath $testContext.SettingsPath -TenantCode 'UNKNOWN' -AttachmentPath $attachmentPath } | Should -Throw -ExpectedMessage '*Unknown tenant account code*'
    }
    It 'Throws when attachment does not exist' {
        $missingPath = Join-Path $TestDrive 'missing.pdf'
        { New-TenantEmail -SettingsPath $testContext.SettingsPath -TenantCode '001JDOE' -AttachmentPath $missingPath } | Should -Throw -ExpectedMessage '*attachment*'
    }
    It 'Throws when attachment path is not a PDF file' {
        $invalidPath = Join-Path $TestDrive 'invoice.txt'
        Set-Content -LiteralPath $invalidPath -Value 'not a PDF'
        { New-TenantEmail -SettingsPath $testContext.SettingsPath -TenantCode '001JDOE' -AttachmentPath $invalidPath } | Should -Throw -ExpectedMessage '*PDF*'
    }
    It 'Throws when a template token is undefined' {
        $settings.email.body[0] = 'Dear {undefined_property},'
        $path = New-TestSettingsFile -Settings $settings
        { New-TenantEmail -SettingsPath $path -TenantCode '001JDOE' -AttachmentPath $attachmentPath } | Should -Throw -ExpectedMessage '*Undefined token value for {undefined_property}*'
    }
}
