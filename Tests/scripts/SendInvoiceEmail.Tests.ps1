BeforeAll {
    [Diagnostics.CodeAnalysis.SuppressMessageAttribute('PSUseDeclaredVarsMoreThanAssignments', '', Justification = "used later in different blocks")]
    $testContext = Initialize-TestEnvironment -ScriptPath 'Cli\Scripts\Send-InvoiceEmail.ps1'
}

Describe 'Send-InvoiceEmail command-line handling' {
    BeforeEach {
        $pdfPath = Join-Path $TestDrive 'invoice with spaces.pdf'
        Set-Content -LiteralPath $pdfPath -Value 'PDF test content'
    }
    It 'Requires a tenant code' {
        { & $testContext.ScriptPath -PdfPath $pdfPath -SettingsPath $testContext.SettingsPath } | Should -Throw -ExpectedMessage '*TenantCode*'
    }
    It 'Requires a PDF path' {
        { & $testContext.ScriptPath -TenantCode '001JDOE' -SettingsPath $testContext.SettingsPath } | Should -Throw -ExpectedMessage '*PdfPath*'
    }
    It 'Rejects a PDF path that does not exist' {
        $missingPdfPath = Join-Path $TestDrive 'missing.pdf'
        { & $testContext.ScriptPath -TenantCode '001JDOE' -PdfPath $missingPdfPath -SettingsPath $testContext.SettingsPath } | Should -Throw -ExpectedMessage '*does not exist*'
    }
    It 'Rejects an unknown tenant account code before attempting delivery' {
        { & $testContext.ScriptPath -TenantCode 'UNKNOWN' -PdfPath $pdfPath -SettingsPath $testContext.SettingsPath } | Should -Throw -ExpectedMessage '*Unknown tenant account code*'
    }
}
