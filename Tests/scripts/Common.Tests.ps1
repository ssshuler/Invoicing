Import-Module (Join-Path $PSScriptRoot 'common.psm1') -Force

Describe 'Get-UncPath' {
    It 'Should return UNC path for local file path' {
        $filePath = Join-Path $TestDrive 'invoice.pdf'
        $uncPath = Get-UncPath -filePath $filePath
        $uncPath | Should -Match "^\\\\localhost.*invoice.pdf"
    }
}