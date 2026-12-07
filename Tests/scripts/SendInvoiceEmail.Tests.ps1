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
    $scriptPath = Join-Path $repositoryRoot 'Cli\Scripts\Send-InvoiceEmail.ps1'
}

Describe 'Send-InvoiceEmail command-line handling' {
    BeforeEach {
        $pdfPath = Join-Path $TestDrive 'invoice with spaces.pdf'
        Set-Content -LiteralPath $pdfPath -Value 'PDF test content'
    }
    It 'Requires a tenant code' {
        { & $scriptPath -PdfPath $pdfPath -SettingsPath $settingsPath } | Should -Throw -ExpectedMessage '*TenantCode*'
    }
    It 'Requires a PDF path' {
        { & $scriptPath -TenantCode '001JDOE' -SettingsPath $settingsPath } | Should -Throw -ExpectedMessage '*PdfPath*'
    }
    It 'Rejects a PDF path that does not exist' {
        $missingPdfPath = Join-Path $TestDrive 'missing.pdf'
        { & $scriptPath -TenantCode '001JDOE' -PdfPath $missingPdfPath -SettingsPath $settingsPath } | Should -Throw -ExpectedMessage '*does not exist*'
    }
    It 'Rejects an unknown tenant account code before attempting delivery' {
        { & $scriptPath -TenantCode 'UNKNOWN' -PdfPath $pdfPath -SettingsPath $settingsPath } | Should -Throw -ExpectedMessage '*Unknown tenant account code*'
    }
}
