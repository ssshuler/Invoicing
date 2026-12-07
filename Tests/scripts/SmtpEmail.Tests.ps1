BeforeAll {
    $repositoryRoot = $PSScriptRoot
    while (-not (Test-Path (Join-Path $repositoryRoot 'Invoicing.slnx'))) {
        $parent = Split-Path $repositoryRoot -Parent
        if ($parent -eq $repositoryRoot) {
            throw 'Could not locate repository root.'
        }
        $repositoryRoot = $parent
    }
    $emailModulePath = Join-Path $repositoryRoot 'Cli\Scripts\Email.psm1'
    if (Test-Path $emailModulePath) {
        Import-Module $emailModulePath -Force
    }
}

Describe 'Send-TenantEmail' {
    BeforeEach {
        $attachmentPath = Join-Path $TestDrive 'invoice.pdf'
        Set-Content -LiteralPath $attachmentPath -Value 'PDF test content'
        $email = [PSCustomObject]@{
            To = 'john.doe@giraffesdoexist.com'
            Subject = 'Your garage rental invoice'
            Body = 'Dear John Doe,'
            AttachmentPath = $attachmentPath
        }
        $emailSettings = [PSCustomObject]@{
            From = 'rentals@tevton.com'
            Host = 'smtp.giraffesdoexist.com'
            Port = 587
            User = 'smtpuser'
            Password = 'smtppassword'
            UseSsl = $true
        }
    }
    It 'Sends the prepared email using configured SMTP settings' {
        Mock -CommandName Send-SmtpMessage -ModuleName Email -MockWith {}
        Send-TenantEmail -Email $email -EmailSettings $emailSettings
        Should -Invoke -CommandName Send-SmtpMessage -ModuleName Email -Times 1 -Exactly -ParameterFilter {
            $From -eq 'rentals@tevton.com' -and
            $SmtpHost -eq 'smtp.giraffesdoexist.com' -and
            $SmtpPort -eq 587 -and
            $Credential.UserName -eq 'smtpuser' -and
            $Credential.GetNetworkCredential().Password -eq 'smtppassword' -and
            $UseSsl -eq $true -and
            $Email.To -eq 'john.doe@giraffesdoexist.com' -and
            $Email.Subject -eq 'Your garage rental invoice' -and
            $Email.Body -eq 'Dear John Doe,' -and
            $Email.AttachmentPath -eq $attachmentPath
        }
    }
    It 'Does not send when the attachment no longer exists' {
        Remove-Item -LiteralPath $attachmentPath
        Mock -CommandName Send-SmtpMessage -ModuleName Email -MockWith {}
        { Send-TenantEmail -Email $email -EmailSettings $emailSettings } | Should -Throw -ExpectedMessage '*attachment*'
        Should -Invoke -CommandName Send-SmtpMessage -ModuleName Email -Times 0
    }
    It 'Propagates SMTP delivery errors' {
        Mock -CommandName Send-SmtpMessage -ModuleName Email -MockWith { throw 'SMTP server unavailable.' }
        { Send-TenantEmail -Email $email -EmailSettings $emailSettings } | Should -Throw -ExpectedMessage '*SMTP server unavailable*'
    }
}
