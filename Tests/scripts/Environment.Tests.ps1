Describe 'Visual Studio PowerShell environment' {
    It 'Displays PowerShell module paths' {
        Write-Host "PSModulePath:"
        $env:PSModulePath -split ';' | ForEach-Object { Write-Host "  $_" }
        Write-Host "Pester modules:"
        Get-Module -ListAvailable Pester | ForEach-Object { Write-Host "  $($_.Version) $($_.Path)" }
        $true | Should -BeTrue
    }
}